using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Create;

public sealed class CreateGoodsReceiptCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<CreateGoodsReceiptCommand, int>
{
    public async Task<int> Handle(CreateGoodsReceiptCommand request, CancellationToken ct)
    {
        var items = await GoodsReceiptLines.BuildAsync(
            ctx,
            request.Items.Select(x => new GoodsReceiptLines.Line(x.StockItemId, x.Quantity, x.UnitPrice)).ToList(),
            ct);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var dayStart = now.Date;

        var receiptsToday = await ctx.GoodsReceipts
            .IgnoreQueryFilters()
            .CountAsync(x => x.CreatedAtUtc >= dayStart, ct);

        var receipt = new GoodsReceiptEntity
        {
            Number = $"P{now:yyyyMMdd}-{receiptsToday + 1:D3}",
            SupplierName = request.SupplierName.Trim(),
            SupplierDocumentNumber = string.IsNullOrWhiteSpace(request.SupplierDocumentNumber) ? null : request.SupplierDocumentNumber.Trim(),
            ReceivedAtUtc = request.ReceivedAtUtc.AsUtc(),
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            Status = GoodsReceiptStatus.Draft,
            CreatedByUserId = currentUser.UserId,
            TotalAmount = items.Sum(x => x.LineTotal)
        };

        foreach (var item in items)
            receipt.Items.Add(item);

        ctx.GoodsReceipts.Add(receipt);
        await ctx.SaveChangesAsync(ct);

        return receipt.Id;
    }
}
