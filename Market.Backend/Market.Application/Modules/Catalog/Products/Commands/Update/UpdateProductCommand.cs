namespace Market.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required ProductStationType Station { get; set; }
    public int CategoryId { get; set; }
    public required bool IsEnabled { get; set; }
}
