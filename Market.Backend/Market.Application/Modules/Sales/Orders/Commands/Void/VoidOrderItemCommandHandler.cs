using Market.Application.Modules.Inventory;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Void;

public sealed class VoidOrderItemCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<VoidOrderItemCommand, VoidOrderItemCommandDto>
{
    public async Task<VoidOrderItemCommandDto> Handle(VoidOrderItemCommand request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .Include(x => x.Items)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.OrderId}) nije pronađena.");

        OrderAccess.EnsureOpen(order);
        OrderAccess.EnsureCanWorkOn(order, currentUser);

        var item = order.Items.FirstOrDefault(x => x.Id == request.ItemId && !x.IsDeleted);

        if (item is null)
            throw new MarketNotFoundException($"Stavka (ID={request.ItemId}) nije pronađena.");

        if (item.Status == OrderItemStatusType.New)
            throw new MarketBusinessRuleException("order.void.notSent",
                "Stavka još nije poslana. Umjesto storna je obrišite ili smanjite količinu.");

        if (item.Status == OrderItemStatusType.Cancelled)
            throw new MarketBusinessRuleException("order.void.alreadyCancelled", "Stavka je već stornirana.");

        if (request.Quantity > item.Quantity)
            throw new MarketBusinessRuleException("order.void.quantityTooHigh",
                $"Količina za storno ({request.Quantity:0.###}) je veća od količine stavke ({item.Quantity:0.###}).");

        var voidedAmount = Math.Round(item.UnitPrice * request.Quantity, 2, MidpointRounding.AwayFromZero);
        var paidAmount = order.Payments.Where(x => !x.IsDeleted).Sum(x => x.AmountInBase);

        if (order.TotalAmount - voidedAmount < paidAmount)
            throw new MarketBusinessRuleException("order.void.belowPaid",
                $"Storno bi spustio račun ispod već naplaćenog iznosa ({paidAmount:0.00}). Za naplaćene stavke koristite povrat.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var cancelled = item;

        if (request.Quantity < item.Quantity)
        {
            item.Quantity -= request.Quantity;
            item.Total = Math.Round(item.UnitPrice * item.Quantity, 2, MidpointRounding.AwayFromZero);

            cancelled = new OrderItemEntity
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                Quantity = request.Quantity,
                UnitPrice = item.UnitPrice,
                VatRate = item.VatRate,
                Total = voidedAmount,
                SentAtUtc = item.SentAtUtc,
                RoundNumber = item.RoundNumber
            };

            order.Items.Add(cancelled);
        }

        cancelled.Status = OrderItemStatusType.Cancelled;
        cancelled.CancelReason = request.Reason.Trim();
        cancelled.CancelledAtUtc = now;
        cancelled.CancelledByUserId = currentUser.UserId;
        cancelled.ReturnedToStock = request.ReturnToStock;

        if (!request.ReturnToStock)
        {
            await StockLedger.ApplyRecipesAsync(
                ctx,
                [new StockLedger.ProductLine(cancelled.ProductId, request.Quantity)],
                StockMovementType.Waste,
                order.Id,
                currentUser.UserId,
                now,
                ct);
        }

        OrderAccess.RecalculateTotal(order);

        bool isOrderCancelled = !order.Items
            .Any(x => !x.IsDeleted && x.Status != OrderItemStatusType.Cancelled);

        if (isOrderCancelled)
        {
            order.Status = OrderStatusType.Cancelled;
            order.ClosedAtUtc = now;
        }

        await ctx.SaveChangesAsync(ct);

        return new VoidOrderItemCommandDto
        {
            VoidedAmount = voidedAmount,
            TotalAmount = order.TotalAmount,
            IsOrderCancelled = isOrderCancelled
        };
    }
}
