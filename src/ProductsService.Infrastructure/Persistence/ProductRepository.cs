using Microsoft.EntityFrameworkCore;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;
using ProductsService.Domain.Entities;

namespace ProductsService.Infrastructure.Persistence;

public sealed class ProductRepository(ProductsDbContext context, ITagCacheService tagCache) : IProductRepository
{
    // ── Helpers ─────────────────────────────────────────────────────────────

    private async Task<Dictionary<Guid, string>> ResolveTagMapAsync(CancellationToken ct)
    {
        var cached = await tagCache.GetTagMapAsync(ct);
        if (cached is not null) return cached;

        var map = await context.Tags
            .ToDictionaryAsync(t => t.Id, t => t.Name, ct);

        await tagCache.SetTagMapAsync(map, ct);
        return map;
    }

    private static ProductDto ToDto(Product product, Dictionary<Guid, string> tagMap)
        => new(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            [.. product.Tags.Select(t => tagMap.GetValueOrDefault(t.Id, t.Name)).OrderBy(n => n)],
            product.IsAvailable,
            product.StockItemId);

    // ── Read ─────────────────────────────────────────────────────────────────

    public async Task<(IEnumerable<ProductDto> Items, int Total)> GetPagedAsync(
        string? search, string[]? tags, string sortBy, bool sortDesc, int page, int pageSize,
        CancellationToken ct = default)
    {
        var query = context.Products
            .Include(p => p.Tags)
            .ApplySearch(search)
            .ApplyTagFilter(tags);

        var total = await query.CountAsync(ct);

        var items = await query
            .ApplySort(sortBy, sortDesc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var tagMap = await ResolveTagMapAsync(ct);
        return (items.Select(p => ToDto(p, tagMap)), total);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await context.Products
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null) return null;

        var tagMap = await ResolveTagMapAsync(ct);
        return ToDto(product, tagMap);
    }

    public async Task<Product?> GetEntityByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Products
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Product?> GetEntityByStockItemIdAsync(Guid stockItemId, CancellationToken ct = default)
        => await context.Products
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.StockItemId == stockItemId, ct);

    // ── Write ─────────────────────────────────────────────────────────────────

    private async Task AttachTagsAsync(Product product, Guid[] tagIds, CancellationToken ct)
    {
        product.Tags.Clear();
        if (tagIds.Length == 0) return;

        var tags = await context.Tags
            .Where(t => tagIds.Contains(t.Id))
            .ToListAsync(ct);

        foreach (var tag in tags)
            product.Tags.Add(tag);
    }

    public async Task<ProductDto> CreateAsync(Product product, Guid[] tagIds, CancellationToken ct = default)
    {
        await AttachTagsAsync(product, tagIds, ct);
        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        var tagMap = await ResolveTagMapAsync(ct);
        return ToDto(product, tagMap);
    }

    public async Task<ProductDto> UpdateAsync(Product product, Guid[]? tagIds, CancellationToken ct = default)
    {
        if (tagIds is not null)
            await AttachTagsAsync(product, tagIds, ct);

        context.Products.Update(product);
        await context.SaveChangesAsync(ct);

        var tagMap = await ResolveTagMapAsync(ct);
        return ToDto(product, tagMap);
    }

    public async Task DeleteAsync(Product product, CancellationToken ct = default)
    {
        context.Products.Remove(product);
        await context.SaveChangesAsync(ct);
    }
}

