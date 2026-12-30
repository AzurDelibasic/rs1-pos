using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Notifications;

namespace Market.Infrastructure.Database.Configurations.Notifications;

public class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder
            .ToTable("Notifications");

        builder
            .Property(x => x.Type)
            .IsRequired();

        builder
            .Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(StockItemEntity.Constraints.QuantityPrecision, StockItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.MinQuantity)
            .IsRequired()
            .HasPrecision(StockItemEntity.Constraints.QuantityPrecision, StockItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.IsRead)
            .IsRequired();

        builder
            .HasIndex(x => new { x.UserId, x.IsRead });

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.StockItem)
            .WithMany()
            .HasForeignKey(x => x.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
