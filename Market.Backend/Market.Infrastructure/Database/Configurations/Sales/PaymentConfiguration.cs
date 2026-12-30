using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class PaymentConfiguration : IEntityTypeConfiguration<PaymentEntity>
{
    public void Configure(EntityTypeBuilder<PaymentEntity> builder)
    {
        builder
            .ToTable("Payments");

        builder
            .Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(PaymentEntity.Constraints.AmountPrecision, PaymentEntity.Constraints.AmountScale);

        builder
            .Property(x => x.ExchangeRate)
            .IsRequired()
            .HasPrecision(PaymentEntity.Constraints.RatePrecision, PaymentEntity.Constraints.RateScale);

        builder
            .Property(x => x.AmountInBase)
            .IsRequired()
            .HasPrecision(PaymentEntity.Constraints.AmountPrecision, PaymentEntity.Constraints.AmountScale);

        builder
            .Property(x => x.ReceivedAmount)
            .IsRequired()
            .HasPrecision(PaymentEntity.Constraints.AmountPrecision, PaymentEntity.Constraints.AmountScale);

        builder
            .Property(x => x.ChangeAmount)
            .IsRequired()
            .HasPrecision(PaymentEntity.Constraints.AmountPrecision, PaymentEntity.Constraints.AmountScale);

        builder
            .Property(x => x.Method)
            .IsRequired();

        builder
            .Property(x => x.PaidAtUtc)
            .IsRequired();

        builder
            .HasOne(x => x.Order)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Shift)
            .WithMany()
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
