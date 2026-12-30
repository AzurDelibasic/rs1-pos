using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Pay;

public sealed class AddOrderPaymentCommand : IRequest<AddOrderPaymentCommandDto>
{
    [JsonIgnore]
    public int OrderId { get; set; }

    public required string CurrencyCode { get; set; }

    public required decimal Amount { get; set; }

    public decimal? ReceivedAmount { get; set; }

    public required PaymentMethodType Method { get; set; }
}
