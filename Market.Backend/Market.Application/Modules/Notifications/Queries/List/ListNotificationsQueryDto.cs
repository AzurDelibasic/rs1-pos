using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Notifications;

namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryDto
{
    public required int Id { get; init; }
    public required NotificationType Type { get; init; }
    public int? StockItemId { get; init; }
    public string? StockItemName { get; init; }
    public StockUnitType? Unit { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal MinQuantity { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
