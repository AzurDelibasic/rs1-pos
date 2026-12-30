namespace Market.Application.Modules.Inventory.StockItems.Commands.Delete;

public sealed class DeleteStockItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteStockItemCommand, Unit>
{
    public async Task<Unit> Handle(DeleteStockItemCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Samo administrator i menadžer mogu brisati stavke zaliha.");

        var entity = await ctx.StockItems
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Stavka zaliha (ID={request.Id}) nije pronađena.");

        var usedInRecipes = await ctx.RecipeItems
            .AnyAsync(x => x.StockItemId == entity.Id, ct);

        if (usedInRecipes)
            throw new MarketConflictException(
                $"Stavka {entity.Name} se koristi u normativima. Uklonite je iz normativa ili je deaktivirajte.");

        ctx.StockItems.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
