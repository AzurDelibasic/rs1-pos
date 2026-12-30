namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Update;

public sealed class UpdateRecipeItemCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateRecipeItemCommand, Unit>
{
    public async Task<Unit> Handle(UpdateRecipeItemCommand request, CancellationToken ct)
    {
        var entity = await ctx.RecipeItems
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Stavka normativa (ID={request.Id}) nije pronađena.");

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

        entity.ProductId = request.ProductId;
        entity.StockItemId = request.StockItemId;
        entity.Quantity = request.Quantity;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
