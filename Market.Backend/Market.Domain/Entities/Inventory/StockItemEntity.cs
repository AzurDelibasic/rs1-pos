using Market.Domain.Common;

namespace Market.Domain.Entities.Inventory;

public class StockItemEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public StockUnitType Unit { get; set; } = StockUnitType.Piece;

    public decimal Quantity { get; set; }

    public decimal MinQuantity { get; set; }

    public bool AllowNegative { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<RecipeItemEntity> RecipeItems { get; private set; } = new List<RecipeItemEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int QuantityPrecision = 18;
        public const int QuantityScale = 3;
        public const decimal QuantityMax = 1_000_000m;
    }
}
