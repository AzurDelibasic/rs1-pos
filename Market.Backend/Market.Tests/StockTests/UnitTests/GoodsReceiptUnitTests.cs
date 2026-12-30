using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Create;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Delete;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Post;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Update;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Notifications;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.StockTests.UnitTests;

public class GoodsReceiptUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 31, 9, 0, 0, TimeSpan.Zero);

    private sealed record Setup(DatabaseContext Context, int MilkId, int CoffeeId, int SugarId);

    private static async Task<Setup> CreateSetupAsync()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new DatabaseContext(options, new FakeTimeProvider(Now));

        context.Users.AddRange(
            new MarketUserEntity { Firstname = "Konobar", Lastname = "Test", Email = "waiter@test.ba", IsEmployee = true, IsEnabled = true },
            new MarketUserEntity { Firstname = "Admin", Lastname = "Test", Email = "admin@test.ba", IsAdmin = true, IsEnabled = true },
            new MarketUserEntity { Firstname = "Menadžer", Lastname = "Test", Email = "manager@test.ba", IsManager = true, IsEnabled = true });

        var milk = new StockItemEntity { Name = "Mlijeko", Unit = StockUnitType.Liter, Quantity = 2m, MinQuantity = 5m, AllowNegative = true };
        var coffee = new StockItemEntity { Name = "Kafa u zrnu", Unit = StockUnitType.Kilogram, Quantity = 1m, MinQuantity = 0.5m, AllowNegative = true };
        var sugar = new StockItemEntity { Name = "Šećer", Unit = StockUnitType.Kilogram, Quantity = 0m, MinQuantity = 0m, IsActive = false };
        context.StockItems.AddRange(milk, coffee, sugar);
        await context.SaveChangesAsync();

        return new Setup(context, milk.Id, coffee.Id, sugar.Id);
    }

    private static Task<int> CreateDraftAsync(Setup s) =>
        new CreateGoodsReceiptCommandHandler(s.Context, Manager, new FakeTimeProvider(Now)).Handle(
            new CreateGoodsReceiptCommand
            {
                SupplierName = "  Mljekara Livno ",
                SupplierDocumentNumber = "OTP-1",
                ReceivedAtUtc = Now.UtcDateTime.AddHours(-1),
                Items =
                [
                    new CreateGoodsReceiptCommandItem { StockItemId = s.MilkId, Quantity = 12m, UnitPrice = 1.85m },
                    new CreateGoodsReceiptCommandItem { StockItemId = s.CoffeeId, Quantity = 1.5m, UnitPrice = 24.333m }
                ]
            },
            CancellationToken.None);

    private static Task PostAsync(Setup s, int id) =>
        new PostGoodsReceiptCommandHandler(s.Context, Manager, new FakeTimeProvider(Now)).Handle(
            new PostGoodsReceiptCommand { Id = id }, CancellationToken.None);

    [Fact]
    public async Task Create_SavesDraftWithNumberAndTotals_WithoutChangingStock()
    {
        var s = await CreateSetupAsync();

        var id = await CreateDraftAsync(s);

        var receipt = await s.Context.GoodsReceipts.Include(x => x.Items).SingleAsync(x => x.Id == id);
        Assert.Equal("P20261231-001", receipt.Number);
        Assert.Equal("Mljekara Livno", receipt.SupplierName);
        Assert.Equal(GoodsReceiptStatus.Draft, receipt.Status);
        Assert.Equal(2, receipt.Items.Count);
        Assert.Equal(22.20m, receipt.Items.Single(x => x.StockItemId == s.MilkId).LineTotal);
        Assert.Equal(36.50m, receipt.Items.Single(x => x.StockItemId == s.CoffeeId).LineTotal);
        Assert.Equal(58.70m, receipt.TotalAmount);
        Assert.Equal(3, receipt.CreatedByUserId);

        Assert.Equal(2m, (await s.Context.StockItems.SingleAsync(x => x.Id == s.MilkId)).Quantity);
        Assert.Empty(s.Context.StockMovements);
    }

    [Fact]
    public async Task Create_SecondReceiptSameDay_GetsNextNumber()
    {
        var s = await CreateSetupAsync();

        await CreateDraftAsync(s);
        var secondId = await CreateDraftAsync(s);

        Assert.Equal("P20261231-002", (await s.Context.GoodsReceipts.SingleAsync(x => x.Id == secondId)).Number);
    }

    [Fact]
    public async Task Post_IncreasesStock_AndWritesReceiptMovements()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);

        await PostAsync(s, id);

        var receipt = await s.Context.GoodsReceipts.SingleAsync(x => x.Id == id);
        Assert.Equal(GoodsReceiptStatus.Posted, receipt.Status);
        Assert.Equal(Now.UtcDateTime, receipt.PostedAtUtc);
        Assert.Equal(3, receipt.PostedByUserId);

        Assert.Equal(14m, (await s.Context.StockItems.SingleAsync(x => x.Id == s.MilkId)).Quantity);
        Assert.Equal(2.5m, (await s.Context.StockItems.SingleAsync(x => x.Id == s.CoffeeId)).Quantity);

        var movements = await s.Context.StockMovements.OrderBy(x => x.StockItemId).ToListAsync();
        Assert.Equal(2, movements.Count);
        Assert.All(movements, m =>
        {
            Assert.Equal(StockMovementType.Receipt, m.Type);
            Assert.Equal(id, m.GoodsReceiptId);
            Assert.Null(m.OrderId);
            Assert.Equal("Mljekara Livno", m.Note);
        });
        Assert.Equal(14m, movements.Single(x => x.StockItemId == s.MilkId).QuantityAfter);
    }

    [Fact]
    public async Task Post_DoesNotCreateLowStockNotifications()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);

        await PostAsync(s, id);

        Assert.Empty(s.Context.Set<NotificationEntity>());
    }

    [Fact]
    public async Task Post_AlreadyPosted_Throws()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);
        await PostAsync(s, id);

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() => PostAsync(s, id));

        Assert.Equal("goodsReceipt.posted", ex.Code);
        Assert.Equal(14m, (await s.Context.StockItems.SingleAsync(x => x.Id == s.MilkId)).Quantity);
    }

    [Fact]
    public async Task Update_Draft_ReplacesItemsAndTotal()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);

        await new UpdateGoodsReceiptCommandHandler(s.Context).Handle(
            new UpdateGoodsReceiptCommand
            {
                Id = id,
                SupplierName = "Mljekara Livno",
                ReceivedAtUtc = Now.UtcDateTime.AddDays(-1),
                Note = "Dopuna",
                Items = [new UpdateGoodsReceiptCommandItem { StockItemId = s.MilkId, Quantity = 6m, UnitPrice = 2m }]
            },
            CancellationToken.None);

        var receipt = await s.Context.GoodsReceipts.SingleAsync(x => x.Id == id);
        var item = Assert.Single(await s.Context.GoodsReceiptItems.Where(x => x.GoodsReceiptId == id).ToListAsync());
        Assert.Equal(6m, item.Quantity);
        Assert.Equal(12m, receipt.TotalAmount);
        Assert.Null(receipt.SupplierDocumentNumber);
        Assert.Equal("Dopuna", receipt.Note);
    }

    [Fact]
    public async Task Update_PostedReceipt_Throws()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);
        await PostAsync(s, id);

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            new UpdateGoodsReceiptCommandHandler(s.Context).Handle(
                new UpdateGoodsReceiptCommand
                {
                    Id = id,
                    SupplierName = "Drugi",
                    ReceivedAtUtc = Now.UtcDateTime,
                    Items = [new UpdateGoodsReceiptCommandItem { StockItemId = s.MilkId, Quantity = 1m, UnitPrice = 1m }]
                },
                CancellationToken.None));

        Assert.Equal("goodsReceipt.posted", ex.Code);
    }

    [Fact]
    public async Task Delete_Draft_RemovesReceipt()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);

        await new DeleteGoodsReceiptCommandHandler(s.Context, Manager).Handle(
            new DeleteGoodsReceiptCommand { Id = id }, CancellationToken.None);

        Assert.False(await s.Context.GoodsReceipts.AnyAsync(x => x.Id == id));
        Assert.False(await s.Context.GoodsReceiptItems.AnyAsync(x => x.GoodsReceiptId == id));
    }

    [Fact]
    public async Task Delete_PostedReceipt_Throws()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);
        await PostAsync(s, id);

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            new DeleteGoodsReceiptCommandHandler(s.Context, Manager).Handle(
                new DeleteGoodsReceiptCommand { Id = id }, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_ByWaiter_IsForbidden()
    {
        var s = await CreateSetupAsync();
        var id = await CreateDraftAsync(s);

        await Assert.ThrowsAsync<MarketForbiddenException>(() =>
            new DeleteGoodsReceiptCommandHandler(s.Context, Waiter).Handle(
                new DeleteGoodsReceiptCommand { Id = id }, CancellationToken.None));
    }

    [Fact]
    public async Task Create_WithInactiveStockItem_Throws()
    {
        var s = await CreateSetupAsync();

        var ex = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            new CreateGoodsReceiptCommandHandler(s.Context, Manager, new FakeTimeProvider(Now)).Handle(
                new CreateGoodsReceiptCommand
                {
                    SupplierName = "Veletrgovina",
                    ReceivedAtUtc = Now.UtcDateTime,
                    Items = [new CreateGoodsReceiptCommandItem { StockItemId = s.SugarId, Quantity = 5m, UnitPrice = 1.2m }]
                },
                CancellationToken.None));

        Assert.Equal("goodsReceipt.stockItem.inactive", ex.Code);
    }

    [Fact]
    public async Task Validator_DuplicateStockItems_Fails()
    {
        var s = await CreateSetupAsync();

        var result = await new CreateGoodsReceiptCommandValidator(new FakeTimeProvider(Now)).ValidateAsync(
            new CreateGoodsReceiptCommand
            {
                SupplierName = "Mljekara",
                ReceivedAtUtc = Now.UtcDateTime,
                Items =
                [
                    new CreateGoodsReceiptCommandItem { StockItemId = s.MilkId, Quantity = 1m, UnitPrice = 1m },
                    new CreateGoodsReceiptCommandItem { StockItemId = s.MilkId, Quantity = 2m, UnitPrice = 1m }
                ]
            });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateGoodsReceiptCommand.Items));
    }

    [Theory]
    [InlineData(0, 1, false)]
    [InlineData(1, -1, false)]
    [InlineData(1, 0, true)]
    [InlineData(0.001, 2.5, true)]
    public async Task Validator_ChecksQuantityAndPrice(decimal quantity, decimal unitPrice, bool expectedValid)
    {
        var result = await new CreateGoodsReceiptCommandValidator(new FakeTimeProvider(Now)).ValidateAsync(
            new CreateGoodsReceiptCommand
            {
                SupplierName = "Mljekara",
                ReceivedAtUtc = Now.UtcDateTime,
                Items = [new CreateGoodsReceiptCommandItem { StockItemId = 1, Quantity = quantity, UnitPrice = unitPrice }]
            });

        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public async Task Validator_FutureDateOrNoItems_Fails()
    {
        var result = await new CreateGoodsReceiptCommandValidator(new FakeTimeProvider(Now)).ValidateAsync(
            new CreateGoodsReceiptCommand
            {
                SupplierName = "",
                ReceivedAtUtc = Now.UtcDateTime.AddDays(2),
                Items = []
            });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateGoodsReceiptCommand.SupplierName));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateGoodsReceiptCommand.ReceivedAtUtc));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateGoodsReceiptCommand.Items));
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
