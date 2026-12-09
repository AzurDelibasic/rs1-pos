namespace Market.Application.Modules.Catalog.Products.Commands.Prices.Delete;

public sealed class DeleteProductPriceCommand : IRequest<Unit>
{
    public required int ProductId { get; set; }

    public required int PriceId { get; set; }
}
