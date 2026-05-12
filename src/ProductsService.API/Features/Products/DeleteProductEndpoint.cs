using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Commands.DeleteProduct;

namespace ProductsService.API.Features.Products;

public class DeleteProductEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:guid}", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<DeleteProductCommand, Result> handler)
    {
        var result = await handler.HandleAsync(new DeleteProductCommand(id));
        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);

        return Results.NoContent();
    }
}
