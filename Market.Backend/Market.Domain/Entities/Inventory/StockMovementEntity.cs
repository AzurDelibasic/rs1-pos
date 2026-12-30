using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Sales;

namespace Market.Domain.Entities.Inventory;

public class StockMovementEntity : BaseEntity
{
    public int StockItemId { get; set; }

    public StockItemEntity? StockItem { get; set; }

    public StockMovementType Type { get; set; }

    public decimal Quantity { get; set; }

    public decimal QuantityAfter { get; set; }

    public int? OrderId { get; set; }

    public OrderEntity? Order { get; set; }

    public int? GoodsReceiptId { get; set; }

    public GoodsReceiptEntity? GoodsReceipt { get; set; }

    public int? UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public string? Note { get; set; }

    public DateTime OccurredAtUtc { get; set; }

    public static class Constraints
    {
        public const int NoteMaxLength = 300;
    }
}
