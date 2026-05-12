using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Commands.UpdateProduct;

namespace ProductsService.API.Features.Products;

public record UpdateProductRequest(string? Name, string? Description, double? Price, Guid[]? TagIds, bool? IsAvailable);

public class UpdateProductEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:guid}", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        UpdateProductRequest req,
        ICommandHandler<UpdateProductCommand, Result<ProductDto>> handler)
    {
        var result = await handler.HandleAsync(
            new UpdateProductCommand(id, req.Name, req.Description, req.Price, req.TagIds, req.IsAvailable));

        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);

        return Results.Ok(result.Value);
    }
}
