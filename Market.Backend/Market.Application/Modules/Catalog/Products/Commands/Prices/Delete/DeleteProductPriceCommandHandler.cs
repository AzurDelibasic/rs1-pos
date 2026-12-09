namespace Market.Application.Modules.Catalog.Products.Commands.Prices.Delete;

public sealed class DeleteProductPriceCommandHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<DeleteProductPriceCommand, Unit>
{
    public async Task<Unit> Handle(DeleteProductPriceCommand request, CancellationToken ct)
    {
        var price = await ctx.ProductPrices
            .FirstOrDefaultAsync(x => x.Id == request.PriceId && x.ProductId == request.ProductId, ct);

        if (price is null)
            throw new MarketNotFoundException($"Cijena (ID={request.PriceId}) nije pronađena.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (price.ValidFromUtc < now.AddMinutes(-1))
            throw new MarketBusinessRuleException("product.price.alreadyStarted",
                "Cijena koja je već počela važiti ne može se obrisati, jer je dio historije.");

        ctx.ProductPrices.Remove(price);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
