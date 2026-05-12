using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Tags.Commands.DeleteTag;

namespace ProductsService.API.Features.Tags;

public class DeleteTagEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/tags/{id:guid}", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<DeleteTagCommand, Result> handler)
    {
        var result = await handler.HandleAsync(new DeleteTagCommand(id));
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        return Results.NoContent();
    }
}
