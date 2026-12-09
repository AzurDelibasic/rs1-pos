namespace Market.Application.Modules.Catalog.Products.Queries.Prices;

public sealed class ListProductPricesQuery : BasePagedQuery<ListProductPricesQueryDto>
{
    [JsonIgnore]
    public int ProductId { get; set; }
}
