using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Queries.ListReceipts;

public sealed class ListReceiptsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListReceiptsQuery, PageResult<ListReceiptsQueryDto>>
{
    public async Task<PageResult<ListReceiptsQueryDto>> Handle(ListReceiptsQuery request, CancellationToken ct)
    {
        var q = ctx.Orders
            .AsNoTracking()
            .Where(x => x.Status == OrderStatusType.Paid);

        if (!currentUser.IsAdmin && !currentUser.IsManager)
            q = q.Where(x => x.WaiterUserId == currentUser.UserId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            q = q.Where(x => x.ReferenceNumber.Contains(search) || x.Table!.Label.Contains(search));
        }

        if (request.DateFromUtc is not null)
        {
            var from = request.DateFromUtc.Value.AsUtc().Date;
            q = q.Where(x => x.ClosedAtUtc >= from);
        }

        if (request.DateToUtc is not null)
        {
            var to = request.DateToUtc.Value.AsUtc().Date.AddDays(1);
            q = q.Where(x => x.ClosedAtUtc < to);
        }

        if (request.OnlyWithRefunds)
            q = q.Where(x => x.Refunds.Any());

        var projected = q
            .OrderByDescending(x => x.ClosedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListReceiptsQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                TableLabel = x.Table!.Label,
                WaiterFullName = x.WaiterUser!.Firstname + " " + x.WaiterUser.Lastname,
                ClosedAtUtc = x.ClosedAtUtc!.Value,
                TotalAmount = x.TotalAmount,
                RefundedAmount = x.Refunds.Sum(r => (decimal?)r.AmountInBase) ?? 0
            });

        return await PageResult<ListReceiptsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
