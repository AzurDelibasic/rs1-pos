namespace Market.Application.Modules.Sales.Orders.Commands.Void;

public sealed class VoidOrderItemCommand : IRequest<VoidOrderItemCommandDto>
{
    [JsonIgnore]
    public int OrderId { get; set; }

    [JsonIgnore]
    public int ItemId { get; set; }

    public required decimal Quantity { get; set; }

    public required string Reason { get; set; }

    public bool ReturnToStock { get; set; }
}
