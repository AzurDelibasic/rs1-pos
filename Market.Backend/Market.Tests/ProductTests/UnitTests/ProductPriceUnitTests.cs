using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Catalog.Products.Commands.Create;
using Market.Application.Modules.Catalog.Products.Commands.Prices.Change;
using Market.Application.Modules.Catalog.Products.Commands.Prices.Delete;
using Market.Application.Modules.Catalog.Products.Queries.GetById;
using Market.Domain.Entities.Catalog;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.ProductTests.UnitTests;

public class ProductPriceUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 16, 10, 0, 0, TimeSpan.Zero);

    private static DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DatabaseContext(options, new FakeTimeProvider(Now));
    }

    private static async Task<int> CreateProductAsync(DatabaseContext context, decimal price)
    {
        var category = new ProductCategoryEntity { Name = "Kafe", IsEnabled = true };
        context.ProductCategories.Add(category);
        await context.SaveChangesAsync();

        var handler = new CreateProductCommandHandler(context, new FakeAdmin(), new FakeTimeProvider(Now));
        return await handler.Handle(new CreateProductCommand
        {
            Name = "Espresso",
            Price = price,
            Station = ProductStationType.Bar,
            CategoryId = category.Id
        }, CancellationToken.None);
    }

    [Fact]
    public async Task Create_ShouldAddInitialPrice()
    {
        using var context = GetInMemoryDbContext();

        var id = await CreateProductAsync(context, 2.00m);

        var price = await context.ProductPrices.SingleAsync();
        Assert.Equal(id, price.ProductId);
        Assert.Equal(2.00m, price.Price);
        Assert.Equal(1, price.ChangedByUserId);
    }

    [Fact]
    public async Task ChangePrice_ShouldThrowBusinessRule_WhenValidFromIsInPast()
    {
        using var context = GetInMemoryDbContext();
        var id = await CreateProductAsync(context, 2.00m);
        var handler = new ChangeProductPriceCommandHandler(context, new FakeAdmin(), new FakeTimeProvider(Now));

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new ChangeProductPriceCommand
            {
                ProductId = id,
                Price = 2.20m,
                ValidFromUtc = Now.UtcDateTime.Date.AddDays(-1)
            }, CancellationToken.None));
    }

    [Fact]
    public async Task GetById_ShouldReturnLatestStartedPrice_AndIgnoreFuturePrice()
    {
        using var context = GetInMemoryDbContext();
        var id = await CreateProductAsync(context, 2.00m);
        var changeHandler = new ChangeProductPriceCommandHandler(context, new FakeAdmin(), new FakeTimeProvider(Now.AddMinutes(5)));

        await changeHandler.Handle(new ChangeProductPriceCommand { ProductId = id, Price = 2.20m }, CancellationToken.None);
        await changeHandler.Handle(new ChangeProductPriceCommand
        {
            ProductId = id,
            Price = 2.50m,
            ValidFromUtc = Now.UtcDateTime.Date.AddDays(7)
        }, CancellationToken.None);

        var handler = new GetProductByIdQueryHandler(context, new FakeAdmin(), new FakeTimeProvider(Now.AddMinutes(10)));
        var dto = await handler.Handle(new GetProductByIdQuery { Id = id }, CancellationToken.None);

        Assert.Equal(2.20m, dto.CurrentPrice);
        Assert.Equal(3, await context.ProductPrices.CountAsync());
    }

    [Fact]
    public async Task ChangePrice_ShouldThrowConflict_WhenPriceWithSameDateAndTimeExists()
    {
        using var context = GetInMemoryDbContext();
        var id = await CreateProductAsync(context, 2.00m);
        var handler = new ChangeProductPriceCommandHandler(context, new FakeAdmin(), new FakeTimeProvider(Now));
        var validFrom = Now.UtcDateTime.AddDays(2).AddHours(3);

        await handler.Handle(new ChangeProductPriceCommand { ProductId = id, Price = 2.20m, ValidFromUtc = validFrom }, CancellationToken.None);

        await Assert.ThrowsAsync<MarketConflictException>(() =>
            handler.Handle(new ChangeProductPriceCommand { ProductId = id, Price = 2.40m, ValidFromUtc = validFrom.AddSeconds(30) }, CancellationToken.None));
    }

    [Fact]
    public async Task DeletePrice_ShouldThrowBusinessRule_WhenPriceAlreadyStarted()
    {
        using var context = GetInMemoryDbContext();
        var id = await CreateProductAsync(context, 2.00m);
        var priceId = (await context.ProductPrices.SingleAsync()).Id;
        var handler = new DeleteProductPriceCommandHandler(context, new FakeTimeProvider(Now.AddHours(1)));

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new DeleteProductPriceCommand { ProductId = id, PriceId = priceId }, CancellationToken.None));
    }

    private sealed class FakeAdmin : IAppCurrentUser
    {
        public int? UserId => 1;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => true;
        public bool IsManager => false;
        public bool IsEmployee => false;
    }
}
