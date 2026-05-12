using ProductsService.Domain.Entities;

namespace ProductsService.Infrastructure.Persistence;

public static class ProductQueryExtensions
{
    public static IQueryable<Product> ApplySearch(this IQueryable<Product> query, string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return query;
        var lower = search.ToLower();
        return query.Where(p => p.Name.ToLower().Contains(lower));
    }

    public static IQueryable<Product> ApplyTagFilter(this IQueryable<Product> query, string[]? tags)
    {
        if (tags is not { Length: > 0 }) return query;
        return query.Where(p => p.Tags.Any(t => tags.Contains(t.Name)));
    }

    public static IQueryable<Product> ApplySort(this IQueryable<Product> query, string sortBy, bool sortDesc)
        => (sortBy, sortDesc) switch
        {
            ("price", true) => query.OrderByDescending(p => p.Price),
            ("price", false) => query.OrderBy(p => p.Price),
            ("name", true) => query.OrderByDescending(p => p.Name),
            _ => query.OrderBy(p => p.Name),
        };
}
