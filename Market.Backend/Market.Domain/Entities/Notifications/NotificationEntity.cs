using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Inventory;

namespace Market.Domain.Entities.Notifications;

public class NotificationEntity : BaseEntity
{
    public int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public NotificationType Type { get; set; }

    public int? StockItemId { get; set; }

    public StockItemEntity? StockItem { get; set; }

    public decimal Quantity { get; set; }

    public decimal MinQuantity { get; set; }

    public bool IsRead { get; set; }

    public DateTime? ReadAtUtc { get; set; }
}
