using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Tags.Commands.UpdateTag;
using ProductsService.Domain.Entities;

namespace ProductsService.API.Features.Tags;

public record UpdateTagRequest(string Name);

public class UpdateTagEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/tags/{id:guid}", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        UpdateTagRequest req,
        ICommandHandler<UpdateTagCommand, Result<Tag>> handler)
    {
        var result = await handler.HandleAsync(new UpdateTagCommand(id, req.Name));
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        return Results.Ok(result.Value!);
    }
}
