namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.List;

public sealed class ListGoodsReceiptsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListGoodsReceiptsQuery, PageResult<ListGoodsReceiptsQueryDto>>
{
    public async Task<PageResult<ListGoodsReceiptsQueryDto>> Handle(ListGoodsReceiptsQuery request, CancellationToken ct)
    {
        var q = ctx.GoodsReceipts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x =>
                x.Number.ToLower().Contains(search) ||
                x.SupplierName.ToLower().Contains(search) ||
                (x.SupplierDocumentNumber != null && x.SupplierDocumentNumber.ToLower().Contains(search)));
        }

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        if (request.StockItemId is not null)
            q = q.Where(x => x.Items.Any(i => !i.IsDeleted && i.StockItemId == request.StockItemId));

        if (request.DateFromUtc is not null)
        {
            var from = request.DateFromUtc.Value.AsUtc().Date;
            q = q.Where(x => x.ReceivedAtUtc >= from);
        }

        if (request.DateToUtc is not null)
        {
            var to = request.DateToUtc.Value.AsUtc().Date.AddDays(1);
            q = q.Where(x => x.ReceivedAtUtc < to);
        }

        var projected = q
            .OrderByDescending(x => x.ReceivedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListGoodsReceiptsQueryDto
            {
                Id = x.Id,
                Number = x.Number,
                SupplierName = x.SupplierName,
                SupplierDocumentNumber = x.SupplierDocumentNumber,
                ReceivedAtUtc = x.ReceivedAtUtc,
                Status = x.Status,
                ItemCount = x.Items.Count(i => !i.IsDeleted),
                TotalAmount = x.TotalAmount,
                CreatedByName = x.CreatedByUser != null ? x.CreatedByUser.Firstname + " " + x.CreatedByUser.Lastname : null,
                PostedAtUtc = x.PostedAtUtc
            });

        return await PageResult<ListGoodsReceiptsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
