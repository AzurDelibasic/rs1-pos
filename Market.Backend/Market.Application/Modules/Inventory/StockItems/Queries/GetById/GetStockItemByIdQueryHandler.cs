namespace Market.Application.Modules.Inventory.StockItems.Queries.GetById;

public sealed class GetStockItemByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetStockItemByIdQuery, GetStockItemByIdQueryDto>
{
    public async Task<GetStockItemByIdQueryDto> Handle(GetStockItemByIdQuery request, CancellationToken ct)
    {
        var stockItem = await ctx.StockItems
            .Where(x => x.Id == request.Id)
            .Select(x => new GetStockItemByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Quantity = x.Quantity,
                MinQuantity = x.MinQuantity,
                AllowNegative = x.AllowNegative,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync(ct);

        if (stockItem is null)
            throw new MarketNotFoundException($"Stavka zaliha (ID={request.Id}) nije pronađena.");

        return stockItem;
    }
}
