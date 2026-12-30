using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Create;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Delete;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Post;
using Market.Application.Modules.Inventory.GoodsReceipts.Commands.Update;
using Market.Application.Modules.Inventory.GoodsReceipts.Queries.GetById;
using Market.Application.Modules.Inventory.GoodsReceipts.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Management)]
public class GoodsReceiptsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateGoodsReceiptCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateGoodsReceiptCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteGoodsReceiptCommand { Id = id }, ct);
    }

    [HttpPost("{id:int}/post")]
    public async Task Post(int id, CancellationToken ct)
    {
        await sender.Send(new PostGoodsReceiptCommand { Id = id }, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetGoodsReceiptByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetGoodsReceiptByIdQuery { Id = id }, ct);
    }

    [HttpGet]
    public async Task<PageResult<ListGoodsReceiptsQueryDto>> List([FromQuery] ListGoodsReceiptsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
