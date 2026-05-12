using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Queries.GetTags;

namespace ProductsService.API.Features.Tags;

public class GetTagsEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/tags", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetTagsQuery, Result<string[]>> handler)
    {
        var result = await handler.HandleAsync(new GetTagsQuery());
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        return Results.Ok(result.Value!);
    }
}
