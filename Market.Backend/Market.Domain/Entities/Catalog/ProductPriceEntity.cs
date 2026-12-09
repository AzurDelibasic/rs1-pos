using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Catalog;

public class ProductPriceEntity : BaseEntity
{
    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public decimal Price { get; set; }

    public DateTime ValidFromUtc { get; set; }

    public int ChangedByUserId { get; set; }

    public MarketUserEntity? ChangedByUser { get; set; }

    public static class Constraints
    {
        public const int PricePrecision = 18;
        public const int PriceScale = 2;
        public const decimal PriceMax = 1_000_000m;
    }
}
