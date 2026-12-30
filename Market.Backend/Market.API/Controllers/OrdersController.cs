using Market.Application.Modules.Sales.Orders.Commands.AddItem;
using Market.Application.Modules.Sales.Orders.Commands.Pay;
using Market.Application.Modules.Sales.Orders.Commands.Refund;
using Market.Application.Modules.Sales.Orders.Commands.RemoveItem;
using Market.Application.Modules.Sales.Orders.Commands.Send;
using Market.Application.Modules.Sales.Orders.Commands.UpdateItem;
using Market.Application.Modules.Sales.Orders.Commands.Void;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Application.Modules.Sales.Orders.Queries.GetByTable;
using Market.Application.Modules.Sales.Orders.Queries.ListReceipts;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Staff)]
public class OrdersController(ISender sender) : ControllerBase
{
    [HttpGet("receipts")]
    public async Task<PageResult<ListReceiptsQueryDto>> ListReceipts([FromQuery] ListReceiptsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{orderId:int}")]
    public async Task<GetOrderByIdQueryDto> GetById(int orderId, CancellationToken ct)
    {
        return await sender.Send(new GetOrderByIdQuery { Id = orderId }, ct);
    }

    [HttpGet("table/{tableId:int}")]
    public async Task<GetTableOrderQueryDto?> GetByTable(int tableId, CancellationToken ct)
    {
        return await sender.Send(new GetTableOrderQuery { TableId = tableId }, ct);
    }

    [HttpPost("table/{tableId:int}/items")]
    public async Task<ActionResult<int>> AddItem(int tableId, AddOrderItemCommand command, CancellationToken ct)
    {
        command.TableId = tableId;
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetByTable), new { tableId }, new { id });
    }

    [HttpPut("{orderId:int}/items/{itemId:int}")]
    public async Task UpdateItem(int orderId, int itemId, UpdateOrderItemCommand command, CancellationToken ct)
    {
        command.OrderId = orderId;
        command.ItemId = itemId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{orderId:int}/items/{itemId:int}")]
    public async Task RemoveItem(int orderId, int itemId, CancellationToken ct)
    {
        await sender.Send(new RemoveOrderItemCommand { OrderId = orderId, ItemId = itemId }, ct);
    }

    [HttpPost("{orderId:int}/payments")]
    public async Task<AddOrderPaymentCommandDto> AddPayment(int orderId, AddOrderPaymentCommand command, CancellationToken ct)
    {
        command.OrderId = orderId;
        return await sender.Send(command, ct);
    }

    [HttpPost("{orderId:int}/items/{itemId:int}/void")]
    public async Task<VoidOrderItemCommandDto> VoidItem(int orderId, int itemId, VoidOrderItemCommand command, CancellationToken ct)
    {
        command.OrderId = orderId;
        command.ItemId = itemId;
        return await sender.Send(command, ct);
    }

    [HttpPost("{orderId:int}/refunds")]
    public async Task<AddOrderRefundCommandDto> AddRefund(int orderId, AddOrderRefundCommand command, CancellationToken ct)
    {
        command.OrderId = orderId;
        return await sender.Send(command, ct);
    }

    [HttpPost("{orderId:int}/send")]
    public async Task Send(int orderId, CancellationToken ct)
    {
        await sender.Send(new SendOrderCommand { OrderId = orderId }, ct);
    }
}
