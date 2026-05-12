using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;

namespace ProductsService.Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(
    string? Search = null,
    string[]? Tags = null,
    string SortBy = "name",
    bool SortDesc = false,
    int Page = 1,
    int PageSize = 12
);

public record GetProductsResult(
    IEnumerable<ProductDto> Products,
    int Total
);

public sealed class GetProductsQueryHandler(IProductRepository repo)
    : IQueryHandler<GetProductsQuery, Result<GetProductsResult>>
{
    public async Task<Result<GetProductsResult>> HandleAsync(
        GetProductsQuery query, CancellationToken cancellationToken = default)
    {
        var (items, total) = await repo.GetPagedAsync(
            query.Search, query.Tags, query.SortBy, query.SortDesc,
            query.Page, query.PageSize, cancellationToken);

        return Result<GetProductsResult>.Ok(new GetProductsResult(items, total));
    }
}
