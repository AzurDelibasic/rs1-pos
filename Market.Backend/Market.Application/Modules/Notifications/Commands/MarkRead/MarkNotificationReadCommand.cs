namespace Market.Application.Modules.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
