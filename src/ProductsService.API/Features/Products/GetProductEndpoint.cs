using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Queries.GetProduct;

namespace ProductsService.API.Features.Products;

public class GetProductEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:guid}", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        IQueryHandler<GetProductQuery, Result<ProductDto>> handler)
    {
        var result = await handler.HandleAsync(new GetProductQuery(id));
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);

        return Results.Ok(result.Value);
    }
}
