namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Delete;

public sealed class DeleteGoodsReceiptCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteGoodsReceiptCommand, Unit>
{
    public async Task<Unit> Handle(DeleteGoodsReceiptCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Samo administrator i menadžer mogu brisati prijeme robe.");

        var receipt = await ctx.GoodsReceipts
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (receipt is null)
            throw new MarketNotFoundException($"Prijem (ID={request.Id}) nije pronađen.");

        GoodsReceiptLines.EnsureDraft(receipt);

        foreach (var item in receipt.Items.ToList())
            ctx.GoodsReceiptItems.Remove(item);

        ctx.GoodsReceipts.Remove(receipt);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
