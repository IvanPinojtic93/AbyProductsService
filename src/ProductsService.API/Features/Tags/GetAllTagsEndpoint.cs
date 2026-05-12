using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Tags.Queries.GetAllTags;
using ProductsService.Domain.Entities;

namespace ProductsService.API.Features.Tags;

public class GetAllTagsEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/tags/all", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetAllTagsQuery, Result<IEnumerable<Tag>>> handler)
    {
        var result = await handler.HandleAsync(new GetAllTagsQuery());
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        return Results.Ok(result.Value!);
    }
}
