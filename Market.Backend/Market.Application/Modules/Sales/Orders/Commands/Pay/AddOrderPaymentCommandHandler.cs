using Market.Application.Modules.Inventory;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Pay;

public sealed class AddOrderPaymentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICurrencyConverter currencyConverter,
    TimeProvider timeProvider)
    : IRequestHandler<AddOrderPaymentCommand, AddOrderPaymentCommandDto>
{
    public async Task<AddOrderPaymentCommandDto> Handle(AddOrderPaymentCommand request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .Include(x => x.Items)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.OrderId}) nije pronađena.");

        OrderAccess.EnsureOpen(order);
        OrderAccess.EnsureCanWorkOn(order, currentUser);

        var activeItems = order.Items
            .Where(x => !x.IsDeleted && x.Status != OrderItemStatusType.Cancelled)
            .ToList();

        if (activeItems.Count == 0)
            throw new MarketBusinessRuleException("order.pay.empty", "Račun nema stavki za naplatu.");

        if (activeItems.Any(x => x.Status == OrderItemStatusType.New))
            throw new MarketBusinessRuleException("order.pay.unsentItems",
                "Prije naplate pošaljite sve stavke na šank ili u kuhinju.");

        var paidAmount = order.Payments.Where(x => !x.IsDeleted).Sum(x => x.AmountInBase);
        var remainingAmount = order.TotalAmount - paidAmount;

        if (remainingAmount <= 0)
            throw new MarketBusinessRuleException("order.pay.alreadyPaid", "Račun je već u potpunosti naplaćen.");

        var baseCurrency = await ctx.Currencies
            .Where(x => x.IsBase)
            .Select(x => new { x.Code, x.Symbol })
            .FirstAsync(ct);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var conversion = await currencyConverter.ConvertAsync(request.Amount, request.CurrencyCode, baseCurrency.Code, now, ct);

        var amountInBase = conversion.ConvertedAmount;

        if (amountInBase > remainingAmount + PaymentEntity.Constraints.RoundingTolerance)
            throw new MarketBusinessRuleException("order.pay.tooMuch",
                $"Iznos naplate ({amountInBase:0.00} {baseCurrency.Symbol}) je veći od preostalog duga ({remainingAmount:0.00} {baseCurrency.Symbol}).");

        if (Math.Abs(amountInBase - remainingAmount) <= PaymentEntity.Constraints.RoundingTolerance)
            amountInBase = remainingAmount;

        var currencyId = await ctx.Currencies
            .Where(x => x.Code == conversion.From)
            .Select(x => x.Id)
            .FirstAsync(ct);

        var receivedAmount = request.Method == PaymentMethodType.Cash
            ? request.ReceivedAmount ?? request.Amount
            : request.Amount;

        var changeAmount = Math.Round(
            (receivedAmount - request.Amount) * conversion.FromRateToBase,
            2,
            MidpointRounding.AwayFromZero);

        var payment = new PaymentEntity
        {
            OrderId = order.Id,
            ShiftId = order.ShiftId,
            CurrencyId = currencyId,
            Amount = request.Amount,
            ExchangeRate = conversion.FromRateToBase,
            AmountInBase = amountInBase,
            ReceivedAmount = receivedAmount,
            ChangeAmount = changeAmount,
            Method = request.Method,
            PaidAtUtc = now
        };

        order.Payments.Add(payment);

        var newRemaining = remainingAmount - amountInBase;
        var isPaid = newRemaining <= 0;

        if (isPaid)
        {
            order.Status = OrderStatusType.Paid;
            order.ClosedAtUtc = now;

            await StockLedger.ApplyRecipesAsync(
                ctx,
                activeItems.Select(x => new StockLedger.ProductLine(x.ProductId, x.Quantity)),
                StockMovementType.Sale,
                order.Id,
                currentUser.UserId,
                now,
                ct);
        }

        await ctx.SaveChangesAsync(ct);

        return new AddOrderPaymentCommandDto
        {
            PaymentId = payment.Id,
            AmountInBase = amountInBase,
            ExchangeRate = conversion.FromRateToBase,
            ChangeAmount = changeAmount,
            RemainingAmount = isPaid ? 0 : newRemaining,
            IsOrderPaid = isPaid
        };
    }
}
