namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Delete;

public sealed class DeleteRecipeItemCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
