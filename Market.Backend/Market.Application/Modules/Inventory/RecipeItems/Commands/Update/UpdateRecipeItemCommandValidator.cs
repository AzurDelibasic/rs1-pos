using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Update;

public sealed class UpdateRecipeItemCommandValidator : AbstractValidator<UpdateRecipeItemCommand>
{
    public UpdateRecipeItemCommandValidator(IAppDbContext ctx)
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Artikal je obavezan.");

        RuleFor(x => x.StockItemId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("Stavka zaliha je obavezna.")
            .MustAsync(async (command, stockItemId, ct) =>
                !await ctx.RecipeItems.AnyAsync(x => x.Id != command.Id && x.ProductId == command.ProductId && x.StockItemId == stockItemId, ct))
            .WithMessage("Ova stavka zaliha je već u normativu izabranog artikla.");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(RecipeItemEntity.Constraints.QuantityMin, RecipeItemEntity.Constraints.QuantityMax)
            .WithMessage($"Količina mora biti između {RecipeItemEntity.Constraints.QuantityMin} i {RecipeItemEntity.Constraints.QuantityMax:0}.");
    }
}
