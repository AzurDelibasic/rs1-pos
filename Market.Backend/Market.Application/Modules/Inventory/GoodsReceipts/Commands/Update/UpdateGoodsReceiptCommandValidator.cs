using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Update;

public sealed class UpdateGoodsReceiptCommandValidator : AbstractValidator<UpdateGoodsReceiptCommand>
{
    public UpdateGoodsReceiptCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("Dobavljač je obavezan.")
            .MaximumLength(GoodsReceiptEntity.Constraints.SupplierNameMaxLength)
            .WithMessage($"Naziv dobavljača može imati najviše {GoodsReceiptEntity.Constraints.SupplierNameMaxLength} znakova.");

        RuleFor(x => x.SupplierDocumentNumber)
            .MaximumLength(GoodsReceiptEntity.Constraints.SupplierDocumentNumberMaxLength)
            .WithMessage($"Broj dokumenta može imati najviše {GoodsReceiptEntity.Constraints.SupplierDocumentNumberMaxLength} znakova.");

        RuleFor(x => x.Note)
            .MaximumLength(GoodsReceiptEntity.Constraints.NoteMaxLength)
            .WithMessage($"Napomena može imati najviše {GoodsReceiptEntity.Constraints.NoteMaxLength} znakova.");

        RuleFor(x => x.ReceivedAtUtc)
            .Must(date => date.AsUtc().Date <= timeProvider.GetUtcNow().UtcDateTime.Date.AddDays(1))
            .WithMessage("Datum prijema ne može biti u budućnosti.");

        RuleFor(x => x.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Prijem mora imati barem jednu stavku.")
            .Must(items => items.Count <= GoodsReceiptEntity.Constraints.MaxItems)
            .WithMessage($"Prijem može imati najviše {GoodsReceiptEntity.Constraints.MaxItems} stavki.")
            .Must(items => items.Select(i => i.StockItemId).Distinct().Count() == items.Count)
            .WithMessage("Ista stavka zaliha je navedena više puta.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.StockItemId)
                .GreaterThan(0).WithMessage("Stavka zaliha je obavezna.");

            item.RuleFor(i => i.Quantity)
                .InclusiveBetween(GoodsReceiptItemEntity.Constraints.QuantityMin, GoodsReceiptItemEntity.Constraints.QuantityMax)
                .WithMessage($"Količina mora biti između {GoodsReceiptItemEntity.Constraints.QuantityMin} i {GoodsReceiptItemEntity.Constraints.QuantityMax:0}.");

            item.RuleFor(i => i.UnitPrice)
                .InclusiveBetween(0, GoodsReceiptItemEntity.Constraints.UnitPriceMax)
                .WithMessage($"Nabavna cijena mora biti između 0 i {GoodsReceiptItemEntity.Constraints.UnitPriceMax:0}.");
        });
    }
}
