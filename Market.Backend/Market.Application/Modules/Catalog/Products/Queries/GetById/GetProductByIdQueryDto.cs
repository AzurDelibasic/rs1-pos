namespace Market.Application.Modules.Catalog.Products.Queries.GetById;

public class GetProductByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; set; }
    public required decimal? CurrentPrice { get; set; }
    public required ProductStationType Station { get; set; }
    public required string CategoryName { get; set; } //<-- treba poboljsati
    public required int CategoryId { get; set; } //<-- treba poboljsati
    public required bool IsEnabled { get; init; }

    /// <summary>Relative image URL (e.g. <c>/uploads/products/{guid}.webp</c>) or null.</summary>
    public required string? ImageUrl { get; init; }
}
