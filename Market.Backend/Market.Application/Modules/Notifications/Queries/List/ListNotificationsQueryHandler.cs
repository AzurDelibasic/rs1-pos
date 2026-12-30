namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListNotificationsQuery, PageResult<ListNotificationsQueryDto>>
{
    public async Task<PageResult<ListNotificationsQueryDto>> Handle(ListNotificationsQuery request, CancellationToken ct)
    {
        var q = ctx.Notifications
            .AsNoTracking()
            .Where(x => x.UserId == currentUser.UserId);

        if (request.OnlyUnread)
            q = q.Where(x => !x.IsRead);

        var projected = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListNotificationsQueryDto
            {
                Id = x.Id,
                Type = x.Type,
                StockItemId = x.StockItemId,
                StockItemName = x.StockItem != null ? x.StockItem.Name : null,
                Unit = x.StockItem != null ? x.StockItem.Unit : null,
                Quantity = x.Quantity,
                MinQuantity = x.MinQuantity,
                IsRead = x.IsRead,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
