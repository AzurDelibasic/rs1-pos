using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Queries.GetById;

public sealed class GetOrderByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryDto>
{
    public async Task<GetOrderByIdQueryDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetOrderByIdQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                TableLabel = x.Table!.Label,
                WaiterUserId = x.WaiterUserId,
                WaiterFullName = x.WaiterUser!.Firstname + " " + x.WaiterUser.Lastname,
                OpenedAtUtc = x.OpenedAtUtc,
                ClosedAtUtc = x.ClosedAtUtc,
                Status = x.Status,
                TotalAmount = x.TotalAmount,
                PaidAmount = x.Payments.Sum(p => (decimal?)p.AmountInBase) ?? 0,
                RefundedAmount = x.Refunds.Sum(r => (decimal?)r.AmountInBase) ?? 0,
                Items = x.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new GetOrderByIdQueryDtoItem
                    {
                        Id = i.Id,
                        ProductName = i.Product!.Name,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        Total = i.Total,
                        Status = i.Status,
                        CancelReason = i.CancelReason,
                        RefundedQuantity = ctx.RefundItems
                            .Where(r => r.OrderItemId == i.Id)
                            .Sum(r => (decimal?)r.Quantity) ?? 0
                    })
                    .ToList(),
                Payments = x.Payments
                    .OrderBy(p => p.Id)
                    .Select(p => new GetOrderByIdQueryDtoPayment
                    {
                        Id = p.Id,
                        CurrencySymbol = p.Currency!.Symbol,
                        Amount = p.Amount,
                        ExchangeRate = p.ExchangeRate,
                        AmountInBase = p.AmountInBase,
                        Method = p.Method,
                        PaidAtUtc = p.PaidAtUtc
                    })
                    .ToList(),
                Refunds = x.Refunds
                    .OrderBy(r => r.Id)
                    .Select(r => new GetOrderByIdQueryDtoRefund
                    {
                        Id = r.Id,
                        CurrencySymbol = r.Currency!.Symbol,
                        Amount = r.Amount,
                        ExchangeRate = r.ExchangeRate,
                        AmountInBase = r.AmountInBase,
                        Method = r.Method,
                        Reason = r.Reason,
                        ReturnToStock = r.ReturnToStock,
                        RefundedByFullName = r.RefundedByUser!.Firstname + " " + r.RefundedByUser.Lastname,
                        RefundedAtUtc = r.RefundedAtUtc
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.Id}) nije pronađena.");

        if (!currentUser.IsAdmin && !currentUser.IsManager && order.WaiterUserId != currentUser.UserId)
            throw new MarketForbiddenException("Možete pregledati samo svoje račune.");

        return order;
    }
}
