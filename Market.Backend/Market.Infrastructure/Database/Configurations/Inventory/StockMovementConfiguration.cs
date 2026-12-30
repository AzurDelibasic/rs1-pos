using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovementEntity>
{
    public void Configure(EntityTypeBuilder<StockMovementEntity> builder)
    {
        builder
            .ToTable("StockMovements");

        builder
            .Property(x => x.Type)
            .IsRequired();

        builder
            .Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(StockItemEntity.Constraints.QuantityPrecision, StockItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.QuantityAfter)
            .IsRequired()
            .HasPrecision(StockItemEntity.Constraints.QuantityPrecision, StockItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.Note)
            .HasMaxLength(StockMovementEntity.Constraints.NoteMaxLength);

        builder
            .Property(x => x.OccurredAtUtc)
            .IsRequired();

        builder
            .HasIndex(x => new { x.StockItemId, x.OccurredAtUtc });

        builder
            .HasOne(x => x.StockItem)
            .WithMany()
            .HasForeignKey(x => x.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Order)
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.GoodsReceipt)
            .WithMany()
            .HasForeignKey(x => x.GoodsReceiptId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
