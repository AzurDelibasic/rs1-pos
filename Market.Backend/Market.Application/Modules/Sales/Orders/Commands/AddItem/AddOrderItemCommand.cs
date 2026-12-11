namespace Market.Application.Modules.Sales.Orders.Commands.AddItem;

public sealed class AddOrderItemCommand : IRequest<int>
{
    [JsonIgnore]
    public int TableId { get; set; }

    public required int ProductId { get; set; }

    public decimal Quantity { get; set; } = 1;
}
