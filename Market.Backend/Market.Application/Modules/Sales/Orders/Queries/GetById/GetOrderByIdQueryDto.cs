using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Queries.GetById;

public sealed class GetOrderByIdQueryDto
{
    public required int Id { get; init; }
    public required string ReferenceNumber { get; init; }
    public required string TableLabel { get; init; }
    public required int WaiterUserId { get; init; }
    public required string WaiterFullName { get; init; }
    public required DateTime OpenedAtUtc { get; init; }
    public DateTime? ClosedAtUtc { get; init; }
    public required OrderStatusType Status { get; init; }
    public required decimal TotalAmount { get; init; }
    public required decimal PaidAmount { get; init; }
    public required decimal RefundedAmount { get; init; }
    public required List<GetOrderByIdQueryDtoItem> Items { get; init; }
    public required List<GetOrderByIdQueryDtoPayment> Payments { get; init; }
    public required List<GetOrderByIdQueryDtoRefund> Refunds { get; init; }
}

public sealed class GetOrderByIdQueryDtoItem
{
    public required int Id { get; init; }
    public required string ProductName { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public required decimal Total { get; init; }
    public required OrderItemStatusType Status { get; init; }
    public string? CancelReason { get; init; }
    public required decimal RefundedQuantity { get; init; }
}

public sealed class GetOrderByIdQueryDtoPayment
{
    public required int Id { get; init; }
    public required string CurrencySymbol { get; init; }
    public required decimal Amount { get; init; }
    public required decimal ExchangeRate { get; init; }
    public required decimal AmountInBase { get; init; }
    public required PaymentMethodType Method { get; init; }
    public required DateTime PaidAtUtc { get; init; }
}

public sealed class GetOrderByIdQueryDtoRefund
{
    public required int Id { get; init; }
    public required string CurrencySymbol { get; init; }
    public required decimal Amount { get; init; }
    public required decimal ExchangeRate { get; init; }
    public required decimal AmountInBase { get; init; }
    public required PaymentMethodType Method { get; init; }
    public required string Reason { get; init; }
    public required bool ReturnToStock { get; init; }
    public required string RefundedByFullName { get; init; }
    public required DateTime RefundedAtUtc { get; init; }
}
