namespace Market.Infrastructure.Database.Configurations.Catelog;

public class ProductPriceConfiguration : IEntityTypeConfiguration<ProductPriceEntity>
{
    public void Configure(EntityTypeBuilder<ProductPriceEntity> builder)
    {
        builder
            .ToTable("ProductPrices");

        builder
            .Property(x => x.Price)
            .IsRequired()
            .HasPrecision(ProductPriceEntity.Constraints.PricePrecision, ProductPriceEntity.Constraints.PriceScale);

        builder
            .Property(x => x.ValidFromUtc)
            .IsRequired();

        builder
            .HasIndex(x => new { x.ProductId, x.ValidFromUtc });

        builder
            .HasOne(x => x.Product)
            .WithMany(x => x.Prices)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.ChangedByUser)
            .WithMany()
            .HasForeignKey(x => x.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
