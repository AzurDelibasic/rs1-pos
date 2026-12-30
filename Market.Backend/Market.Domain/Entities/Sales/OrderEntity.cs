using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;

namespace Market.Domain.Entities.Sales;

public class OrderEntity : BaseEntity
{
    public int TableId { get; set; }

    public TableEntity? Table { get; set; }

    public int ShiftId { get; set; }

    public ShiftEntity? Shift { get; set; }

    public int WaiterUserId { get; set; }

    public MarketUserEntity? WaiterUser { get; set; }

    public string ReferenceNumber { get; set; } = string.Empty;

    public DateTime OpenedAtUtc { get; set; }

    public DateTime? ClosedAtUtc { get; set; }

    public OrderStatusType Status { get; set; } = OrderStatusType.Open;

    public decimal TotalAmount { get; set; }

    public string? Note { get; set; }

    public ICollection<OrderItemEntity> Items { get; private set; } = new List<OrderItemEntity>();

    public ICollection<PaymentEntity> Payments { get; private set; } = new List<PaymentEntity>();

    public ICollection<RefundEntity> Refunds { get; private set; } = new List<RefundEntity>();

    public static class Constraints
    {
        public const int ReferenceNumberMaxLength = 20;
        public const int NoteMaxLength = 500;
        public const int AmountPrecision = 18;
        public const int AmountScale = 2;
    }
}
