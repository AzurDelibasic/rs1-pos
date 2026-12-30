using Market.Domain.Common;

namespace Market.Domain.Entities.Sales;

public class RefundItemEntity : BaseEntity
{
    public int RefundId { get; set; }

    public RefundEntity? Refund { get; set; }

    public int OrderItemId { get; set; }

    public OrderItemEntity? OrderItem { get; set; }

    public decimal Quantity { get; set; }

    public decimal Total { get; set; }
}
