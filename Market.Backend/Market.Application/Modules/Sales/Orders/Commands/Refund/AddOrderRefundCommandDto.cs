namespace Market.Application.Modules.Sales.Orders.Commands.Refund;

public sealed class AddOrderRefundCommandDto
{
    public required int RefundId { get; init; }
    public required decimal AmountInBase { get; init; }
    public required decimal Amount { get; init; }
    public required string CurrencySymbol { get; init; }
    public required decimal ExchangeRate { get; init; }
    public required bool IsFullyRefunded { get; init; }
}
