using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory;

public class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItemEntity>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptItemEntity> builder)
    {
        builder
            .ToTable("GoodsReceiptItems");

        builder
            .Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(StockItemEntity.Constraints.QuantityPrecision, StockItemEntity.Constraints.QuantityScale);

        builder
            .Property(x => x.UnitPrice)
            .IsRequired()
            .HasPrecision(GoodsReceiptEntity.Constraints.AmountPrecision, GoodsReceiptEntity.Constraints.AmountScale);

        builder
            .Property(x => x.LineTotal)
            .IsRequired()
            .HasPrecision(GoodsReceiptEntity.Constraints.AmountPrecision, GoodsReceiptEntity.Constraints.AmountScale);

        builder
            .HasOne(x => x.GoodsReceipt)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.GoodsReceiptId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.StockItem)
            .WithMany()
            .HasForeignKey(x => x.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
