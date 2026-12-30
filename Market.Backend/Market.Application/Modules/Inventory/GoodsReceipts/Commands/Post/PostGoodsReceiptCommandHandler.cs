using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Post;

public sealed class PostGoodsReceiptCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<PostGoodsReceiptCommand, Unit>
{
    public async Task<Unit> Handle(PostGoodsReceiptCommand request, CancellationToken ct)
    {
        var receipt = await ctx.GoodsReceipts
            .Include(x => x.Items)
            .ThenInclude(x => x.StockItem)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (receipt is null)
            throw new MarketNotFoundException($"Prijem (ID={request.Id}) nije pronađen.");

        GoodsReceiptLines.EnsureDraft(receipt);

        if (receipt.Items.Count == 0)
            throw new MarketBusinessRuleException("goodsReceipt.empty", "Prijem bez stavki se ne može proknjižiti.");

        var inactive = receipt.Items.Select(x => x.StockItem!).FirstOrDefault(x => !x.IsActive);

        if (inactive is not null)
            throw new MarketBusinessRuleException("goodsReceipt.stockItem.inactive",
                $"Stavka {inactive.Name} nije aktivna i ne može se primiti na zalihu.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var changes = receipt.Items
            .OrderBy(x => x.StockItem!.Name)
            .Select(x => new StockLedger.StockChange(x.StockItem!, x.Quantity))
            .ToList();

        await StockLedger.RecordAsync(
            ctx,
            changes,
            StockMovementType.Receipt,
            null,
            receipt.Id,
            currentUser.UserId,
            receipt.SupplierName,
            now,
            ct);

        receipt.Status = GoodsReceiptStatus.Posted;
        receipt.PostedAtUtc = now;
        receipt.PostedByUserId = currentUser.UserId;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
