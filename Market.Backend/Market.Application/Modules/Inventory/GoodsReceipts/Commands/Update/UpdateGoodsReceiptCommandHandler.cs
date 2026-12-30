namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Update;

public sealed class UpdateGoodsReceiptCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateGoodsReceiptCommand, Unit>
{
    public async Task<Unit> Handle(UpdateGoodsReceiptCommand request, CancellationToken ct)
    {
        var receipt = await ctx.GoodsReceipts
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (receipt is null)
            throw new MarketNotFoundException($"Prijem (ID={request.Id}) nije pronađen.");

        GoodsReceiptLines.EnsureDraft(receipt);

        var items = await GoodsReceiptLines.BuildAsync(
            ctx,
            request.Items.Select(x => new GoodsReceiptLines.Line(x.StockItemId, x.Quantity, x.UnitPrice)).ToList(),
            ct);

        foreach (var existing in receipt.Items.ToList())
            ctx.GoodsReceiptItems.Remove(existing);

        foreach (var item in items)
        {
            item.GoodsReceiptId = receipt.Id;
            ctx.GoodsReceiptItems.Add(item);
        }

        receipt.SupplierName = request.SupplierName.Trim();
        receipt.SupplierDocumentNumber = string.IsNullOrWhiteSpace(request.SupplierDocumentNumber) ? null : request.SupplierDocumentNumber.Trim();
        receipt.ReceivedAtUtc = request.ReceivedAtUtc.AsUtc();
        receipt.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        receipt.TotalAmount = items.Sum(x => x.LineTotal);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
