using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Refund;

public sealed class AddOrderRefundCommand : IRequest<AddOrderRefundCommandDto>
{
    [JsonIgnore]
    public int OrderId { get; set; }

    public required string CurrencyCode { get; set; }

    public required PaymentMethodType Method { get; set; }

    public required string Reason { get; set; }

    public bool ReturnToStock { get; set; }

    public required List<AddOrderRefundCommandItem> Items { get; set; }
}

public sealed class AddOrderRefundCommandItem
{
    public required int OrderItemId { get; set; }

    public required decimal Quantity { get; set; }
}
