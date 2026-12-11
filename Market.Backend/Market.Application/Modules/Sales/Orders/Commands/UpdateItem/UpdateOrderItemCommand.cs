namespace Market.Application.Modules.Sales.Orders.Commands.UpdateItem;

public sealed class UpdateOrderItemCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int OrderId { get; set; }

    [JsonIgnore]
    public int ItemId { get; set; }

    public required decimal Quantity { get; set; }
}
