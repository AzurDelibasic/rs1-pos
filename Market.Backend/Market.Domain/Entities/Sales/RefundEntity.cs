using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Shifts;

namespace Market.Domain.Entities.Sales;

public class RefundEntity : BaseEntity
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

    public PaymentMethodType Method { get; set; } = PaymentMethodType.Cash;

    public string Reason { get; set; } = string.Empty;

    public bool ReturnToStock { get; set; }

    public int RefundedByUserId { get; set; }

    public MarketUserEntity? RefundedByUser { get; set; }

    public DateTime RefundedAtUtc { get; set; }

    public ICollection<RefundItemEntity> Items { get; private set; } = new List<RefundItemEntity>();

    public static class Constraints
    {
        public const int ReasonMaxLength = 300;
    }
}
