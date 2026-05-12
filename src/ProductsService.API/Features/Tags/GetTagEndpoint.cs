using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Tags.Queries.GetTag;
using ProductsService.Domain.Entities;

namespace ProductsService.API.Features.Tags;

public class GetTagEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/tags/{id:guid}", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        IQueryHandler<GetTagQuery, Result<Tag>> handler)
    {
        var result = await handler.HandleAsync(new GetTagQuery(id));
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        return Results.Ok(result.Value!);
    }
}
