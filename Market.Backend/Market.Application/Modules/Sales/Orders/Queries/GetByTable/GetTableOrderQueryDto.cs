using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Queries.GetByTable;

public sealed class GetTableOrderQueryDto
{
    public required int Id { get; init; }
    public required string ReferenceNumber { get; init; }
    public required int TableId { get; init; }
    public required int WaiterUserId { get; init; }
    public required string WaiterFullName { get; init; }
    public required DateTime OpenedAtUtc { get; init; }
    public required decimal TotalAmount { get; init; }
    public required List<GetTableOrderQueryDtoItem> Items { get; init; }
}

public sealed class GetTableOrderQueryDtoItem
{
    public required int Id { get; init; }
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required ProductStationType Station { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public required decimal Total { get; init; }
    public required OrderItemStatusType Status { get; init; }
    public DateTime? SentAtUtc { get; init; }
    public int? RoundNumber { get; init; }
}
