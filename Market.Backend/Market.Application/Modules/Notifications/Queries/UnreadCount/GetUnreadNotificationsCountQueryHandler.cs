namespace Market.Application.Modules.Notifications.Queries.UnreadCount;

public sealed class GetUnreadNotificationsCountQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetUnreadNotificationsCountQuery, int>
{
    public async Task<int> Handle(GetUnreadNotificationsCountQuery request, CancellationToken ct)
    {
        return await ctx.Notifications
            .CountAsync(x => x.UserId == currentUser.UserId && !x.IsRead, ct);
    }
}
