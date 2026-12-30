using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Inventory;

public class GoodsReceiptEntity : BaseEntity
{
    public string Number { get; set; } = string.Empty;

    public string SupplierName { get; set; } = string.Empty;

    public string? SupplierDocumentNumber { get; set; }

    public DateTime ReceivedAtUtc { get; set; }

    public string? Note { get; set; }

    public GoodsReceiptStatus Status { get; set; } = GoodsReceiptStatus.Draft;

    public decimal TotalAmount { get; set; }

    public int? CreatedByUserId { get; set; }

    public MarketUserEntity? CreatedByUser { get; set; }

    public DateTime? PostedAtUtc { get; set; }

    public int? PostedByUserId { get; set; }

    public MarketUserEntity? PostedByUser { get; set; }

    public ICollection<GoodsReceiptItemEntity> Items { get; private set; } = new List<GoodsReceiptItemEntity>();

    public static class Constraints
    {
        public const int NumberMaxLength = 20;
        public const int SupplierNameMaxLength = 100;
        public const int SupplierDocumentNumberMaxLength = 50;
        public const int NoteMaxLength = 300;
        public const int MaxItems = 100;
        public const int AmountPrecision = 18;
        public const int AmountScale = 2;
    }
}
