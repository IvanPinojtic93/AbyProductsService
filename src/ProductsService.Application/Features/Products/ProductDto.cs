namespace ProductsService.Application.Features.Products;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    double Price,
    string[] Tags,
    bool IsAvailable,
    Guid StockItemId);
