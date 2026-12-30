using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Inventory;
using Market.Application.Modules.Inventory.RecipeItems.Commands.Create;
using Market.Application.Modules.Inventory.StockItems.Commands.Create;
using Market.Application.Modules.Inventory.StockItems.Commands.Delete;
using Market.Application.Modules.Sales.Orders.Commands.AddItem;
using Market.Application.Modules.Sales.Orders.Commands.Pay;
using Market.Application.Modules.Sales.Orders.Commands.Refund;
using Market.Application.Modules.Sales.Orders.Commands.Send;
using Market.Application.Modules.Sales.Orders.Commands.Void;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;
using Market.Infrastructure.Common;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.StockTests.UnitTests;

public class StockUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 18, 0, 0, TimeSpan.Zero);

    private sealed record Setup(DatabaseContext Context, int ProductId, int OrderId, int ItemId, int CoffeeId, int MilkId);

    private static async Task<Setup> CreateSentOrderAsync(
        decimal coffeeQuantity = 1m,
        decimal milkQuantity = 2m,
        decimal milkMinimum = 0.5m,
        bool milkAllowNegative = false,
        bool coffeeAllowNegative = true)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new DatabaseContext(options, new FakeTimeProvider(Now));

        context.Users.AddRange(
            new MarketUserEntity { Firstname = "Konobar", Lastname = "Test", Email = "waiter@test.ba", IsEmployee = true, IsEnabled = true },
            new MarketUserEntity { Firstname = "Admin", Lastname = "Test", Email = "admin@test.ba", IsAdmin = true, IsEnabled = true },
            new MarketUserEntity { Firstname = "Menadžer", Lastname = "Test", Email = "manager@test.ba", IsManager = true, IsEnabled = true },
            new MarketUserEntity { Firstname = "Bivši", Lastname = "Menadžer", Email = "old@test.ba", IsManager = true, IsEnabled = false });

        var region = new RegionEntity { Name = "Sala", SortOrder = 1, IsActive = true };
        var category = new ProductCategoryEntity { Name = "Kafe", IsEnabled = true };
        var country = new CountryEntity { Name = "Bosna i Hercegovina", Code = "BA", VatRate = 17m };
        var bam = new CurrencyEntity { Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true };
        var cashRegister = new CashRegisterEntity { Name = "Kasa 1", IsActive = true };
        context.AddRange(region, category, country, bam, cashRegister);
        await context.SaveChangesAsync();

        var table = new TableEntity { Label = "S1", Seats = 4, RegionId = region.Id, IsActive = true };
        var product = new ProductEntity { Name = "Kapućino", CategoryId = category.Id, IsEnabled = true, Station = ProductStationType.Bar };
        var coffee = new StockItemEntity { Name = "Kafa u zrnu", Unit = StockUnitType.Kilogram, Quantity = coffeeQuantity, MinQuantity = 0m, AllowNegative = coffeeAllowNegative };
        var milk = new StockItemEntity { Name = "Mlijeko", Unit = StockUnitType.Liter, Quantity = milkQuantity, MinQuantity = milkMinimum, AllowNegative = milkAllowNegative };
        context.AddRange(table, product, coffee, milk);
        context.AppSettings.Add(new AppSettingsEntity { BusinessName = "Test", CountryId = country.Id, DefaultCurrencyId = bam.Id });
        context.Shifts.Add(new ShiftEntity { CashRegisterId = cashRegister.Id, UserId = 1, OpenedAtUtc = Now.UtcDateTime.AddHours(-2), OpeningCash = 100, Status = ShiftStatusType.Open });
        await context.SaveChangesAsync();

        context.ProductPrices.Add(new ProductPriceEntity { ProductId = product.Id, Price = 2.00m, ValidFromUtc = Now.UtcDateTime.AddDays(-1), ChangedByUserId = 1 });
        context.RecipeItems.AddRange(
            new RecipeItemEntity { ProductId = product.Id, StockItemId = coffee.Id, Quantity = 0.007m },
            new RecipeItemEntity { ProductId = product.Id, StockItemId = milk.Id, Quantity = 0.12m });
        await context.SaveChangesAsync();

        var orderId = await new AddOrderItemCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new AddOrderItemCommand { TableId = table.Id, ProductId = product.Id, Quantity = 3 }, CancellationToken.None);
        await new SendOrderCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new SendOrderCommand { OrderId = orderId }, CancellationToken.None);

        var itemId = await context.OrderItems.Select(x => x.Id).SingleAsync();

        return new Setup(context, product.Id, orderId, itemId, coffee.Id, milk.Id);
    }

    private static Task PayInFullAsync(Setup s) =>
        new AddOrderPaymentCommandHandler(s.Context, Waiter, new CurrencyConverter(s.Context, new FakeTimeProvider(Now)), new FakeTimeProvider(Now))
            .Handle(new AddOrderPaymentCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Amount = 6.00m, ReceivedAmount = 6.00m, Method = PaymentMethodType.Cash
            }, CancellationToken.None);

    private static async Task<decimal> QuantityOfAsync(DatabaseContext context, int stockItemId) =>
        await context.StockItems.AsNoTracking().Where(x => x.Id == stockItemId).Select(x => x.Quantity).SingleAsync();

    [Fact]
    public async Task Pay_ShouldDeductStockByRecipe_AndRecordSaleMovements()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        await PayInFullAsync(s);

        Assert.Equal(0.979m, await QuantityOfAsync(context, s.CoffeeId));
        Assert.Equal(1.64m, await QuantityOfAsync(context, s.MilkId));

        var movements = await context.StockMovements.OrderBy(x => x.StockItemId).ToListAsync();
        Assert.Equal(2, movements.Count);
        Assert.All(movements, m => Assert.Equal(StockMovementType.Sale, m.Type));
        Assert.All(movements, m => Assert.Equal(s.OrderId, m.OrderId));
        Assert.Equal(-0.021m, movements.Single(x => x.StockItemId == s.CoffeeId).Quantity);
        Assert.Equal(1.64m, movements.Single(x => x.StockItemId == s.MilkId).QuantityAfter);
    }

    [Fact]
    public async Task Pay_ShouldBeBlocked_WhenStockIsInsufficientAndNegativeIsNotAllowed()
    {
        var s = await CreateSentOrderAsync(milkQuantity: 0.2m, milkMinimum: 0m);
        using var context = s.Context;

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() => PayInFullAsync(s));

        Assert.Equal("stock.insufficient", ex.Code);
        var status = await context.Orders.AsNoTracking().Where(x => x.Id == s.OrderId).Select(x => x.Status).SingleAsync();
        Assert.Equal(OrderStatusType.Open, status);
        Assert.Equal(0.2m, await QuantityOfAsync(context, s.MilkId));
        Assert.Empty(await context.Payments.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task Pay_ShouldNotifyEnabledAdminsAndManagers_WhenStockFallsBelowMinimum()
    {
        var s = await CreateSentOrderAsync(milkQuantity: 2m, milkMinimum: 1.8m);
        using var context = s.Context;

        await PayInFullAsync(s);

        var notifications = await context.Notifications.Include(x => x.User).ToListAsync();
        Assert.Equal(2, notifications.Count);
        Assert.All(notifications, n => Assert.Equal(NotificationType.LowStock, n.Type));
        Assert.All(notifications, n => Assert.Equal(s.MilkId, n.StockItemId));
        Assert.All(notifications, n => Assert.False(n.IsRead));
        Assert.Contains(notifications, n => n.User!.IsAdmin);
        Assert.Contains(notifications, n => n.User!.IsManager && n.User.IsEnabled);
        Assert.DoesNotContain(notifications, n => n.User!.IsEmployee || !n.User.IsEnabled);
    }

    [Fact]
    public async Task Pay_ShouldNotNotifyAgain_WhenStockWasAlreadyBelowMinimum()
    {
        var s = await CreateSentOrderAsync(milkQuantity: 1m, milkMinimum: 1.8m);
        using var context = s.Context;

        await PayInFullAsync(s);

        Assert.Equal(0.64m, await QuantityOfAsync(context, s.MilkId));
        Assert.Empty(await context.Notifications.ToListAsync());
    }

    [Fact]
    public async Task Pay_ShouldAllowNegativeStock_AndCreateNegativeStockNotification()
    {
        var s = await CreateSentOrderAsync(coffeeQuantity: 0.01m);
        using var context = s.Context;

        await PayInFullAsync(s);

        Assert.Equal(-0.011m, await QuantityOfAsync(context, s.CoffeeId));
        var notifications = await context.Notifications.ToListAsync();
        Assert.Equal(2, notifications.Count);
        Assert.All(notifications, n => Assert.Equal(NotificationType.NegativeStock, n.Type));
    }

    [Fact]
    public async Task Void_WithoutReturnToStock_ShouldWriteOffStockAsWaste()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        await new VoidOrderItemCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new VoidOrderItemCommand { OrderId = s.OrderId, ItemId = s.ItemId, Quantity = 1, Reason = "Prosuto", ReturnToStock = false },
            CancellationToken.None);

        Assert.Equal(1.88m, await QuantityOfAsync(context, s.MilkId));
        var movements = await context.StockMovements.ToListAsync();
        Assert.All(movements, m => Assert.Equal(StockMovementType.Waste, m.Type));
        Assert.Equal(2, movements.Count);
    }

    [Fact]
    public async Task Void_WithReturnToStock_ShouldKeepStockUnchanged()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        await new VoidOrderItemCommandHandler(context, Waiter, new FakeTimeProvider(Now)).Handle(
            new VoidOrderItemCommand { OrderId = s.OrderId, ItemId = s.ItemId, Quantity = 1, Reason = "Gost odustao", ReturnToStock = true },
            CancellationToken.None);

        Assert.Equal(2m, await QuantityOfAsync(context, s.MilkId));
        Assert.Empty(await context.StockMovements.ToListAsync());
    }

    [Fact]
    public async Task Refund_WithReturnToStock_ShouldAddStockBack()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;
        await PayInFullAsync(s);

        await new AddOrderRefundCommandHandler(context, Waiter, new CurrencyConverter(context, new FakeTimeProvider(Now)), new FakeTimeProvider(Now))
            .Handle(new AddOrderRefundCommand
            {
                OrderId = s.OrderId, CurrencyCode = "BAM", Method = PaymentMethodType.Cash, Reason = "Pogrešna narudžba", ReturnToStock = true,
                Items = [new AddOrderRefundCommandItem { OrderItemId = s.ItemId, Quantity = 2 }]
            }, CancellationToken.None);

        Assert.Equal(1.88m, await QuantityOfAsync(context, s.MilkId));
        Assert.Equal(2, await context.StockMovements.CountAsync(x => x.Type == StockMovementType.RefundReturn));
    }

    [Theory]
    [InlineData(2.0, 1.5, 1.8, NotificationType.LowStock)]
    [InlineData(0.5, -0.1, 0.0, NotificationType.NegativeStock)]
    [InlineData(2.0, -1.0, 1.0, NotificationType.NegativeStock)]
    public void DetectAlert_ShouldReturnAlert_WhenThresholdIsCrossed(double before, double after, double minimum, NotificationType expected)
    {
        var alert = StockLedger.DetectAlert((decimal)before, (decimal)after, (decimal)minimum);

        Assert.Equal(expected, alert);
    }

    [Theory]
    [InlineData(2.0, 1.9, 1.8)]
    [InlineData(1.0, 0.5, 1.8)]
    [InlineData(1.0, 3.0, 1.8)]
    [InlineData(-1.0, -2.0, 0.0)]
    public void DetectAlert_ShouldReturnNull_WhenThresholdIsNotCrossed(double before, double after, double minimum)
    {
        Assert.Null(StockLedger.DetectAlert((decimal)before, (decimal)after, (decimal)minimum));
    }

    [Fact]
    public async Task CreateStockItem_WithInitialQuantity_ShouldRecordInitialMovement()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        var id = await new CreateStockItemCommandHandler(context, Manager, new FakeTimeProvider(Now)).Handle(
            new CreateStockItemCommand { Name = "Šećer", Unit = StockUnitType.Kilogram, Quantity = 10m, MinQuantity = 2m },
            CancellationToken.None);

        Assert.Equal(10m, await QuantityOfAsync(context, id));
        var movement = await context.StockMovements.SingleAsync(x => x.StockItemId == id);
        Assert.Equal(StockMovementType.Initial, movement.Type);
        Assert.Equal(10m, movement.QuantityAfter);
    }

    [Fact]
    public async Task DeleteStockItem_UsedInRecipe_ShouldThrowConflict()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        await Assert.ThrowsAsync<MarketConflictException>(() =>
            new DeleteStockItemCommandHandler(context, Manager).Handle(new DeleteStockItemCommand { Id = s.MilkId }, CancellationToken.None));

        Assert.True(await context.StockItems.AnyAsync(x => x.Id == s.MilkId));
    }

    [Fact]
    public async Task CreateRecipeItem_DuplicateStockItemForSameProduct_ShouldFailValidation()
    {
        var s = await CreateSentOrderAsync();
        using var context = s.Context;

        var result = await new CreateRecipeItemCommandValidator(context).ValidateAsync(
            new CreateRecipeItemCommand { ProductId = s.ProductId, StockItemId = s.MilkId, Quantity = 0.1m });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateRecipeItemCommand.StockItemId));
    }

    private static readonly IAppCurrentUser Waiter = new FakeUser(1, false);
    private static readonly IAppCurrentUser Manager = new FakeUser(3, true);

    private sealed class FakeUser(int userId, bool isManager) : IAppCurrentUser
    {
        public int? UserId => userId;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsManager => isManager;
        public bool IsEmployee => !isManager;
    }
}
