using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Send;

public sealed class SendOrderCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<SendOrderCommand, Unit>
{
    public async Task<Unit> Handle(SendOrderCommand request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.OrderId}) nije pronađena.");

        OrderAccess.EnsureOpen(order);
        OrderAccess.EnsureCanWorkOn(order, currentUser);

        var newItems = order.Items
            .Where(x => !x.IsDeleted && x.Status == OrderItemStatusType.New)
            .ToList();

        if (newItems.Count == 0)
            throw new MarketBusinessRuleException("order.send.nothing", "Nema novih stavki za slanje.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var roundNumber = order.Items
            .Where(x => !x.IsDeleted && x.RoundNumber != null)
            .Select(x => x.RoundNumber!.Value)
            .DefaultIfEmpty(0)
            .Max() + 1;

        foreach (var item in newItems)
        {
            item.Status = OrderItemStatusType.Sent;
            item.SentAtUtc = now;
            item.RoundNumber = roundNumber;
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
