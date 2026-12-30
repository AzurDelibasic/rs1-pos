namespace Market.Application.Modules.Sales.Orders.Queries.GetById;

public sealed class GetOrderByIdQuery : IRequest<GetOrderByIdQueryDto>
{
    public required int Id { get; set; }
}
