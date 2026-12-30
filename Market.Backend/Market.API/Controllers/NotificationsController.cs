using Market.Application.Modules.Notifications.Commands.MarkAllRead;
using Market.Application.Modules.Notifications.Commands.MarkRead;
using Market.Application.Modules.Notifications.Queries.List;
using Market.Application.Modules.Notifications.Queries.UnreadCount;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Management)]
public class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListNotificationsQueryDto>> List([FromQuery] ListNotificationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("unread-count")]
    public async Task<int> UnreadCount(CancellationToken ct)
    {
        return await sender.Send(new GetUnreadNotificationsCountQuery(), ct);
    }

    [HttpPut("{id:int}/read")]
    public async Task MarkRead(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationReadCommand { Id = id }, ct);
    }

    [HttpPut("read-all")]
    public async Task<int> MarkAllRead(CancellationToken ct)
    {
        return await sender.Send(new MarkAllNotificationsReadCommand(), ct);
    }
}
