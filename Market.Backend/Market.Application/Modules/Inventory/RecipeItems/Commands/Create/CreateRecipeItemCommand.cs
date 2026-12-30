namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Create;

public sealed class CreateRecipeItemCommand : IRequest<int>
{
    public required int ProductId { get; set; }
    public required int StockItemId { get; set; }
    public required decimal Quantity { get; set; }
}
