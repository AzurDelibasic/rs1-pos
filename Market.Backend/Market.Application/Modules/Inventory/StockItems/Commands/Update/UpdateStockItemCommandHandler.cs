namespace Market.Application.Modules.Inventory.StockItems.Commands.Update;

public sealed class UpdateStockItemCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateStockItemCommand, Unit>
{
    public async Task<Unit> Handle(UpdateStockItemCommand request, CancellationToken ct)
    {
        var entity = await ctx.StockItems
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Stavka zaliha (ID={request.Id}) nije pronađena.");

        if (entity.AllowNegative && !request.AllowNegative && entity.Quantity < 0)
            throw new MarketBusinessRuleException("stockItem.negative.blocked",
                $"Stavka {entity.Name} je trenutno u minusu ({entity.Quantity:0.###}). Prvo uskladite stanje prijemom ili inventurom.");

        entity.Name = request.Name.Trim();
        entity.Unit = request.Unit;
        entity.MinQuantity = request.MinQuantity;
        entity.AllowNegative = request.AllowNegative;
        entity.IsActive = request.IsActive;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
