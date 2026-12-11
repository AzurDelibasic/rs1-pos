using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Venue;

namespace Market.Application.Modules.Venue.FloorPlan.Queries.GetFloorPlan;

public sealed class GetFloorPlanQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetFloorPlanQuery, GetFloorPlanQueryDto>
{
    public async Task<GetFloorPlanQueryDto> Handle(GetFloorPlanQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var openOrders = ctx.Orders.Where(o => o.Status == OrderStatusType.Open);

        var regions = await ctx.Regions
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.Name)
            .ThenBy(r => r.Id)
            .Select(r => new GetFloorPlanQueryDtoRegion
            {
                Id = r.Id,
                Name = r.Name,
                Tables = r.Tables
                    .Where(t => t.IsActive)
                    .OrderBy(t => t.Label)
                    .ThenBy(t => t.Id)
                    .Select(t => new GetFloorPlanQueryDtoTable
                    {
                        Id = t.Id,
                        Label = t.Label,
                        Seats = t.Seats,
                        Status = openOrders.Any(o => o.TableId == t.Id)
                            ? TableStatusType.Occupied
                            : TableStatusType.Free,
                        OrderId = openOrders.Where(o => o.TableId == t.Id).Select(o => (int?)o.Id).FirstOrDefault(),
                        WaiterFullName = openOrders.Where(o => o.TableId == t.Id)
                            .Select(o => o.WaiterUser!.Firstname + " " + o.WaiterUser.Lastname)
                            .FirstOrDefault(),
                        OrderTotal = openOrders.Where(o => o.TableId == t.Id).Select(o => (decimal?)o.TotalAmount).FirstOrDefault(),
                        IsMine = openOrders.Any(o => o.TableId == t.Id && o.WaiterUserId == userId)
                    })
                    .ToList()
            })
            .ToListAsync(ct);

        return new GetFloorPlanQueryDto
        {
            Regions = regions
        };
    }
}
