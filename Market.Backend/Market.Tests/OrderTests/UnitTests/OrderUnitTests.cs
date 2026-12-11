using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Sales.Orders.Commands.AddItem;
using Market.Application.Modules.Sales.Orders.Commands.RemoveItem;
using Market.Application.Modules.Sales.Orders.Commands.Send;
using Market.Application.Modules.Sales.Orders.Commands.UpdateItem;
using Market.Application.Modules.Shifts.Shifts.Commands.Close;
using Market.Application.Modules.Venue.FloorPlan.Queries.GetFloorPlan;
using Market.Application.Modules.Venue.Tables.Commands.Delete;
using Market.Application.Modules.Venue.Tables.Commands.Status.Deactivate;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.OrderTests.UnitTests;

public class OrderUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 18, 0, 0, TimeSpan.Zero);

    private sealed record Setup(DatabaseContext Context, int TableId, int ProductId, int ShiftId);

    private static async Task<Setup> CreateSetupAsync()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new DatabaseContext(options, new FakeTimeProvider(Now));

        var region = new RegionEntity { Name = "Sala", SortOrder = 1, IsActive = true };
        var category = new ProductCategoryEntity { Name = "Kafe", IsEnabled = true };
        var country = new CountryEntity { Name = "Bosna i Hercegovina", Code = "BA", VatRate = 17m };
        var currency = new CurrencyEntity { Code = "BAM", Name = "KM", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true };
        var cashRegister = new CashRegisterEntity { Name = "Kasa 1", IsActive = true };
        context.AddRange(region, category, country, currency, cashRegister);
        await context.SaveChangesAsync();

        var table = new TableEntity { Label = "S1", Seats = 4, RegionId = region.Id, IsActive = true };
        var product = new ProductEntity { Name = "Espresso", CategoryId = category.Id, IsEnabled = true, Station = ProductStationType.Bar };
        context.AddRange(table, product);
        context.AppSettings.Add(new AppSettingsEntity { BusinessName = "Test", CountryId = country.Id, DefaultCurrencyId = currency.Id });
        var shift = new ShiftEntity { CashRegisterId = cashRegister.Id, UserId = 1, OpenedAtUtc = Now.UtcDateTime.AddHours(-2), OpeningCash = 100, Status = ShiftStatusType.Open };
        context.Shifts.Add(shift);
        await context.SaveChangesAsync();

        context.ProductPrices.Add(new ProductPriceEntity { ProductId = product.Id, Price = 2.00m, ValidFromUtc = Now.UtcDateTime.AddDays(-1), ChangedByUserId = 1 });
        await context.SaveChangesAsync();

        return new Setup(context, table.Id, product.Id, shift.Id);
    }

    private static AddOrderItemCommandHandler AddHandler(DatabaseContext context, IAppCurrentUser user) =>
        new(context, user, new FakeTimeProvider(Now));

    [Fact]
    public async Task AddItem_ShouldOpenOrder_AndOccupyTable()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;

        var orderId = await AddHandler(context, Waiter(1)).Handle(
            new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        var order = await context.Orders.Include(o => o.Items).SingleAsync();
        Assert.Equal(orderId, order.Id);
        Assert.Equal(s.ShiftId, order.ShiftId);
        Assert.Equal(2.00m, order.TotalAmount);
        Assert.Equal(17m, order.Items.Single().VatRate);

        var floorPlan = await new GetFloorPlanQueryHandler(context, Waiter(1)).Handle(new GetFloorPlanQuery(), CancellationToken.None);
        var tile = floorPlan.Regions.Single().Tables.Single();
        Assert.Equal(TableStatusType.Occupied, tile.Status);
        Assert.True(tile.IsMine);
    }

    [Fact]
    public async Task AddItem_SameProductTwice_ShouldIncreaseQuantity()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        var handler = AddHandler(context, Waiter(1));

        await handler.Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);
        await handler.Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        var order = await context.Orders.Include(o => o.Items).SingleAsync();
        Assert.Single(order.Items);
        Assert.Equal(2m, order.Items.Single().Quantity);
        Assert.Equal(4.00m, order.TotalAmount);
    }

    [Fact]
    public async Task AddItem_ToOtherWaitersTable_ShouldThrowForbidden()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        await AddHandler(context, Waiter(1)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        await Assert.ThrowsAsync<MarketForbiddenException>(() =>
            AddHandler(context, Waiter(2)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None));
    }

    [Fact]
    public async Task AddItem_WithoutOpenShift_ShouldThrowBusinessRule()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            AddHandler(context, new FakeUser(5, isManager: true)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None));

        Assert.False(await context.Orders.AnyAsync());
    }

    [Fact]
    public async Task RemoveLastItem_ShouldDeleteOrder_AndFreeTable()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        var orderId = await AddHandler(context, Waiter(1)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);
        var itemId = (await context.OrderItems.SingleAsync()).Id;

        await new RemoveOrderItemCommandHandler(context, Waiter(1)).Handle(
            new RemoveOrderItemCommand { OrderId = orderId, ItemId = itemId }, CancellationToken.None);

        Assert.False(await context.Orders.AnyAsync());
    }

    [Fact]
    public async Task UpdateItem_AfterSend_ShouldThrowBusinessRule()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        var orderId = await AddHandler(context, Waiter(1)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);
        var itemId = (await context.OrderItems.SingleAsync()).Id;

        await new SendOrderCommandHandler(context, Waiter(1), new FakeTimeProvider(Now)).Handle(
            new SendOrderCommand { OrderId = orderId }, CancellationToken.None);

        Assert.Equal(OrderItemStatusType.Sent, (await context.OrderItems.SingleAsync()).Status);

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            new UpdateOrderItemCommandHandler(context, Waiter(1)).Handle(
                new UpdateOrderItemCommand { OrderId = orderId, ItemId = itemId, Quantity = 3 }, CancellationToken.None));
    }

    [Fact]
    public async Task CloseShift_WithOpenOrder_ShouldThrowBusinessRule()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        await AddHandler(context, Waiter(1)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            new CloseShiftCommandHandler(context, Waiter(1), new FakeTimeProvider(Now)).Handle(
                new CloseShiftCommand { Id = s.ShiftId, CountedCash = 100 }, CancellationToken.None));
    }

    [Fact]
    public async Task DeactivateTable_WithOpenOrder_ShouldThrowBusinessRule()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        await AddHandler(context, Waiter(1)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            new DeactivateTableCommandHandler(context).Handle(new DeactivateTableCommand { Id = s.TableId }, CancellationToken.None));

        Assert.True((await context.Tables.FindAsync(s.TableId))!.IsActive);
    }

    [Fact]
    public async Task DeleteTable_WithOrders_ShouldThrowConflict()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        await AddHandler(context, Waiter(1)).Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);

        await Assert.ThrowsAsync<MarketConflictException>(() =>
            new DeleteTableCommandHandler(context, new FakeUser(9, isManager: true)).Handle(new DeleteTableCommand { Id = s.TableId }, CancellationToken.None));
    }

    [Fact]
    public async Task Send_Twice_ShouldAssignRoundNumbers()
    {
        var s = await CreateSetupAsync();
        using var context = s.Context;
        var add = AddHandler(context, Waiter(1));
        var send = new SendOrderCommandHandler(context, Waiter(1), new FakeTimeProvider(Now));

        var orderId = await add.Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);
        await send.Handle(new SendOrderCommand { OrderId = orderId }, CancellationToken.None);
        await add.Handle(new AddOrderItemCommand { TableId = s.TableId, ProductId = s.ProductId }, CancellationToken.None);
        await send.Handle(new SendOrderCommand { OrderId = orderId }, CancellationToken.None);

        var rounds = await context.OrderItems.OrderBy(i => i.Id).Select(i => i.RoundNumber).ToListAsync();
        Assert.Equal(new int?[] { 1, 2 }, rounds);
        Assert.StartsWith("R", (await context.Orders.SingleAsync()).ReferenceNumber);
    }

    private static FakeUser Waiter(int id) => new(id);

    private sealed class FakeUser(int userId, bool isManager = false) : IAppCurrentUser
    {
        public int? UserId => userId;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsManager => isManager;
        public bool IsEmployee => !isManager;
    }
}
