using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Inventory;

public class RecipeItemEntity : BaseEntity
{
    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public int StockItemId { get; set; }

    public StockItemEntity? StockItem { get; set; }

    public decimal Quantity { get; set; }

    public static class Constraints
    {
        public const decimal QuantityMin = 0.001m;
        public const decimal QuantityMax = 1000m;
    }
}
