using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.RemoveItem;

public sealed class RemoveOrderItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<RemoveOrderItemCommand, Unit>
{
    public async Task<Unit> Handle(RemoveOrderItemCommand request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.OrderId}) nije pronađena.");

        OrderAccess.EnsureOpen(order);
        OrderAccess.EnsureCanWorkOn(order, currentUser);

        var item = order.Items.FirstOrDefault(x => x.Id == request.ItemId && !x.IsDeleted);

        if (item is null)
            throw new MarketNotFoundException($"Stavka (ID={request.ItemId}) nije pronađena.");

        if (item.Status != OrderItemStatusType.New)
            throw new MarketBusinessRuleException("order.item.alreadySent",
                "Poslana stavka se ne može mijenjati ni brisati. Za nju se koristi storno.");

        ctx.OrderItems.Remove(item);
        item.IsDeleted = true;

        bool hasItemsLeft = order.Items
            .Any(x => !x.IsDeleted && x.Status != OrderItemStatusType.Cancelled);

        if (hasItemsLeft)
            OrderAccess.RecalculateTotal(order);
        else
            ctx.Orders.Remove(order);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
