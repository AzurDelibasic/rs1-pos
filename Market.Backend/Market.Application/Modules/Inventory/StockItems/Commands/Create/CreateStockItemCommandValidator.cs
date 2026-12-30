using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Commands.Create;

public sealed class CreateStockItemCommandValidator : AbstractValidator<CreateStockItemCommand>
{
    public CreateStockItemCommandValidator(IAppDbContext ctx)
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Naziv stavke je obavezan.")
            .MaximumLength(StockItemEntity.Constraints.NameMaxLength).WithMessage($"Naziv može imati najviše {StockItemEntity.Constraints.NameMaxLength} znakova.")
            .MustAsync(async (name, ct) =>
            {
                var normalized = name.Trim().ToLower();
                return !await ctx.StockItems.AnyAsync(x => x.Name.ToLower() == normalized, ct);
            })
            .WithMessage("Stavka zaliha sa ovim nazivom već postoji.");

        RuleFor(x => x.Unit)
            .IsInEnum().WithMessage("Jedinica mjere nije ispravna.");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(0, StockItemEntity.Constraints.QuantityMax)
            .WithMessage($"Početno stanje mora biti između 0 i {StockItemEntity.Constraints.QuantityMax:0}.");

        RuleFor(x => x.MinQuantity)
            .InclusiveBetween(0, StockItemEntity.Constraints.QuantityMax)
            .WithMessage($"Minimalna količina mora biti između 0 i {StockItemEntity.Constraints.QuantityMax:0}.");
    }
}
