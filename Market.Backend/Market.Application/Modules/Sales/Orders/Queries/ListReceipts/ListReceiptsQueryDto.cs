namespace Market.Application.Modules.Sales.Orders.Queries.ListReceipts;

public sealed class ListReceiptsQueryDto
{
    public required int Id { get; init; }
    public required string ReferenceNumber { get; init; }
    public required string TableLabel { get; init; }
    public required string WaiterFullName { get; init; }
    public required DateTime ClosedAtUtc { get; init; }
    public required decimal TotalAmount { get; init; }
    public required decimal RefundedAmount { get; init; }
}
