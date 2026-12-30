using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Shifts;

namespace Market.Domain.Entities.Sales;

public class PaymentEntity : BaseEntity
{
    public int OrderId { get; set; }

    public OrderEntity? Order { get; set; }

    public int ShiftId { get; set; }

    public ShiftEntity? Shift { get; set; }

    public int CurrencyId { get; set; }

    public CurrencyEntity? Currency { get; set; }

    public decimal Amount { get; set; }

    public decimal ExchangeRate { get; set; }

    public decimal AmountInBase { get; set; }

    public decimal ReceivedAmount { get; set; }

    public decimal ChangeAmount { get; set; }

    public PaymentMethodType Method { get; set; } = PaymentMethodType.Cash;

    public DateTime PaidAtUtc { get; set; }

    public static class Constraints
    {
        public const int AmountPrecision = 18;
        public const int AmountScale = 2;
        public const int RatePrecision = 18;
        public const int RateScale = 6;
        public const decimal AmountMax = 1_000_000m;
        public const decimal RoundingTolerance = 0.01m;
        public static readonly string[] AllowedCurrencyCodes = ["BAM", "EUR"];
    }
}
