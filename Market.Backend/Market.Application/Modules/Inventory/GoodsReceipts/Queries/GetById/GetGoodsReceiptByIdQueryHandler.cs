namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.GetById;

public sealed class GetGoodsReceiptByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetGoodsReceiptByIdQuery, GetGoodsReceiptByIdQueryDto>
{
    public async Task<GetGoodsReceiptByIdQueryDto> Handle(GetGoodsReceiptByIdQuery request, CancellationToken ct)
    {
        var receipt = await ctx.GoodsReceipts
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetGoodsReceiptByIdQueryDto
            {
                Id = x.Id,
                Number = x.Number,
                SupplierName = x.SupplierName,
                SupplierDocumentNumber = x.SupplierDocumentNumber,
                ReceivedAtUtc = x.ReceivedAtUtc,
                Note = x.Note,
                Status = x.Status,
                TotalAmount = x.TotalAmount,
                CreatedByName = x.CreatedByUser != null ? x.CreatedByUser.Firstname + " " + x.CreatedByUser.Lastname : null,
                PostedAtUtc = x.PostedAtUtc,
                PostedByName = x.PostedByUser != null ? x.PostedByUser.Firstname + " " + x.PostedByUser.Lastname : null,
                Items = x.Items
                    .Where(i => !i.IsDeleted)
                    .OrderBy(i => i.Id)
                    .Select(i => new GetGoodsReceiptByIdQueryDtoItem
                    {
                        Id = i.Id,
                        StockItemId = i.StockItemId,
                        StockItemName = i.StockItem!.Name,
                        Unit = i.StockItem.Unit,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.LineTotal
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (receipt is null)
            throw new MarketNotFoundException($"Prijem (ID={request.Id}) nije pronađen.");

        return receipt;
    }
}
