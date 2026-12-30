namespace Market.Application.Modules.Sales.Orders.Commands.Pay;

public sealed class AddOrderPaymentCommandDto
{
    public required int PaymentId { get; init; }
    public required decimal AmountInBase { get; init; }
    public required decimal ExchangeRate { get; init; }
    public required decimal ChangeAmount { get; init; }
    public required decimal RemainingAmount { get; init; }
    public required bool IsOrderPaid { get; init; }
}
