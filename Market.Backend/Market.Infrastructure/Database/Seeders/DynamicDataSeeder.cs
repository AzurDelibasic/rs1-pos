using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Shifts;
using Market.Domain.Entities.Venue;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder koji se pokreće u runtime-u,
/// obično pri startu aplikacije (npr. u Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        // Šema baze se ne kreira ovdje: DatabaseInitializer prije seed-a pokreće migracije
        // (SQL Server) ili EnsureCreated (InMemory baza u testovima).

        await SeedProductCategoriesAsync(context);
        await SeedUsersAsync(context);
        await SeedProductsAsync(context);
        await SeedStockAsync(context);
        await SeedGoodsReceiptsAsync(context);
        await SeedExchangeRatesAsync(context);
        await SeedRegionsAsync(context);
        await SeedTablesAsync(context);
        await SeedCashRegistersAsync(context);
        await SeedShiftsAsync(context);
        await SeedCountriesAsync(context);
        await SeedAppSettingsAsync(context);
    }

    private static async Task SeedProductCategoriesAsync(DatabaseContext context)
    {
        if (await context.ProductCategories.AnyAsync())
            return;

        context.ProductCategories.AddRange(
            new ProductCategoryEntity { Name = "Kafe", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new ProductCategoryEntity { Name = "Topli napici", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new ProductCategoryEntity { Name = "Sokovi", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new ProductCategoryEntity { Name = "Pivo", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new ProductCategoryEntity { Name = "Hrana", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new ProductCategoryEntity { Name = "Kokteli", IsEnabled = false, CreatedAtUtc = DateTime.UtcNow });

        await context.SaveChangesAsync();
        Console.WriteLine("Dynamic seed: product categories added.");
    }

    /// <summary>
    /// Kreira demo korisnike ako ih još nema u bazi.
    /// Uloge i IsEnabled se postavljaju eksplicitno (baza nema default vrijednosti za njih).
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        const string password = "Test123!";

        context.Users.AddRange(
            CreateUser(hasher, "Admin", "RS1", "admin@rs1.ba", password, isAdmin: true),
            CreateUser(hasher, "Menadžer", "Jedan", "manager1@rs1.ba", password, isManager: true),
            CreateUser(hasher, "Menadžer", "Dva", "manager2@rs1.ba", password, isManager: true),
            CreateUser(hasher, "Konobar", "Jedan", "konobar1@rs1.ba", password, isEmployee: true),
            CreateUser(hasher, "Konobar", "Dva", "konobar2@rs1.ba", password, isEmployee: true),
            CreateUser(hasher, "Konobar", "Tri", "konobar3@rs1.ba", password, isEmployee: true),
            CreateUser(hasher, "Swagger", "Demo", "string", "string", isAdmin: true),
            CreateUser(hasher, "Test", "User", "test", "test123", isAdmin: true)
        );

        await context.SaveChangesAsync();
        Console.WriteLine("Dynamic seed: users added.");
    }

    private static MarketUserEntity CreateUser(
        PasswordHasher<MarketUserEntity> hasher,
        string firstname,
        string lastname,
        string email,
        string password,
        bool isAdmin = false,
        bool isManager = false,
        bool isEmployee = false)
    {
        return new MarketUserEntity
        {
            Firstname = firstname,
            Lastname = lastname,
            Email = email,
            PasswordHash = hasher.HashPassword(null!, password),
            IsAdmin = isAdmin,
            IsManager = isManager,
            IsEmployee = isEmployee,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private static async Task SeedProductsAsync(DatabaseContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var admin = await context.Users.FirstOrDefaultAsync(u => u.IsAdmin);
        var categories = await context.ProductCategories.ToDictionaryAsync(c => c.Name);

        if (admin is null || categories.Count == 0)
            return;

        var now = DateTime.UtcNow;
        var items = new (string Category, string Name, string Description, decimal Price, ProductStationType Station, bool IsEnabled)[]
        {
            ("Kafe", "Espresso", "Kratka kafa od 7 g kafe", 2.00m, ProductStationType.Bar, true),
            ("Kafe", "Produženi espresso", "Espresso sa više vode", 2.00m, ProductStationType.Bar, true),
            ("Kafe", "Makijato", "Espresso sa malo mlijeka i pjene", 2.20m, ProductStationType.Bar, true),
            ("Kafe", "Kapućino", "Espresso sa toplim mlijekom i pjenom", 2.50m, ProductStationType.Bar, true),
            ("Kafe", "Bosanska kafa", "Kuhana kafa u džezvi", 2.00m, ProductStationType.Bar, true),
            ("Kafe", "Ledena kafa", "Espresso, sladoled i šlag", 4.00m, ProductStationType.Bar, false),
            ("Topli napici", "Čaj", "Voćni ili biljni čaj", 2.00m, ProductStationType.Bar, true),
            ("Topli napici", "Topla čokolada", "Gusta topla čokolada", 3.00m, ProductStationType.Bar, true),
            ("Sokovi", "Coca-Cola 0,25", "Gazirani sok", 3.00m, ProductStationType.Bar, true),
            ("Sokovi", "Fanta 0,25", "Gazirani sok od narandže", 3.00m, ProductStationType.Bar, true),
            ("Sokovi", "Cedevita", "Instant napitak sa vitaminima", 2.50m, ProductStationType.Bar, true),
            ("Sokovi", "Cijeđena narandža", "Svježe cijeđeni sok od narandže", 4.00m, ProductStationType.Bar, true),
            ("Sokovi", "Kisela voda 0,25", "Mineralna voda", 2.50m, ProductStationType.Bar, true),
            ("Pivo", "Sarajevsko pivo 0,5", "Flaširano pivo", 3.50m, ProductStationType.Bar, true),
            ("Pivo", "Heineken 0,33", "Flaširano pivo", 4.00m, ProductStationType.Bar, true),
            ("Pivo", "Točeno pivo 0,3", "Točeno svijetlo pivo", 3.00m, ProductStationType.Bar, true),
            ("Hrana", "Ćevapi (10 kom)", "Ćevapi u somunu sa lukom", 10.00m, ProductStationType.Kitchen, true),
            ("Hrana", "Pljeskavica", "Pljeskavica u somunu", 9.00m, ProductStationType.Kitchen, true),
            ("Hrana", "Pomfrit", "Porcija pomfrita", 4.00m, ProductStationType.Kitchen, true),
            ("Hrana", "Miješana salata", "Sezonska salata", 5.00m, ProductStationType.Kitchen, true),
            ("Hrana", "Tost sendvič", "Šunka i sir", 5.00m, ProductStationType.Kitchen, true),
        };

        foreach (var item in items)
        {
            if (!categories.TryGetValue(item.Category, out var category))
                continue;

            var product = new ProductEntity
            {
                Name = item.Name,
                Description = item.Description,
                Station = item.Station,
                CategoryId = category.Id,
                IsEnabled = item.IsEnabled,
                CreatedAtUtc = now.AddDays(-60)
            };

            context.Products.Add(product);

            context.ProductPrices.Add(new ProductPriceEntity
            {
                Product = product,
                Price = item.Name == "Espresso" ? 1.80m : item.Price,
                ValidFromUtc = now.AddDays(-60),
                ChangedByUserId = admin.Id
            });

            if (item.Name == "Espresso")
            {
                context.ProductPrices.Add(new ProductPriceEntity
                {
                    Product = product,
                    Price = item.Price,
                    ValidFromUtc = now.AddDays(-20),
                    ChangedByUserId = admin.Id
                });
            }

            if (item.Name == "Kapućino")
            {
                context.ProductPrices.Add(new ProductPriceEntity
                {
                    Product = product,
                    Price = 2.80m,
                    ValidFromUtc = now.Date.AddDays(7),
                    ChangedByUserId = admin.Id
                });
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("Dynamic seed: products and prices added.");
    }

    private static async Task SeedStockAsync(DatabaseContext context)
    {
        if (await context.StockItems.AnyAsync())
            return;

        var products = await context.Products.ToDictionaryAsync(p => p.Name);

        if (products.Count == 0)
            return;

        var stockItems = new (string Name, StockUnitType Unit, decimal Quantity, decimal MinQuantity, bool AllowNegative)[]
        {
            ("Kafa u zrnu", StockUnitType.Kilogram, 5m, 1m, true),
            ("Mlijeko", StockUnitType.Liter, 20m, 5m, true),
            ("Čaj (kesica)", StockUnitType.Piece, 100m, 20m, false),
            ("Čokolada u prahu", StockUnitType.Kilogram, 2m, 0.5m, true),
            ("Coca-Cola 0,25", StockUnitType.Piece, 48m, 12m, false),
            ("Fanta 0,25", StockUnitType.Piece, 14m, 12m, false),
            ("Cedevita prah", StockUnitType.Kilogram, 2m, 0.5m, true),
            ("Narandže", StockUnitType.Kilogram, 10m, 3m, true),
            ("Kisela voda 0,25", StockUnitType.Piece, 48m, 12m, false),
            ("Sarajevsko pivo 0,5", StockUnitType.Piece, 40m, 12m, false),
            ("Heineken 0,33", StockUnitType.Piece, 24m, 12m, false),
            ("Točeno pivo", StockUnitType.Liter, 30m, 10m, true),
            ("Ćevapi", StockUnitType.Piece, 200m, 50m, false),
            ("Meso za pljeskavicu", StockUnitType.Kilogram, 5m, 1m, true),
            ("Somun", StockUnitType.Piece, 30m, 10m, false),
            ("Luk", StockUnitType.Kilogram, 3m, 1m, true),
            ("Krompir za pomfrit", StockUnitType.Kilogram, 15m, 5m, true),
            ("Povrće za salatu", StockUnitType.Kilogram, 5m, 2m, true),
            ("Tost hljeb", StockUnitType.Piece, 40m, 10m, false),
            ("Šunka", StockUnitType.Kilogram, 2m, 0.5m, true),
            ("Sir", StockUnitType.Kilogram, 0.4m, 0.5m, true),
        };

        var now = DateTime.UtcNow;
        var created = new Dictionary<string, StockItemEntity>();

        foreach (var item in stockItems)
        {
            var stockItem = new StockItemEntity
            {
                Name = item.Name,
                Unit = item.Unit,
                Quantity = item.Quantity,
                MinQuantity = item.MinQuantity,
                AllowNegative = item.AllowNegative,
                IsActive = true
            };

            context.StockItems.Add(stockItem);
            created[item.Name] = stockItem;

            context.StockMovements.Add(new StockMovementEntity
            {
                StockItem = stockItem,
                Type = StockMovementType.Initial,
                Quantity = item.Quantity,
                QuantityAfter = item.Quantity,
                OccurredAtUtc = now.AddDays(-30)
            });
        }

        var recipes = new (string Product, string StockItem, decimal Quantity)[]
        {
            ("Espresso", "Kafa u zrnu", 0.007m),
            ("Produženi espresso", "Kafa u zrnu", 0.007m),
            ("Makijato", "Kafa u zrnu", 0.007m),
            ("Makijato", "Mlijeko", 0.03m),
            ("Kapućino", "Kafa u zrnu", 0.007m),
            ("Kapućino", "Mlijeko", 0.12m),
            ("Bosanska kafa", "Kafa u zrnu", 0.01m),
            ("Čaj", "Čaj (kesica)", 1m),
            ("Topla čokolada", "Čokolada u prahu", 0.03m),
            ("Topla čokolada", "Mlijeko", 0.2m),
            ("Coca-Cola 0,25", "Coca-Cola 0,25", 1m),
            ("Fanta 0,25", "Fanta 0,25", 1m),
            ("Cedevita", "Cedevita prah", 0.02m),
            ("Cijeđena narandža", "Narandže", 0.4m),
            ("Kisela voda 0,25", "Kisela voda 0,25", 1m),
            ("Sarajevsko pivo 0,5", "Sarajevsko pivo 0,5", 1m),
            ("Heineken 0,33", "Heineken 0,33", 1m),
            ("Točeno pivo 0,3", "Točeno pivo", 0.3m),
            ("Ćevapi (10 kom)", "Ćevapi", 10m),
            ("Ćevapi (10 kom)", "Somun", 1m),
            ("Ćevapi (10 kom)", "Luk", 0.03m),
            ("Pljeskavica", "Meso za pljeskavicu", 0.2m),
            ("Pljeskavica", "Somun", 1m),
            ("Pljeskavica", "Luk", 0.03m),
            ("Pomfrit", "Krompir za pomfrit", 0.25m),
            ("Miješana salata", "Povrće za salatu", 0.25m),
            ("Tost sendvič", "Tost hljeb", 2m),
            ("Tost sendvič", "Šunka", 0.03m),
            ("Tost sendvič", "Sir", 0.03m),
        };

        foreach (var recipe in recipes)
        {
            if (!products.TryGetValue(recipe.Product, out var product) || !created.TryGetValue(recipe.StockItem, out var stockItem))
                continue;

            context.RecipeItems.Add(new RecipeItemEntity
            {
                ProductId = product.Id,
                StockItem = stockItem,
                Quantity = recipe.Quantity
            });
        }

        await context.SaveChangesAsync();
        Console.WriteLine("Dynamic seed: stock items and recipes added.");
    }

    private static async Task SeedGoodsReceiptsAsync(DatabaseContext context)
    {
        if (await context.GoodsReceipts.IgnoreQueryFilters().AnyAsync())
            return;

        var stockItems = await context.StockItems.ToDictionaryAsync(x => x.Name);

        if (stockItems.Count == 0)
            return;

        var adminId = await context.Users
            .Where(x => x.IsAdmin)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync();

        var today = DateTime.UtcNow.Date;

        var receipts = new (string Number, string Supplier, string? Document, int DaysAgo, bool Posted, (string StockItem, decimal Quantity, decimal UnitPrice)[] Items)[]
        {
            ($"P{today.AddDays(-6):yyyyMMdd}-001", "Coca-Cola HBC BiH", "FA-2026-1187", 6, true,
            [
                ("Coca-Cola 0,25", 24m, 1.10m),
                ("Kisela voda 0,25", 24m, 0.55m),
                ("Sarajevsko pivo 0,5", 20m, 1.45m)
            ]),
            ($"P{today.AddDays(-3):yyyyMMdd}-001", "Mljekara Livno", "OTP-55821", 3, true,
            [
                ("Mlijeko", 12m, 1.85m),
                ("Kafa u zrnu", 2m, 24.50m)
            ]),
            ($"P{today:yyyyMMdd}-001", "Mesnica Hodžić", "R-0941", 0, false,
            [
                ("Ćevapi", 100m, 0.35m),
                ("Meso za pljeskavicu", 3m, 14.00m),
                ("Somun", 30m, 0.60m)
            ])
        };

        foreach (var receipt in receipts)
        {
            var receivedAt = today.AddDays(-receipt.DaysAgo).AddHours(8);

            var entity = new GoodsReceiptEntity
            {
                Number = receipt.Number,
                SupplierName = receipt.Supplier,
                SupplierDocumentNumber = receipt.Document,
                ReceivedAtUtc = receivedAt,
                Status = receipt.Posted ? GoodsReceiptStatus.Posted : GoodsReceiptStatus.Draft,
                CreatedByUserId = adminId,
                PostedAtUtc = receipt.Posted ? receivedAt.AddMinutes(30) : null,
                PostedByUserId = receipt.Posted ? adminId : null
            };

            foreach (var line in receipt.Items)
            {
                if (!stockItems.TryGetValue(line.StockItem, out var stockItem))
                    continue;

                var lineTotal = Math.Round(line.Quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero);

                entity.Items.Add(new GoodsReceiptItemEntity
                {
                    StockItem = stockItem,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    LineTotal = lineTotal
                });

                entity.TotalAmount += lineTotal;

                if (!receipt.Posted)
                    continue;

                stockItem.Quantity += line.Quantity;

                context.StockMovements.Add(new StockMovementEntity
                {
                    StockItem = stockItem,
                    GoodsReceipt = entity,
                    Type = StockMovementType.Receipt,
                    Quantity = line.Quantity,
                    QuantityAfter = stockItem.Quantity,
                    UserId = adminId,
                    Note = receipt.Supplier,
                    OccurredAtUtc = receivedAt.AddMinutes(30)
                });
            }

            context.GoodsReceipts.Add(entity);
        }

        await context.SaveChangesAsync();
        Console.WriteLine("Dynamic seed: goods receipts added.");
    }

    /// <summary>
    /// Približni kursevi za USD, CHF, GBP i RSD na četiri datuma u 2026, da konverzija radi odmah nakon pokretanja.
    /// Valute i fiksni kurs EUR (1,95583) dolaze iz migracije (StaticDataSeeder).
    /// Nisu stvarni kursevi: u produkciji ih unosi administrator ili se preuzimaju preko ExchangeRates:Provider.
    /// </summary>
    private static async Task SeedExchangeRatesAsync(DatabaseContext context)
    {
        const string source = "Seed (približno)";

        if (await context.ExchangeRates.AnyAsync(r => r.Source == source))
            return;

        // KM za 1 jedinicu valute, redom za 01.01, 01.04, 01.07. i 01.10.2026.
        var approximateRates = new Dictionary<string, decimal[]>
        {
            ["USD"] = [1.6650m, 1.6800m, 1.6600m, 1.6750m],
            ["CHF"] = [2.0900m, 2.1000m, 2.0850m, 2.0950m],
            ["GBP"] = [2.2400m, 2.2550m, 2.2300m, 2.2450m],
            ["RSD"] = [0.016690m, 0.016685m, 0.016692m, 0.016688m]
        };

        DateTime[] validFromDates =
        [
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc)
        ];

        var codes = approximateRates.Keys.ToList();
        var currencyIdsByCode = await context.Currencies
            .Where(c => codes.Contains(c.Code))
            .ToDictionaryAsync(c => c.Code, c => c.Id);

        var rates = new List<ExchangeRateEntity>();
        foreach (var (code, values) in approximateRates)
        {
            if (!currencyIdsByCode.TryGetValue(code, out var currencyId))
                continue;

            for (var i = 0; i < validFromDates.Length; i++)
            {
                rates.Add(new ExchangeRateEntity
                {
                    CurrencyId = currencyId,
                    RateToBase = values[i],
                    ValidFromUtc = validFromDates[i],
                    Source = source,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        context.ExchangeRates.AddRange(rates);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {rates.Count} approximate exchange rates added.");
    }

    private static async Task SeedRegionsAsync(DatabaseContext context)
    {
        if (await context.Regions.AnyAsync())
            return;

        context.Regions.AddRange(
            new RegionEntity { Name = "Sala", SortOrder = 1, IsActive = true },
            new RegionEntity { Name = "Šank", SortOrder = 2, IsActive = true },
            new RegionEntity { Name = "Terasa", SortOrder = 3, IsActive = true },
            new RegionEntity { Name = "Bašta", SortOrder = 4, IsActive = false });

        await context.SaveChangesAsync();

        Console.WriteLine("Dynamic seed: regions added.");
    }

    private static async Task SeedTablesAsync(DatabaseContext context)
    {
        if (await context.Tables.AnyAsync())
            return;

        var regions = await context.Regions
            .Where(r => r.IsActive)
            .ToDictionaryAsync(r => r.Name);

        var tables = new List<TableEntity>();

        if (regions.TryGetValue("Sala", out var hall))
        {
            for (int i = 1; i <= 6; i++)
                tables.Add(new TableEntity { Label = $"S{i}", Seats = 4, RegionId = hall.Id, IsActive = true });
        }

        if (regions.TryGetValue("Šank", out var bar))
        {
            for (int i = 1; i <= 4; i++)
                tables.Add(new TableEntity { Label = $"Š{i}", Seats = 2, RegionId = bar.Id, IsActive = true });
        }

        if (regions.TryGetValue("Terasa", out var terrace))
        {
            for (int i = 1; i <= 4; i++)
                tables.Add(new TableEntity { Label = $"T{i}", Seats = 6, RegionId = terrace.Id, IsActive = true });
        }

        if (tables.Count == 0)
            return;

        context.Tables.AddRange(tables);
        await context.SaveChangesAsync();

        Console.WriteLine("Dynamic seed: tables added.");
    }

    private static async Task SeedCashRegistersAsync(DatabaseContext context)
    {
        if (await context.CashRegisters.AnyAsync())
            return;

        context.CashRegisters.AddRange(
            new CashRegisterEntity { Name = "Kasa 1 - Sala", IsActive = true },
            new CashRegisterEntity { Name = "Kasa 2 - Šank", IsActive = true },
            new CashRegisterEntity { Name = "Kasa 3 - Terasa", IsActive = false });

        await context.SaveChangesAsync();

        Console.WriteLine("Dynamic seed: cash registers added.");
    }

    private static async Task SeedShiftsAsync(DatabaseContext context)
    {
        if (await context.Shifts.AnyAsync())
            return;

        var employee = await context.Users.FirstOrDefaultAsync(u => u.IsEmployee);
        var cashRegister = await context.CashRegisters.FirstOrDefaultAsync(c => c.IsActive);

        if (employee is null || cashRegister is null)
            return;

        var today = DateTime.UtcNow.Date;

        context.Shifts.AddRange(
            new ShiftEntity
            {
                CashRegisterId = cashRegister.Id,
                UserId = employee.Id,
                OpenedAtUtc = today.AddDays(-2).AddHours(7),
                ClosedAtUtc = today.AddDays(-2).AddHours(15),
                OpeningCash = 150m,
                ExpectedCash = 150m,
                CountedCash = 145m,
                Difference = -5m,
                Status = ShiftStatusType.Closed
            },
            new ShiftEntity
            {
                CashRegisterId = cashRegister.Id,
                UserId = employee.Id,
                OpenedAtUtc = today.AddDays(-1).AddHours(7),
                ClosedAtUtc = today.AddDays(-1).AddHours(15),
                OpeningCash = 200m,
                ExpectedCash = 200m,
                CountedCash = 200m,
                Difference = 0m,
                Status = ShiftStatusType.Closed
            });

        await context.SaveChangesAsync();

        Console.WriteLine("Dynamic seed: shifts added.");
    }

    private static async Task SeedCountriesAsync(DatabaseContext context)
    {
        if (await context.Countries.AnyAsync())
            return;

        context.Countries.AddRange(
            new CountryEntity { Name = "Bosna i Hercegovina", Code = "BA", VatRate = 17m },
            new CountryEntity { Name = "Hrvatska", Code = "HR", VatRate = 25m },
            new CountryEntity { Name = "Srbija", Code = "RS", VatRate = 20m },
            new CountryEntity { Name = "Crna Gora", Code = "ME", VatRate = 21m });

        await context.SaveChangesAsync();

        Console.WriteLine("Dynamic seed: countries added.");
    }

    private static async Task SeedAppSettingsAsync(DatabaseContext context)
    {
        if (await context.AppSettings.AnyAsync())
            return;

        var country = await context.Countries.FirstOrDefaultAsync(c => c.Code == "BA");
        var currency = await context.Currencies.FirstOrDefaultAsync(c => c.IsBase);

        if (country is null || currency is null)
            return;

        context.AppSettings.Add(new AppSettingsEntity
        {
            BusinessName = "Kafić RS1",
            Address = "Maršala Tita 1, Sarajevo",
            TaxNumber = "4200000000000",
            CountryId = country.Id,
            DefaultCurrencyId = currency.Id,
            RoundingMode = RoundingModeType.NearestFiveCents,
            ReservationHoldMinutes = 15
        });

        await context.SaveChangesAsync();

        Console.WriteLine("Dynamic seed: app settings added.");
    }
}