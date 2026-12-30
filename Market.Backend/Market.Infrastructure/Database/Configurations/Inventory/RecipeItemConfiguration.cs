using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory;

public class RecipeItemConfiguration : IEntityTypeConfiguration<RecipeItemEntity>
{
    public void Configure(EntityTypeBuilder<RecipeItemEntity> builder)
    {
        builder
            .ToTable("RecipeItems");

        builder
            .Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(StockItemEntity.Constraints.QuantityPrecision, StockItemEntity.Constraints.QuantityScale);

        builder
            .HasIndex(x => new { x.ProductId, x.StockItemId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.StockItem)
            .WithMany(x => x.RecipeItems)
            .HasForeignKey(x => x.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
