using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Tags.Commands.CreateTag;
using ProductsService.Domain.Entities;

namespace ProductsService.API.Features.Tags;

public record CreateTagRequest(string Name);

public class CreateTagEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/tags", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        CreateTagRequest req,
        ICommandHandler<CreateTagCommand, Result<Tag>> handler)
    {
        var result = await handler.HandleAsync(new CreateTagCommand(req.Name));
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);
        return Results.Created($"/tags/{result.Value!.Id}", result.Value);
    }
}
