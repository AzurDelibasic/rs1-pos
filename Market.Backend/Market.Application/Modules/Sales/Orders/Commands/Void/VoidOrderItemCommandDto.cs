namespace Market.Application.Modules.Sales.Orders.Commands.Void;

public sealed class VoidOrderItemCommandDto
{
    public required decimal VoidedAmount { get; init; }
    public required decimal TotalAmount { get; init; }
    public required bool IsOrderCancelled { get; init; }
}
