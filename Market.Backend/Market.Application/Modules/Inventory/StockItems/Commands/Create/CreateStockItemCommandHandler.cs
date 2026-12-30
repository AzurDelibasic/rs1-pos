using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Commands.Create;

public sealed class CreateStockItemCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<CreateStockItemCommand, int>
{
    public async Task<int> Handle(CreateStockItemCommand request, CancellationToken ct)
    {
        var stockItem = new StockItemEntity
        {
            Name = request.Name.Trim(),
            Unit = request.Unit,
            MinQuantity = request.MinQuantity,
            AllowNegative = request.AllowNegative,
            IsActive = request.IsActive
        };

        ctx.StockItems.Add(stockItem);

        if (request.Quantity > 0)
        {
            await StockLedger.RecordAsync(
                ctx,
                [new StockLedger.StockChange(stockItem, request.Quantity)],
                StockMovementType.Initial,
                null,
                null,
                currentUser.UserId,
                null,
                timeProvider.GetUtcNow().UtcDateTime,
                ct);
        }

        await ctx.SaveChangesAsync(ct);

        return stockItem.Id;
    }
}
