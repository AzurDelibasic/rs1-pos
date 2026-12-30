using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Commands.Update;

public sealed class UpdateStockItemCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required StockUnitType Unit { get; set; }
    public required decimal MinQuantity { get; set; }
    public required bool AllowNegative { get; set; }
    public required bool IsActive { get; set; }
}
