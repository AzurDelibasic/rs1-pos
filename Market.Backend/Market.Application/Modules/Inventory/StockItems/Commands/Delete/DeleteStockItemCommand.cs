namespace Market.Application.Modules.Inventory.StockItems.Commands.Delete;

public sealed class DeleteStockItemCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
