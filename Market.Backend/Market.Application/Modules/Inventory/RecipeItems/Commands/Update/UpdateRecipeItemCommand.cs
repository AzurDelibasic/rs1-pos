namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Update;

public sealed class UpdateRecipeItemCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required int ProductId { get; set; }
    public required int StockItemId { get; set; }
    public required decimal Quantity { get; set; }
}
