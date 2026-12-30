using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory;

public class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceiptEntity>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptEntity> builder)
    {
        builder
            .ToTable("GoodsReceipts");

        builder
            .Property(x => x.Number)
            .IsRequired()
            .HasMaxLength(GoodsReceiptEntity.Constraints.NumberMaxLength);

        builder
            .HasIndex(x => x.Number)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .Property(x => x.SupplierName)
            .IsRequired()
            .HasMaxLength(GoodsReceiptEntity.Constraints.SupplierNameMaxLength);

        builder
            .Property(x => x.SupplierDocumentNumber)
            .HasMaxLength(GoodsReceiptEntity.Constraints.SupplierDocumentNumberMaxLength);

        builder
            .Property(x => x.Note)
            .HasMaxLength(GoodsReceiptEntity.Constraints.NoteMaxLength);

        builder
            .Property(x => x.ReceivedAtUtc)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.TotalAmount)
            .IsRequired()
            .HasPrecision(GoodsReceiptEntity.Constraints.AmountPrecision, GoodsReceiptEntity.Constraints.AmountScale);

        builder
            .HasIndex(x => new { x.Status, x.ReceivedAtUtc });

        builder
            .HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.PostedByUser)
            .WithMany()
            .HasForeignKey(x => x.PostedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
