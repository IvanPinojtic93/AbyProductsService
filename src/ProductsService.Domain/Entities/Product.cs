using System.Text.Json.Serialization;

namespace ProductsService.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Price { get; set; }
    public bool IsAvailable { get; set; }
    public Guid StockItemId { get; set; }

    [JsonIgnore]
    public ICollection<Tag> Tags { get; set; } = [];
}
