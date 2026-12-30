namespace Market.Application.Modules.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<MarkNotificationReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkNotificationReadCommand request, CancellationToken ct)
    {
        var notification = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == currentUser.UserId, ct);

        if (notification is null)
            throw new MarketNotFoundException($"Notifikacija (ID={request.Id}) nije pronađena.");

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAtUtc = timeProvider.GetUtcNow().UtcDateTime;
            await ctx.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}
