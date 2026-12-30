namespace Market.Application.Modules.Notifications.Commands.MarkAllRead;

public sealed class MarkAllNotificationsReadCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<MarkAllNotificationsReadCommand, int>
{
    public async Task<int> Handle(MarkAllNotificationsReadCommand request, CancellationToken ct)
    {
        var unread = await ctx.Notifications
            .Where(x => x.UserId == currentUser.UserId && !x.IsRead)
            .ToListAsync(ct);

        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var notification in unread)
        {
            notification.IsRead = true;
            notification.ReadAtUtc = now;
        }

        await ctx.SaveChangesAsync(ct);

        return unread.Count;
    }
}
