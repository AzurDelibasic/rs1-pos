namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Post;

public sealed class PostGoodsReceiptCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
