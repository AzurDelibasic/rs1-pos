using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItemEntity>
{
    public void Configure(EntityTypeBuilder<StockItemEntity> builder)
    {
        builder
            .ToTable("StockItems");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(StockItemEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.Unit)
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
            .Property(x => x.AllowNegative)
            .IsRequired();

        builder
            .Property(x => x.IsActive)
            .IsRequired();

        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
