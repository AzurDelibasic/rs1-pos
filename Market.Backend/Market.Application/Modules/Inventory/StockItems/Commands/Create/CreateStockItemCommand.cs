using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Commands.Create;

public sealed class CreateStockItemCommand : IRequest<int>
{
    public required string Name { get; set; }
    public required StockUnitType Unit { get; set; }
    public required decimal Quantity { get; set; }
    public required decimal MinQuantity { get; set; }
    public bool AllowNegative { get; set; }
    public bool IsActive { get; set; } = true;
}
