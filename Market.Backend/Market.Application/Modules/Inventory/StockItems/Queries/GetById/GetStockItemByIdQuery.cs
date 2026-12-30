namespace Market.Application.Modules.Inventory.StockItems.Queries.GetById;

public sealed class GetStockItemByIdQuery : IRequest<GetStockItemByIdQueryDto>
{
    public required int Id { get; set; }
}
