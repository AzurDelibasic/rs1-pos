using Market.Application.Abstractions;
using Market.Application.Modules.Catalog.Products.Queries.List;
using Market.Domain.Entities.Catalog;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.ProductTests.UnitTests;

public class ProductListUnitTests
{
    private static DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DatabaseContext(options, new FakeTimeProvider());
    }

    [Fact]
    public async Task List_WithOnlyActive_ShouldHideDisabledProductsAndCategories_EvenForManager()
    {
        using var context = GetInMemoryDbContext();
        var active = new ProductCategoryEntity { Name = "Kafe", IsEnabled = true };
        var disabled = new ProductCategoryEntity { Name = "Kokteli", IsEnabled = false };
        context.ProductCategories.AddRange(active, disabled);
        await context.SaveChangesAsync();

        context.Products.AddRange(
            new ProductEntity { Name = "Espresso", CategoryId = active.Id, IsEnabled = true },
            new ProductEntity { Name = "Ledena kafa", CategoryId = active.Id, IsEnabled = false },
            new ProductEntity { Name = "Mojito", CategoryId = disabled.Id, IsEnabled = true });
        await context.SaveChangesAsync();

        var handler = new ListProductsQueryHandler(context, new FakeManager(), new FakeTimeProvider());

        var all = await handler.Handle(new ListProductsQuery(), CancellationToken.None);
        var onlyActive = await handler.Handle(new ListProductsQuery { OnlyActive = true }, CancellationToken.None);

        Assert.Equal(3, all.Items.Count);
        Assert.Single(onlyActive.Items);
        Assert.Equal("Espresso", onlyActive.Items[0].Name);
    }

    private sealed class FakeManager : IAppCurrentUser
    {
        public int? UserId => 2;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsManager => true;
        public bool IsEmployee => false;
    }
}
