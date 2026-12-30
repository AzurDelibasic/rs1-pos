namespace Market.Application.Modules.Inventory.StockItems.Queries.List;

public sealed class ListStockItemsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListStockItemsQuery, PageResult<ListStockItemsQueryDto>>
{
    public async Task<PageResult<ListStockItemsQueryDto>> Handle(ListStockItemsQuery request, CancellationToken ct)
    {
        var q = ctx.StockItems.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(search));
        }

        if (request.Unit is not null)
            q = q.Where(x => x.Unit == request.Unit);

        if (request.OnlyActive is not null)
            q = q.Where(x => x.IsActive == request.OnlyActive);

        if (request.OnlyLowStock)
            q = q.Where(x => x.Quantity < x.MinQuantity);

        var projected = q
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new ListStockItemsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Quantity = x.Quantity,
                MinQuantity = x.MinQuantity,
                AllowNegative = x.AllowNegative,
                IsActive = x.IsActive,
                IsLowStock = x.Quantity < x.MinQuantity,
                RecipeCount = x.RecipeItems.Count(r => !r.IsDeleted)
            });

        return await PageResult<ListStockItemsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
