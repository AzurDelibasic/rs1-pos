using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Commands.Update;

public sealed class UpdateStockItemCommandValidator : AbstractValidator<UpdateStockItemCommand>
{
    public UpdateStockItemCommandValidator(IAppDbContext ctx)
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Naziv stavke je obavezan.")
            .MaximumLength(StockItemEntity.Constraints.NameMaxLength).WithMessage($"Naziv može imati najviše {StockItemEntity.Constraints.NameMaxLength} znakova.")
            .MustAsync(async (command, name, ct) =>
            {
                var normalized = name.Trim().ToLower();
                return !await ctx.StockItems.AnyAsync(x => x.Id != command.Id && x.Name.ToLower() == normalized, ct);
            })
            .WithMessage("Stavka zaliha sa ovim nazivom već postoji.");

        RuleFor(x => x.Unit)
            .IsInEnum().WithMessage("Jedinica mjere nije ispravna.");

        RuleFor(x => x.MinQuantity)
            .InclusiveBetween(0, StockItemEntity.Constraints.QuantityMax)
            .WithMessage($"Minimalna količina mora biti između 0 i {StockItemEntity.Constraints.QuantityMax:0}.");
    }
}
