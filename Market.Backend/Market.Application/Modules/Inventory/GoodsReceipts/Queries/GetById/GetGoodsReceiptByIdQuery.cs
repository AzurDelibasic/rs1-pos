namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.GetById;

public sealed class GetGoodsReceiptByIdQuery : IRequest<GetGoodsReceiptByIdQueryDto>
{
    public required int Id { get; set; }
}
