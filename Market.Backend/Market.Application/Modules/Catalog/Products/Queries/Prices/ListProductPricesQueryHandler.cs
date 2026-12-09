namespace Market.Application.Modules.Catalog.Products.Queries.Prices;

public sealed class ListProductPricesQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<ListProductPricesQuery, PageResult<ListProductPricesQueryDto>>
{
    public async Task<PageResult<ListProductPricesQueryDto>> Handle(ListProductPricesQuery request, CancellationToken ct)
    {
        bool productExists = await ctx.Products
            .AnyAsync(x => x.Id == request.ProductId, ct);

        if (!productExists)
            throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var currentPriceId = await ctx.ProductPrices
            .Where(x => x.ProductId == request.ProductId && x.ValidFromUtc <= now)
            .OrderByDescending(x => x.ValidFromUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync(ct);

        var projected = ctx.ProductPrices
            .AsNoTracking()
            .Where(x => x.ProductId == request.ProductId)
            .OrderByDescending(x => x.ValidFromUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListProductPricesQueryDto
            {
                Id = x.Id,
                Price = x.Price,
                ValidFromUtc = x.ValidFromUtc,
                ChangedByUserFullName = x.ChangedByUser!.Firstname + " " + x.ChangedByUser.Lastname,
                IsCurrent = x.Id == currentPriceId,
                IsScheduled = x.ValidFromUtc > now
            });

        return await PageResult<ListProductPricesQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
