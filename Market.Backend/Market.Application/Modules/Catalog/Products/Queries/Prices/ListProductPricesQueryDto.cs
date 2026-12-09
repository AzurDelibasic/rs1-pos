namespace Market.Application.Modules.Catalog.Products.Queries.Prices;

public sealed class ListProductPricesQueryDto
{
    public required int Id { get; init; }
    public required decimal Price { get; init; }
    public required DateTime ValidFromUtc { get; init; }
    public required string ChangedByUserFullName { get; init; }
    public required bool IsCurrent { get; init; }
    public required bool IsScheduled { get; init; }
}
