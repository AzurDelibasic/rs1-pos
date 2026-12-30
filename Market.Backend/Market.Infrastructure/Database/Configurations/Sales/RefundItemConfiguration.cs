using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class RefundItemConfiguration : IEntityTypeConfiguration<RefundItemEntity>
{
    public void Configure(EntityTypeBuilder<RefundItemEntity> builder)
    {
        builder
            .ToTable("RefundItems");

        builder
            .Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(OrderItemEntity.Constraints.QuantityPrecision, OrderItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.Total)
            .IsRequired()
            .HasPrecision(OrderEntity.Constraints.AmountPrecision, OrderEntity.Constraints.AmountScale);

        builder
            .HasOne(x => x.Refund)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.RefundId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.OrderItem)
            .WithMany()
            .HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
