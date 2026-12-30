using Market.Application.Modules.Inventory;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Shifts;

namespace Market.Application.Modules.Sales.Orders.Commands.Refund;

public sealed class AddOrderRefundCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICurrencyConverter currencyConverter,
    TimeProvider timeProvider)
    : IRequestHandler<AddOrderRefundCommand, AddOrderRefundCommandDto>
{
    public async Task<AddOrderRefundCommandDto> Handle(AddOrderRefundCommand request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .Include(x => x.Items)
            .Include(x => x.Refunds)
                .ThenInclude(r => r.Items)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.OrderId}) nije pronađena.");

        if (order.Status != OrderStatusType.Paid)
            throw new MarketBusinessRuleException("order.refund.notPaid", "Povrat je moguć samo za naplaćen račun.");

        OrderAccess.EnsureCanWorkOn(order, currentUser);

        var shiftId = await ctx.Shifts
            .Where(x => x.UserId == currentUser.UserId && x.Status == ShiftStatusType.Open)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync(ct);

        if (shiftId is null)
            throw new MarketBusinessRuleException("order.refund.noShift",
                "Za povrat novca morate imati otvorenu smjenu, jer se novac vraća iz kase.");

        var refundedByItem = order.Refunds
            .Where(r => !r.IsDeleted)
            .SelectMany(r => r.Items)
            .GroupBy(i => i.OrderItemId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var refund = new RefundEntity
        {
            OrderId = order.Id,
            ShiftId = shiftId.Value,
            Method = request.Method,
            Reason = request.Reason.Trim(),
            ReturnToStock = request.ReturnToStock,
            RefundedByUserId = currentUser.UserId!.Value
        };

        foreach (var line in request.Items)
        {
            var item = order.Items.FirstOrDefault(x =>
                x.Id == line.OrderItemId && !x.IsDeleted && x.Status == OrderItemStatusType.Sent);

            if (item is null)
                throw new MarketNotFoundException($"Stavka (ID={line.OrderItemId}) ne postoji na ovom računu.");

            var alreadyRefunded = refundedByItem.GetValueOrDefault(item.Id);
            var available = item.Quantity - alreadyRefunded;

            if (line.Quantity > available)
                throw new MarketBusinessRuleException("order.refund.quantityTooHigh",
                    $"Za stavku je moguće vratiti najviše {available:0.###} kom.");

            refund.Items.Add(new RefundItemEntity
            {
                OrderItemId = item.Id,
                Quantity = line.Quantity,
                Total = Math.Round(item.UnitPrice * line.Quantity, 2, MidpointRounding.AwayFromZero)
            });
        }

        refund.AmountInBase = refund.Items.Sum(x => x.Total);

        var baseCurrency = await ctx.Currencies
            .Where(x => x.IsBase)
            .Select(x => new { x.Code, x.Symbol })
            .FirstAsync(ct);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var conversion = await currencyConverter.ConvertAsync(
            refund.AmountInBase, baseCurrency.Code, request.CurrencyCode, now, ct);

        var currency = await ctx.Currencies
            .Where(x => x.Code == conversion.To)
            .Select(x => new { x.Id, x.Symbol })
            .FirstAsync(ct);

        refund.CurrencyId = currency.Id;
        refund.Amount = conversion.ConvertedAmount;
        refund.ExchangeRate = conversion.ToRateToBase;
        refund.RefundedAtUtc = now;

        order.Refunds.Add(refund);

        if (request.ReturnToStock)
        {
            var productByItem = order.Items.ToDictionary(x => x.Id, x => x.ProductId);

            await StockLedger.ApplyRecipesAsync(
                ctx,
                refund.Items.Select(x => new StockLedger.ProductLine(productByItem[x.OrderItemId], x.Quantity)),
                StockMovementType.RefundReturn,
                order.Id,
                currentUser.UserId,
                now,
                ct);
        }

        await ctx.SaveChangesAsync(ct);

        var totalSold = order.Items
            .Where(x => !x.IsDeleted && x.Status == OrderItemStatusType.Sent)
            .Sum(x => x.Quantity);
        var totalRefunded = order.Refunds
            .Where(r => !r.IsDeleted)
            .SelectMany(r => r.Items)
            .Sum(x => x.Quantity);

        return new AddOrderRefundCommandDto
        {
            RefundId = refund.Id,
            AmountInBase = refund.AmountInBase,
            Amount = refund.Amount,
            CurrencySymbol = currency.Symbol,
            ExchangeRate = refund.ExchangeRate,
            IsFullyRefunded = totalRefunded >= totalSold
        };
    }
}
