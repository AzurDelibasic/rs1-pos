namespace Market.Application.Modules.Inventory.RecipeItems.Queries.List;

public sealed class ListRecipeItemsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListRecipeItemsQuery, PageResult<ListRecipeItemsQueryDto>>
{
    public async Task<PageResult<ListRecipeItemsQueryDto>> Handle(ListRecipeItemsQuery request, CancellationToken ct)
    {
        var q = ctx.RecipeItems.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Product!.Name.ToLower().Contains(search) || x.StockItem!.Name.ToLower().Contains(search));
        }

        if (request.ProductId is not null)
            q = q.Where(x => x.ProductId == request.ProductId);

        if (request.StockItemId is not null)
            q = q.Where(x => x.StockItemId == request.StockItemId);

        if (request.CategoryId is not null)
            q = q.Where(x => x.Product!.CategoryId == request.CategoryId);

        var projected = q
            .OrderBy(x => x.Product!.Name)
            .ThenBy(x => x.StockItem!.Name)
            .ThenBy(x => x.Id)
            .Select(x => new ListRecipeItemsQueryDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product!.Name,
                CategoryName = x.Product!.Category!.Name,
                StockItemId = x.StockItemId,
                StockItemName = x.StockItem!.Name,
                Unit = x.StockItem!.Unit,
                Quantity = x.Quantity
            });

        return await PageResult<ListRecipeItemsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
