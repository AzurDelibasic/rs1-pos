using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Create;

public sealed class CreateRecipeItemCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateRecipeItemCommand, int>
{
    public async Task<int> Handle(CreateRecipeItemCommand request, CancellationToken ct)
    {
        var product = await ctx.Products
            .Where(x => x.Id == request.ProductId)
            .Select(x => new { x.Id })
            .FirstOrDefaultAsync(ct);

        if (product is null)
            throw new MarketNotFoundException($"Artikal (ID={request.ProductId}) nije pronađen.");

        var stockItem = await ctx.StockItems
            .Where(x => x.Id == request.StockItemId)
            .Select(x => new { x.Id, x.Name, x.IsActive })
            .FirstOrDefaultAsync(ct);

        if (stockItem is null)
            throw new MarketNotFoundException($"Stavka zaliha (ID={request.StockItemId}) nije pronađena.");

        if (!stockItem.IsActive)
            throw new MarketBusinessRuleException("recipe.stockItem.inactive",
                $"Stavka zaliha {stockItem.Name} nije aktivna i ne može se dodati u normativ.");

        var recipeItem = new RecipeItemEntity
        {
            ProductId = request.ProductId,
            StockItemId = request.StockItemId,
            Quantity = request.Quantity
        };

        ctx.RecipeItems.Add(recipeItem);
        await ctx.SaveChangesAsync(ct);

        return recipeItem.Id;
    }
}
