using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts;

public static class GoodsReceiptLines
{
    public sealed record Line(int StockItemId, decimal Quantity, decimal UnitPrice);

    public static decimal CalculateLineTotal(decimal quantity, decimal unitPrice) =>
        Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);

    public static async Task<List<GoodsReceiptItemEntity>> BuildAsync(
        IAppDbContext ctx,
        IReadOnlyList<Line> lines,
        CancellationToken ct)
    {
        var stockItemIds = lines.Select(x => x.StockItemId).Distinct().ToList();

        var stockItems = await ctx.StockItems
            .Where(x => stockItemIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);

        var missingId = stockItemIds.FirstOrDefault(id => !stockItems.ContainsKey(id));

        if (missingId != 0)
            throw new MarketNotFoundException($"Stavka zaliha (ID={missingId}) nije pronađena.");

        var inactive = stockItems.Values.FirstOrDefault(x => !x.IsActive);

        if (inactive is not null)
            throw new MarketBusinessRuleException("goodsReceipt.stockItem.inactive",
                $"Stavka {inactive.Name} nije aktivna i ne može se primiti na zalihu.");

        return lines
            .Select(x =>
            {
                var unitPrice = Math.Round(x.UnitPrice, 2, MidpointRounding.AwayFromZero);

                return new GoodsReceiptItemEntity
                {
                    StockItemId = x.StockItemId,
                    StockItem = stockItems[x.StockItemId],
                    Quantity = x.Quantity,
                    UnitPrice = unitPrice,
                    LineTotal = CalculateLineTotal(x.Quantity, unitPrice)
                };
            })
            .ToList();
    }

    public static void EnsureDraft(GoodsReceiptEntity receipt)
    {
        if (receipt.Status != GoodsReceiptStatus.Draft)
            throw new MarketBusinessRuleException("goodsReceipt.posted",
                $"Prijem {receipt.Number} je proknjižen i ne može se mijenjati ni brisati.");
    }
}
