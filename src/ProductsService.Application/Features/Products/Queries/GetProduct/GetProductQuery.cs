using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;

namespace ProductsService.Application.Features.Products.Queries.GetProduct;

public record GetProductQuery(Guid Id);

public sealed class GetProductQueryHandler(IProductRepository repo)
    : IQueryHandler<GetProductQuery, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> HandleAsync(
        GetProductQuery query, CancellationToken cancellationToken = default)
    {
        var product = await repo.GetByIdAsync(query.Id, cancellationToken);
        if (product is null)
            return Result<ProductDto>.Fail("Product not found.", 404);

        return Result<ProductDto>.Ok(product);
    }
}
