using ProductsService.API.Extensions;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Commands.CreateProduct;

namespace ProductsService.API.Features.Products;

public record CreateProductRequest(string Name, string? Description, double Price, Guid[]? TagIds, bool IsAvailable);

public class CreateProductEndpoint : IEndpoint
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/", HandleAsync).RequireAuthorization("Admin");
    }

    private static async Task<IResult> HandleAsync(
        CreateProductRequest req,
        ICommandHandler<CreateProductCommand, Result<ProductDto>> handler)
    {
        var result = await handler.HandleAsync(
            new CreateProductCommand(req.Name, req.Description, req.Price, req.TagIds, req.IsAvailable));

        if (!result.IsSuccess)
            return Results.Problem(result.Error, statusCode: result.StatusCode);

        return Results.Created($"/{result.Value!.Id}", result.Value);
    }
}
