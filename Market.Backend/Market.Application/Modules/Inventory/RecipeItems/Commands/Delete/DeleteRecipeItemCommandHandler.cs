namespace Market.Application.Modules.Inventory.RecipeItems.Commands.Delete;

public sealed class DeleteRecipeItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteRecipeItemCommand, Unit>
{
    public async Task<Unit> Handle(DeleteRecipeItemCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Samo administrator i menadžer mogu brisati normative.");

        var entity = await ctx.RecipeItems
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Stavka normativa (ID={request.Id}) nije pronađena.");

        ctx.RecipeItems.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
