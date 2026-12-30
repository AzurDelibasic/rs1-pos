namespace Market.Application.Modules.Inventory.StockItems.Queries.Movements;

public sealed class ListStockMovementsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListStockMovementsQuery, PageResult<ListStockMovementsQueryDto>>
{
    public async Task<PageResult<ListStockMovementsQueryDto>> Handle(ListStockMovementsQuery request, CancellationToken ct)
    {
        var exists = await ctx.StockItems.AnyAsync(x => x.Id == request.StockItemId, ct);

        if (!exists)
            throw new MarketNotFoundException($"Stavka zaliha (ID={request.StockItemId}) nije pronađena.");

        var q = ctx.StockMovements
            .AsNoTracking()
            .Where(x => x.StockItemId == request.StockItemId);

        if (request.Type is not null)
            q = q.Where(x => x.Type == request.Type);

        var projected = q
            .OrderByDescending(x => x.OccurredAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListStockMovementsQueryDto
            {
                Id = x.Id,
                Type = x.Type,
                Quantity = x.Quantity,
                QuantityAfter = x.QuantityAfter,
                OrderId = x.OrderId,
                OrderReference = x.Order != null ? x.Order.ReferenceNumber : null,
                GoodsReceiptId = x.GoodsReceiptId,
                GoodsReceiptNumber = x.GoodsReceipt != null ? x.GoodsReceipt.Number : null,
                UserName = x.User != null ? x.User.Firstname + " " + x.User.Lastname : null,
                Note = x.Note,
                OccurredAtUtc = x.OccurredAtUtc
            });

        return await PageResult<ListStockMovementsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
