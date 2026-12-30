using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

public class OrderItemEntity : BaseEntity
{
    public int OrderId { get; set; }

    public OrderEntity? Order { get; set; }

    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal VatRate { get; set; }

    public decimal Total { get; set; }

    public OrderItemStatusType Status { get; set; } = OrderItemStatusType.New;

    public DateTime? SentAtUtc { get; set; }

    public int? RoundNumber { get; set; }

    public string? CancelReason { get; set; }

    public DateTime? CancelledAtUtc { get; set; }

    public int? CancelledByUserId { get; set; }

    public MarketUserEntity? CancelledByUser { get; set; }

    public bool ReturnedToStock { get; set; }

    public static class Constraints
    {
        public const int QuantityPrecision = 10;
        public const int QuantityScale = 3;
        public const decimal QuantityMax = 100m;
        public const int VatRatePrecision = 5;
        public const int VatRateScale = 2;
        public const int CancelReasonMaxLength = 300;
    }
}
