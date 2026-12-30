namespace Market.Application.Modules.Inventory.RecipeItems.Queries.GetById;

public sealed class GetRecipeItemByIdQuery : IRequest<GetRecipeItemByIdQueryDto>
{
    public required int Id { get; set; }
}
