using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<ProductPriceEntity> ProductPrices { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<RegionEntity> Regions { get; }
    DbSet<TableEntity> Tables { get; }

    DbSet<CashRegisterEntity> CashRegisters { get; }
    DbSet<ShiftEntity> Shifts { get; }

    DbSet<CountryEntity> Countries { get; }
    DbSet<AppSettingsEntity> AppSettings { get; }

    DbSet<OrderEntity> Orders { get; }
    DbSet<OrderItemEntity> OrderItems { get; }
    DbSet<PaymentEntity> Payments { get; }
    DbSet<RefundEntity> Refunds { get; }
    DbSet<RefundItemEntity> RefundItems { get; }

    DbSet<StockItemEntity> StockItems { get; }
    DbSet<RecipeItemEntity> RecipeItems { get; }
    DbSet<StockMovementEntity> StockMovements { get; }

    DbSet<GoodsReceiptEntity> GoodsReceipts { get; }

    DbSet<GoodsReceiptItemEntity> GoodsReceiptItems { get; }

    DbSet<NotificationEntity> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
