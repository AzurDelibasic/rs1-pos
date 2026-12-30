using Market.Application.Modules.Inventory.StockItems.Commands.Create;
using Market.Application.Modules.Inventory.StockItems.Commands.Delete;
using Market.Application.Modules.Inventory.StockItems.Commands.Update;
using Market.Application.Modules.Inventory.StockItems.Queries.GetById;
using Market.Application.Modules.Inventory.StockItems.Queries.List;
using Market.Application.Modules.Inventory.StockItems.Queries.Movements;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Management)]
public class StockItemsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateStockItemCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateStockItemCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteStockItemCommand { Id = id }, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetStockItemByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetStockItemByIdQuery { Id = id }, ct);
    }

    [HttpGet]
    public async Task<PageResult<ListStockItemsQueryDto>> List([FromQuery] ListStockItemsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}/movements")]
    public async Task<PageResult<ListStockMovementsQueryDto>> Movements(int id, [FromQuery] ListStockMovementsQuery query, CancellationToken ct)
    {
        query.StockItemId = id;
        return await sender.Send(query, ct);
    }
}
