using Microsoft.AspNetCore.Mvc;
using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Queries.GetProducts;

namespace ProductsService.API.Features.Products;

public class GetProductsEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetProductsQuery, Result<GetProductsResult>> handler,
        [FromQuery] string? search = null,
        [FromQuery] string[]? tags = null,
        [FromQuery] string sortBy = "name",
        [FromQuery] bool sortDesc = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var query = new GetProductsQuery(search, tags, sortBy, sortDesc, page, pageSize);
        var result = await handler.HandleAsync(query);
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        var v = result.Value!;
        return Results.Ok(new
        {
            products = v.Products,
            total = v.Total,
            page,
            pageSize,
        });
    }
}
