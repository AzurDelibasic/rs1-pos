using Market.Application.Modules.Inventory.RecipeItems.Commands.Create;
using Market.Application.Modules.Inventory.RecipeItems.Commands.Delete;
using Market.Application.Modules.Inventory.RecipeItems.Commands.Update;
using Market.Application.Modules.Inventory.RecipeItems.Queries.GetById;
using Market.Application.Modules.Inventory.RecipeItems.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Management)]
public class RecipeItemsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateRecipeItemCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateRecipeItemCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteRecipeItemCommand { Id = id }, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetRecipeItemByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetRecipeItemByIdQuery { Id = id }, ct);
    }

    [HttpGet]
    public async Task<PageResult<ListRecipeItemsQueryDto>> List([FromQuery] ListRecipeItemsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
