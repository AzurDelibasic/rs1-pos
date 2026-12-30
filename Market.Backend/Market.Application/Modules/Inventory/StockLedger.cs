using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Notifications;

namespace Market.Application.Modules.Inventory;

public static class StockLedger
{
    public sealed record ProductLine(int ProductId, decimal Quantity);

    public sealed record StockChange(StockItemEntity Item, decimal Change);

    public static bool IsOutgoing(StockMovementType type) =>
        type is StockMovementType.Sale or StockMovementType.Waste;

    public static NotificationType? DetectAlert(decimal before, decimal after, decimal minQuantity)
    {
        if (after < 0 && before >= 0)
            return NotificationType.NegativeStock;

        if (after < minQuantity && before >= minQuantity)
            return NotificationType.LowStock;

        return null;
    }

    public static async Task ApplyRecipesAsync(
        IAppDbContext ctx,
        IEnumerable<ProductLine> lines,
        StockMovementType type,
        int? orderId,
        int? userId,
        DateTime now,
        CancellationToken ct)
    {
        var quantitiesByProduct = lines
            .Where(x => x.Quantity > 0)
            .GroupBy(x => x.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        if (quantitiesByProduct.Count == 0)
            return;

        var productIds = quantitiesByProduct.Keys.ToList();

        var recipes = await ctx.RecipeItems
            .Where(x => productIds.Contains(x.ProductId))
            .Select(x => new { x.ProductId, x.StockItemId, x.Quantity })
            .ToListAsync(ct);

        if (recipes.Count == 0)
            return;

        var requiredByStockItem = recipes
            .GroupBy(x => x.StockItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity * quantitiesByProduct[x.ProductId]));

        var stockItemIds = requiredByStockItem.Keys.ToList();

        var stockItems = await ctx.StockItems
            .Where(x => stockItemIds.Contains(x.Id))
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

        var sign = IsOutgoing(type) ? -1 : 1;

        var changes = stockItems
            .Select(x => new StockChange(x, Math.Round(requiredByStockItem[x.Id] * sign, 3, MidpointRounding.AwayFromZero)))
            .ToList();

        await RecordAsync(ctx, changes, type, orderId, null, userId, null, now, ct);
    }

    public static async Task RecordAsync(
        IAppDbContext ctx,
        IReadOnlyList<StockChange> changes,
        StockMovementType type,
        int? orderId,
        int? goodsReceiptId,
        int? userId,
        string? note,
        DateTime now,
        CancellationToken ct)
    {
        foreach (var change in changes)
        {
            var after = change.Item.Quantity + change.Change;

            if (change.Change < 0 && after < 0 && !change.Item.AllowNegative)
                throw new MarketBusinessRuleException("stock.insufficient",
                    $"Nema dovoljno zalihe za stavku {change.Item.Name}: na stanju je {change.Item.Quantity:0.###}, a potrebno je {-change.Change:0.###}.");
        }

        var alerts = new List<(StockItemEntity Item, NotificationType Type)>();

        foreach (var change in changes)
        {
            if (change.Change == 0)
                continue;

            var before = change.Item.Quantity;
            var after = before + change.Change;

            change.Item.Quantity = after;

            ctx.StockMovements.Add(new StockMovementEntity
            {
                StockItemId = change.Item.Id,
                StockItem = change.Item,
                Type = type,
                Quantity = change.Change,
                QuantityAfter = after,
                OrderId = orderId,
                GoodsReceiptId = goodsReceiptId,
                UserId = userId,
                Note = note,
                OccurredAtUtc = now
            });

            var alert = DetectAlert(before, after, change.Item.MinQuantity);

            if (alert is not null)
                alerts.Add((change.Item, alert.Value));
        }

        if (alerts.Count == 0)
            return;

        var recipientIds = await ctx.Users
            .Where(x => x.IsEnabled && (x.IsAdmin || x.IsManager))
            .Select(x => x.Id)
            .ToListAsync(ct);

        foreach (var (item, alertType) in alerts)
        {
            foreach (var recipientId in recipientIds)
            {
                ctx.Notifications.Add(new NotificationEntity
                {
                    UserId = recipientId,
                    Type = alertType,
                    StockItem = item,
                    StockItemId = item.Id,
                    Quantity = item.Quantity,
                    MinQuantity = item.MinQuantity
                });
            }
        }
    }
}
