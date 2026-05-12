using ProductsService.Application.Features.Products;
using ProductsService.Domain.Entities;

namespace ProductsService.Application.Common.Interfaces;

public interface IProductRepository
{
    Task<(IEnumerable<ProductDto> Items, int Total)> GetPagedAsync(
        string? search, string[]? tags, string sortBy, bool sortDesc, int page, int pageSize,
        CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Product?> GetEntityByIdAsync(Guid id, CancellationToken ct = default);
    Task<Product?> GetEntityByStockItemIdAsync(Guid stockItemId, CancellationToken ct = default);
    Task<ProductDto> CreateAsync(Product product, Guid[] tagIds, CancellationToken ct = default);
    Task<ProductDto> UpdateAsync(Product product, Guid[]? tagIds, CancellationToken ct = default);
    Task DeleteAsync(Product product, CancellationToken ct = default);
}
