using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.UpdateItem;

public sealed class UpdateOrderItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateOrderItemCommand, Unit>
{
    public async Task<Unit> Handle(UpdateOrderItemCommand request, CancellationToken ct)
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

        item.Quantity = request.Quantity;
        item.Total = item.Quantity * item.UnitPrice;

        OrderAccess.RecalculateTotal(order);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
