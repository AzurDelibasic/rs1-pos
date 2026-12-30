using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.RecipeItems.Queries.List;

public sealed class ListRecipeItemsQueryDto
{
    public required int Id { get; init; }
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required string CategoryName { get; init; }
    public required int StockItemId { get; init; }
    public required string StockItemName { get; init; }
    public required StockUnitType Unit { get; init; }
    public required decimal Quantity { get; init; }
}
