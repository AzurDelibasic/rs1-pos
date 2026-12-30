namespace Market.Application.Modules.Inventory.RecipeItems.Queries.GetById;

public sealed class GetRecipeItemByIdQueryValidator : AbstractValidator<GetRecipeItemByIdQuery>
{
    public GetRecipeItemByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}
