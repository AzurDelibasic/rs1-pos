using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItemEntity>
{
    public void Configure(EntityTypeBuilder<OrderItemEntity> builder)
    {
        builder
            .ToTable("OrderItems");

        builder
            .Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(OrderItemEntity.Constraints.QuantityPrecision, OrderItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.UnitPrice)
            .IsRequired()
            .HasPrecision(OrderEntity.Constraints.AmountPrecision, OrderEntity.Constraints.AmountScale);

        builder
            .Property(x => x.VatRate)
            .IsRequired()
            .HasPrecision(OrderItemEntity.Constraints.VatRatePrecision, OrderItemEntity.Constraints.VatRateScale);

        builder
            .Property(x => x.Total)
            .IsRequired()
            .HasPrecision(OrderEntity.Constraints.AmountPrecision, OrderEntity.Constraints.AmountScale);

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.CancelReason)
            .HasMaxLength(OrderItemEntity.Constraints.CancelReasonMaxLength);

        builder
            .HasOne(x => x.CancelledByUser)
            .WithMany()
            .HasForeignKey(x => x.CancelledByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Order)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
