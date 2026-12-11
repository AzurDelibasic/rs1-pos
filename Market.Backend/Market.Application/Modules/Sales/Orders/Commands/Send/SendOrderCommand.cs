namespace Market.Application.Modules.Sales.Orders.Commands.Send;

public sealed class SendOrderCommand : IRequest<Unit>
{
    public required int OrderId { get; set; }
}
