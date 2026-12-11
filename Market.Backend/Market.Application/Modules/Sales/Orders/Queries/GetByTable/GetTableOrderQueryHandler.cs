using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Queries.GetByTable;

public sealed class GetTableOrderQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetTableOrderQuery, GetTableOrderQueryDto?>
{
    public async Task<GetTableOrderQueryDto?> Handle(GetTableOrderQuery request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .AsNoTracking()
            .Where(x => x.TableId == request.TableId && x.Status == OrderStatusType.Open)
            .Select(x => new GetTableOrderQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                TableId = x.TableId,
                WaiterUserId = x.WaiterUserId,
                WaiterFullName = x.WaiterUser!.Firstname + " " + x.WaiterUser.Lastname,
                OpenedAtUtc = x.OpenedAtUtc,
                TotalAmount = x.TotalAmount,
                Items = x.Items
                    .Where(i => i.Status != OrderItemStatusType.Cancelled)
                    .OrderBy(i => i.Id)
                    .Select(i => new GetTableOrderQueryDtoItem
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product!.Name,
                        Station = i.Product.Station,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        Total = i.Total,
                        Status = i.Status,
                        SentAtUtc = i.SentAtUtc,
                        RoundNumber = i.RoundNumber
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (order is null)
            return null;

        if (!currentUser.IsAdmin && !currentUser.IsManager && order.WaiterUserId != currentUser.UserId)
            throw new MarketForbiddenException($"Sto je zauzeo konobar {order.WaiterFullName}.");

        return order;
    }
}
