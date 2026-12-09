namespace Market.Application.Modules.Catalog.Products.Commands.Prices.Change;

public sealed class ChangeProductPriceCommand : IRequest<int>
{
    [JsonIgnore]
    public int ProductId { get; set; }

    public required decimal Price { get; set; }

    public DateTime? ValidFromUtc { get; set; }
}
