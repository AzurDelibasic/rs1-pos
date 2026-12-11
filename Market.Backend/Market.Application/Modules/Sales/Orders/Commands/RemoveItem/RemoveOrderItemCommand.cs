namespace Market.Application.Modules.Sales.Orders.Commands.RemoveItem;

public sealed class RemoveOrderItemCommand : IRequest<Unit>
{
    public required int OrderId { get; set; }

    public required int ItemId { get; set; }
}
