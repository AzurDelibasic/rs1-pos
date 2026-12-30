namespace Market.Application.Modules.Inventory.RecipeItems.Queries.List;

public sealed class ListRecipeItemsQuery : BasePagedQuery<ListRecipeItemsQueryDto>
{
    public string? Search { get; init; }
    public int? ProductId { get; init; }
    public int? StockItemId { get; init; }
    public int? CategoryId { get; init; }
}
