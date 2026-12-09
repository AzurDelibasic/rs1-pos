namespace Market.Application.Modules.Catalog.Products.Commands.Prices.Change;

public sealed class ChangeProductPriceCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<ChangeProductPriceCommand, int>
{
    private static readonly TimeSpan AllowedDelay = TimeSpan.FromMinutes(5);

    public async Task<int> Handle(ChangeProductPriceCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        bool productExists = await ctx.Products
            .AnyAsync(x => x.Id == request.ProductId, ct);

        if (!productExists)
            throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

        var now = timeProvider.GetUtcNow().UtcDateTime.TruncateToMinute();
        var validFrom = (request.ValidFromUtc?.AsUtc() ?? now).TruncateToMinute();

        if (validFrom < now - AllowedDelay)
            throw new MarketBusinessRuleException("product.price.inPast",
                "Nova cijena ne može važiti unazad.");

        if (validFrom < now)
            validFrom = now;

        bool duplicate = await ctx.ProductPrices
            .AnyAsync(x => x.ProductId == request.ProductId && x.ValidFromUtc == validFrom, ct);

        if (duplicate)
            throw new MarketConflictException(
                "Za ovaj datum i vrijeme već postoji cijena. Obrišite staru cijenu prije unosa nove.");

        var price = new ProductPriceEntity
        {
            ProductId = request.ProductId,
            Price = request.Price,
            ValidFromUtc = validFrom,
            ChangedByUserId = userId
        };

        ctx.ProductPrices.Add(price);
        await ctx.SaveChangesAsync(ct);

        return price.Id;
    }
}
