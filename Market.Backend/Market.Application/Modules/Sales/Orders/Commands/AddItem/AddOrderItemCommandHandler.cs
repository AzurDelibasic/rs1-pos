using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Shifts;

namespace Market.Application.Modules.Sales.Orders.Commands.AddItem;

public sealed class AddOrderItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<AddOrderItemCommand, int>
{
    public async Task<int> Handle(AddOrderItemCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var table = await ctx.Tables
            .FirstOrDefaultAsync(x => x.Id == request.TableId, ct);

        if (table is null)
            throw new MarketNotFoundException($"Sto (ID={request.TableId}) nije pronađen.");

        if (!table.IsActive)
            throw new MarketBusinessRuleException("order.table.inactive", $"Sto {table.Label} nije aktivan.");

        var product = await ctx.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == request.ProductId, ct);

        if (product is null)
            throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

        if (!product.IsEnabled || product.Category is null || !product.Category.IsEnabled)
            throw new MarketBusinessRuleException("order.product.inactive", $"Artikal {product.Name} nije aktivan.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var price = await ctx.ProductPrices
            .Where(x => x.ProductId == product.Id && x.ValidFromUtc <= now)
            .OrderByDescending(x => x.ValidFromUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => (decimal?)x.Price)
            .FirstOrDefaultAsync(ct);

        if (price is null)
            throw new MarketBusinessRuleException("order.product.noPrice", $"Artikal {product.Name} nema cijenu.");

        var vatRate = await ctx.AppSettings
            .OrderBy(x => x.Id)
            .Select(x => (decimal?)x.Country!.VatRate)
            .FirstOrDefaultAsync(ct);

        if (vatRate is null)
            throw new MarketBusinessRuleException("order.settings.missing", "Postavke aplikacije nisu podešene (država i PDV).");

        var order = await ctx.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.TableId == table.Id && x.Status == OrderStatusType.Open, ct);

        if (order is null)
        {
            var shift = await ctx.Shifts
                .FirstOrDefaultAsync(x => x.UserId == userId && x.Status == ShiftStatusType.Open, ct);

            if (shift is null)
                throw new MarketBusinessRuleException("order.open.noShift",
                    "Narudžbu može otvoriti samo konobar sa otvorenom smjenom.");

            var dayStart = now.Date;
            var ordersToday = await ctx.Orders
                .IgnoreQueryFilters()
                .CountAsync(x => x.OpenedAtUtc >= dayStart, ct);

            order = new OrderEntity
            {
                TableId = table.Id,
                ShiftId = shift.Id,
                WaiterUserId = userId,
                OpenedAtUtc = now,
                Status = OrderStatusType.Open,
                ReferenceNumber = $"R{now:yyyyMMdd}-{ordersToday + 1:D3}"
            };

            ctx.Orders.Add(order);
        }
        else
        {
            OrderAccess.EnsureCanWorkOn(order, currentUser);
        }

        var existing = order.Items
            .FirstOrDefault(x => !x.IsDeleted && x.ProductId == product.Id && x.Status == OrderItemStatusType.New);

        if (existing is not null)
        {
            existing.Quantity += request.Quantity;
            existing.Total = existing.Quantity * existing.UnitPrice;
        }
        else
        {
            order.Items.Add(new OrderItemEntity
            {
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = price.Value,
                VatRate = vatRate.Value,
                Total = request.Quantity * price.Value,
                Status = OrderItemStatusType.New
            });
        }

        OrderAccess.RecalculateTotal(order);

        await ctx.SaveChangesAsync(ct);

        return order.Id;
    }
}
