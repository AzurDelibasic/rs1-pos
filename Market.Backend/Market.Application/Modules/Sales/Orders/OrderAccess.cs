using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders;

public static class OrderAccess
{
    public static void EnsureCanWorkOn(OrderEntity order, IAppCurrentUser currentUser)
    {
        if (currentUser.IsAdmin || currentUser.IsManager)
            return;

        if (order.WaiterUserId != currentUser.UserId)
            throw new MarketForbiddenException("Sto je zauzet od strane drugog konobara.");
    }

    public static void EnsureOpen(OrderEntity order)
    {
        if (order.Status != OrderStatusType.Open)
            throw new MarketBusinessRuleException("order.notOpen", "Narudžba nije otvorena.");
    }

    public static void RecalculateTotal(OrderEntity order)
    {
        order.TotalAmount = order.Items
            .Where(i => !i.IsDeleted && i.Status != OrderItemStatusType.Cancelled)
            .Sum(i => i.Total);
    }
}
