using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Sales.Orders.Commands.AddItem;
using Market.Application.Modules.Sales.Orders.Commands.Pay;
using Market.Application.Modules.Sales.Orders.Commands.Refund;
using Market.Application.Modules.Sales.Orders.Commands.Send;
using Market.Application.Modules.Sales.Orders.Commands.Void;
using Market.Application.Modules.Shifts.Shifts.Commands.Close;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;
using Market.Infrastructure.Common;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.RefundTests.UnitTests;

public class VoidAndRefundUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 18, 0, 0, TimeSpan.Zero);

    private sealed record Setup(DatabaseContext Context, int TableId, int ProductId, int ShiftId, int OrderId, int ItemId);

    private static async Task<Setup> CreateSentOrderAsync(int espressoCount = 3)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new DatabaseContext(options, new FakeTimeProvider(Now));

        var region = new RegionEntity { Name = "Sala", SortOrder = 1, IsActive = true };
        var category = new ProductCategoryEntity { Name = "Kafe", IsEnabled = true };
        var country = new CountryEntity { Name = "Bosna i Hercegovina", Code = "BA", VatRate = 17m };
        var bam = new CurrencyEntity { Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true };
        var eur = new CurrencyEntity { Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true };
        var cashRegister = new CashRegisterEntity { Name = "Kasa 1", IsActive = true };
        context.AddRange(region, category, country, bam, eur, cashRegister);
        await context.SaveChangesAsync();

        context.ExchangeRates.Add(new ExchangeRateEntity { CurrencyId = eur.Id, RateToBase = ExchangeRateEntity.EurRateToBam, ValidFromUtc = Now.UtcDateTime.AddDays(-10), Source = "test" });
        var table = new TableEntity { Label = "S1", Seats = 4, RegionId = region.Id, IsActive = true };
        var product = new ProductEntity { Name = "Espresso", CategoryId = category.Id, IsEnabled = true, Station = ProductStationType.Bar };
        context.AddRange(table, product);
        context.AppSettings.Add(new AppSettingsEntity { BusinessName = "Test", CountryId = country.Id, DefaultCurrencyId = bam.Id });
        var shift = new ShiftEntity { CashRegisterId = cashRegister.Id, UserId = 1, OpenedAtUtc = Now.UtcDateTime.AddHours(-2), OpeningCash = 100, Status = ShiftStatusType.Open };
        context.Shifts.Add(shift);
        await context.SaveChangesAsync();

        context.ProductPrices.Add(new ProductPriceEntity { ProductId = product.Id, Price = 2.00m, ValidFromUtc = Now.UtcDateTime.AddDays(-1), ChangedByUserId = 1 });
        await context.SaveChangesAsync();

        var orderId = await new AddOrderItemCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new AddOrderItemCommand { TableId = table.Id, ProductId = product.Id, Quantity = espressoCount }, CancellationToken.None);
        await new SendOrderCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new SendOrderCommand { OrderId = orderId }, CancellationToken.None);

        var itemId = await context.OrderItems.Select(x => x.Id).SingleAsync();

        return new Setup(context, table.Id, product.Id, shift.Id, orderId, itemId);
    }

    private static VoidOrderItemCommandHandler VoidHandler(DatabaseContext context) =>
        new(context, Waiter, new FakeTimeProvider(Now));

    private static AddOrderPaymentCommandHandler PayHandler(DatabaseContext context) =>
        new(context, Waiter, new CurrencyConverter(context, new FakeTimeProvider(Now)), new FakeTimeProvider(Now));

    private static AddOrderRefundCommandHandler RefundHandler(DatabaseContext context) =>
        new(context, Waiter, new CurrencyConverter(context, new FakeTimeProvider(Now)), new FakeTimeProvider(Now));

    private static async Task PayInFullAsync(Setup s, decimal amount = 6.00m)
    {
        await PayHandler(s.Context).Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Amount = amount, ReceivedAmount = amount, Method = PaymentMethodType.Cash
        }, CancellationToken.None);
    }

    [Fact]
    public async Task Void_PartialQuantity_ShouldSplitItem_AndRecalculateTotal()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        var result = await VoidHandler(context).Handle(new VoidOrderItemCommand
        {
            OrderId = s.OrderId, ItemId = s.ItemId, Quantity = 1, Reason = "Gost se predomislio", ReturnToStock = true
        }, CancellationToken.None);

        var items = await context.OrderItems.OrderBy(x => x.Id).ToListAsync();
        Assert.Equal(2.00m, result.VoidedAmount);
        Assert.Equal(4.00m, result.TotalAmount);
        Assert.False(result.IsOrderCancelled);
        Assert.Equal(2, items.Count);
        Assert.Equal(2m, items[0].Quantity);
        Assert.Equal(OrderItemStatusType.Sent, items[0].Status);
        Assert.Equal(OrderItemStatusType.Cancelled, items[1].Status);
        Assert.Equal("Gost se predomislio", items[1].CancelReason);
        Assert.True(items[1].ReturnedToStock);
        Assert.Equal(1, items[1].CancelledByUserId);
    }

    [Fact]
    public async Task Void_AllItems_ShouldCancelOrder()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        var result = await VoidHandler(context).Handle(new VoidOrderItemCommand
        {
            OrderId = s.OrderId, ItemId = s.ItemId, Quantity = 3, Reason = "Pogrešan sto"
        }, CancellationToken.None);

        var order = await context.Orders.SingleAsync();
        Assert.True(result.IsOrderCancelled);
        Assert.Equal(OrderStatusType.Cancelled, order.Status);
        Assert.Equal(0m, order.TotalAmount);
        Assert.NotNull(order.ClosedAtUtc);
    }

    [Fact]
    public async Task Void_UnsentItem_ShouldThrowBusinessRule()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await new AddOrderItemCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);
        var newItemId = await context.OrderItems.Where(x => x.Status == OrderItemStatusType.New).Select(x => x.Id).SingleAsync();

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            VoidHandler(context).Handle(new VoidOrderItemCommand
            {
                OrderId = s.OrderId, ItemId = newItemId, Quantity = 1, Reason = "Test"
            }, CancellationToken.None));

        Assert.Equal("order.void.notSent", ex.Code);
    }

    [Fact]
    public async Task Void_BelowAlreadyPaidAmount_ShouldThrowBusinessRule()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await PayInFullAsync(s, 4.00m);

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            VoidHandler(context).Handle(new VoidOrderItemCommand
            {
                OrderId = s.OrderId, ItemId = s.ItemId, Quantity = 2, Reason = "Test"
            }, CancellationToken.None));

        Assert.Equal("order.void.belowPaid", ex.Code);
        Assert.Equal(6.00m, (await context.Orders.SingleAsync()).TotalAmount);
    }

    [Fact]
    public void VoidValidator_WithoutReason_ShouldFail()
    {
        var result = new VoidOrderItemCommandValidator().Validate(new VoidOrderItemCommand
        {
            OrderId = 1, ItemId = 1, Quantity = 1, Reason = " "
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(VoidOrderItemCommand.Reason));
    }

    [Fact]
    public async Task Refund_InEur_ShouldStoreCurrencyRateAndReason()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await PayInFullAsync(s);

        var result = await RefundHandler(context).Handle(new AddOrderRefundCommand
        {
            OrderId = s.OrderId,
            CurrencyCode = "EUR",
            Method = PaymentMethodType.Cash,
            Reason = "Hladna kafa",
            ReturnToStock = false,
            Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 1 }]
        }, CancellationToken.None);

        var refund = await context.Refunds.Include(x => x.Items).SingleAsync();
        Assert.Equal(2.00m, result.AmountInBase);
        Assert.Equal(1.02m, result.Amount);
        Assert.Equal("€", result.CurrencySymbol);
        Assert.False(result.IsFullyRefunded);
        Assert.Equal(ExchangeRateEntity.EurRateToBam, refund.ExchangeRate);
        Assert.Equal("Hladna kafa", refund.Reason);
        Assert.Equal(s.ShiftId, refund.ShiftId);
        Assert.Equal(1m, refund.Items.Single().Quantity);
    }

    [Fact]
    public async Task Refund_MoreThanRemainingQuantity_ShouldThrowBusinessRule()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await PayInFullAsync(s);
        var handler = RefundHandler(context);

        var first = await handler.Handle(new AddOrderRefundCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Cash, Reason = "Prvi povrat",
            Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 2 }]
        }, CancellationToken.None);
        Assert.Equal(4.00m, first.AmountInBase);

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new AddOrderRefundCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Cash, Reason = "Drugi povrat",
                Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 2 }]
            }, CancellationToken.None));

        Assert.Equal("order.refund.quantityTooHigh", ex.Code);
        Assert.Equal(1, await context.Refunds.CountAsync());
    }

    [Fact]
    public async Task Refund_OnOpenOrder_ShouldThrowBusinessRule()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            RefundHandler(context).Handle(new AddOrderRefundCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Cash, Reason = "Test",
                Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 1 }]
            }, CancellationToken.None));

        Assert.Equal("order.refund.notPaid", ex.Code);
    }

    [Fact]
    public async Task Refund_WithoutOpenShift_ShouldThrowBusinessRule()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await PayInFullAsync(s);
        var shift = await context.Shifts.SingleAsync();
        shift.Status = ShiftStatusType.Closed;
        await context.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            RefundHandler(context).Handle(new AddOrderRefundCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Cash, Reason = "Test",
                Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 1 }]
            }, CancellationToken.None));

        Assert.Equal("order.refund.noShift", ex.Code);
    }

    [Fact]
    public void RefundValidator_DuplicateItemsAndUsd_ShouldFail()
    {
        var result = new AddOrderRefundCommandValidator().Validate(new AddOrderRefundCommand
        {
            OrderId = 1, CurrencyCode = "USD", Method = PaymentMethodType.Cash, Reason = "Test",
            Items =
            [
                new AddOrderRefundCommandItem { OrderItemId = 5, Quantity = 1 },
                new AddOrderRefundCommandItem { OrderItemId = 5, Quantity = 1 }
            ]
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(AddOrderRefundCommand.CurrencyCode));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(AddOrderRefundCommand.Items));
    }

    [Fact]
    public async Task CloseShift_ExpectedCash_ShouldSubtractCashRefunds_ButNotCardRefunds()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await PayInFullAsync(s);
        var handler = RefundHandler(context);

        await handler.Handle(new AddOrderRefundCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Cash, Reason = "Gotovina",
            Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 1 }]
        }, CancellationToken.None);
        await handler.Handle(new AddOrderRefundCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Card, Reason = "Kartica",
            Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 1 }]
        }, CancellationToken.None);

        await new CloseShiftCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new CloseShiftCommand { Id = s.ShiftId, CountedCash = 104.00m }, CancellationToken.None);

        var shift = await context.Shifts.SingleAsync();
        Assert.Equal(104.00m, shift.ExpectedCash);
        Assert.Equal(0m, shift.Difference);
    }

    private static readonly IAppCurrentUser Waiter = new FakeUser(1);

    private sealed class FakeUser(int userId) : IAppCurrentUser
    {
        public int? UserId => userId;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsManager => false;
        public bool IsEmployee => true;
    }
}
