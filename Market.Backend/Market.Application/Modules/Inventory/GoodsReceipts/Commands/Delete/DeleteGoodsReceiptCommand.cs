namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Delete;

public sealed class DeleteGoodsReceiptCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
