namespace Market.Application.Modules.Inventory.RecipeItems.Queries.GetById;

public sealed class GetRecipeItemByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetRecipeItemByIdQuery, GetRecipeItemByIdQueryDto>
{
    public async Task<GetRecipeItemByIdQueryDto> Handle(GetRecipeItemByIdQuery request, CancellationToken ct)
    {
        var recipeItem = await ctx.RecipeItems
            .Where(x => x.Id == request.Id)
            .Select(x => new GetRecipeItemByIdQueryDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product!.Name,
                StockItemId = x.StockItemId,
                StockItemName = x.StockItem!.Name,
                Unit = x.StockItem!.Unit,
                Quantity = x.Quantity
            })
            .FirstOrDefaultAsync(ct);

        if (recipeItem is null)
            throw new MarketNotFoundException($"Stavka normativa (ID={request.Id}) nije pronađena.");

        return recipeItem;
    }
}
