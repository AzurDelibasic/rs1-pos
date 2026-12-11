namespace Market.Application.Modules.Sales.Orders.Queries.GetByTable;

public sealed class GetTableOrderQuery : IRequest<GetTableOrderQueryDto?>
{
    public required int TableId { get; set; }
}
