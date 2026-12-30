using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Sales.Orders.Commands.AddItem;
using Market.Application.Modules.Sales.Orders.Commands.Pay;
using Market.Application.Modules.Sales.Orders.Commands.Send;
using Market.Application.Modules.Shifts.Shifts.Commands.Close;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;
using Market.Infrastructure.Common;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.PaymentTests.UnitTests;

public class PaymentUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 18, 0, 0, TimeSpan.Zero);

    private sealed record Setup(DatabaseContext Context, int TableId, int ProductId, int ShiftId, int OrderId);

    private static async Task<Setup> CreatePaidReadyOrderAsync(int espressoCount = 2)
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

        return new Setup(context, table.Id, product.Id, shift.Id, orderId);
    }

    private static AddOrderPaymentCommandHandler PayHandler(DatabaseContext context) =>
        new(context, Waiter, new CurrencyConverter(context, new FakeTimeProvider(Now)), new FakeTimeProvider(Now));

    [Fact]
    public async Task Pay_FullAmountInKmCash_ShouldCloseOrder_AndCalculateChange()
    {
        var s = await CreatePaidReadyOrderAsync();
        using var context = s.Context;

        var result = await PayHandler(context).Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Amount = 4.00m, ReceivedAmount = 10m, Method = PaymentMethodType.Cash
        }, CancellationToken.None);

        var order = await context.Orders.SingleAsync();
        Assert.True(result.IsOrderPaid);
        Assert.Equal(6.00m, result.ChangeAmount);
        Assert.Equal(OrderStatusType.Paid, order.Status);
        Assert.NotNull(order.ClosedAtUtc);
    }

    [Fact]
    public async Task Pay_FullAmountInEur_ShouldStoreRate_AndAmountInBase()
    {
        var s = await CreatePaidReadyOrderAsync();
        using var context = s.Context;

        var result = await PayHandler(context).Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "EUR", Amount = 2.05m, ReceivedAmount = 5m, Method = PaymentMethodType.Cash
        }, CancellationToken.None);

        var payment = await context.Payments.SingleAsync();
        Assert.True(result.IsOrderPaid);
        Assert.Equal(ExchangeRateEntity.EurRateToBam, payment.ExchangeRate);
        Assert.Equal(4.00m, payment.AmountInBase);
        Assert.Equal(2.05m, payment.Amount);
        Assert.Equal(5.77m, payment.ChangeAmount);
    }

    [Fact]
    public async Task SplitPayment_EurCashThenKmCard_ShouldCloseOrderOnlyAfterSecondPayment()
    {
        var s = await CreatePaidReadyOrderAsync();
        using var context = s.Context;
        var handler = PayHandler(context);

        var first = await handler.Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "EUR", Amount = 1.00m, ReceivedAmount = 1.00m, Method = PaymentMethodType.Cash
        }, CancellationToken.None);

        Assert.False(first.IsOrderPaid);
        Assert.Equal(2.04m, first.RemainingAmount);
        Assert.Equal(OrderStatusType.Open, (await context.Orders.SingleAsync()).Status);

        var second = await handler.Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Amount = 2.04m, Method = PaymentMethodType.Card
        }, CancellationToken.None);

        Assert.True(second.IsOrderPaid);
        Assert.Equal(2, await context.Payments.CountAsync());
        Assert.Equal(OrderStatusType.Paid, (await context.Orders.SingleAsync()).Status);
    }

    [Fact]
    public async Task Pay_WithUnsentItems_ShouldThrowBusinessRule()
    {
        var s = await CreatePaidReadyOrderAsync();
        using var context = s.Context;
        await new AddOrderItemCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            PayHandler(context).Handle(new AddOrderPaymentCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Amount = 6.00m, ReceivedAmount = 6.00m, Method = PaymentMethodType.Cash
            }, CancellationToken.None));
    }

    [Fact]
    public async Task Pay_MoreThanRemaining_ShouldThrowBusinessRule()
    {
        var s = await CreatePaidReadyOrderAsync();
        using var context = s.Context;

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            PayHandler(context).Handle(new AddOrderPaymentCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Amount = 5.00m, ReceivedAmount = 5.00m, Method = PaymentMethodType.Cash
            }, CancellationToken.None));

        Assert.False(await context.Payments.AnyAsync());
    }

    [Fact]
    public void Validator_CurrencyOtherThanKmOrEur_ShouldFail()
    {
        var result = new AddOrderPaymentCommandValidator().Validate(new AddOrderPaymentCommand
        {
            OrderId = 1, CurrencyCode = "USD", Amount = 10m, ReceivedAmount = 10m, Method = PaymentMethodType.Cash
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(AddOrderPaymentCommand.CurrencyCode));
    }

    [Fact]
    public void Validator_CashReceivedLessThanAmount_ShouldFail()
    {
        var result = new AddOrderPaymentCommandValidator().Validate(new AddOrderPaymentCommand
        {
            OrderId = 1, CurrencyCode = "BAM", Amount = 10m, ReceivedAmount = 5m, Method = PaymentMethodType.Cash
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(AddOrderPaymentCommand.ReceivedAmount));
    }

    [Fact]
    public async Task CloseShift_ExpectedCash_ShouldIncludeCashPayments_ButNotCard()
    {
        var s = await CreatePaidReadyOrderAsync();
        using var context = s.Context;
        var handler = PayHandler(context);

        await handler.Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "EUR", Amount = 1.00m, ReceivedAmount = 1.00m, Method = PaymentMethodType.Cash
        }, CancellationToken.None);
        await handler.Handle(new AddOrderPaymentCommand
        {
            OrderId = s.OrderId, CurrencyCode = "BAM", Amount = 2.04m, Method = PaymentMethodType.Card
        }, CancellationToken.None);

        await new CloseShiftCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new CloseShiftCommand { Id = s.ShiftId, CountedCash = 101.96m }, CancellationToken.None);

        var shift = await context.Shifts.SingleAsync();
        Assert.Equal(101.96m, shift.ExpectedCash);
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
