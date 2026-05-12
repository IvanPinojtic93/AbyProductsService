using ProductsService.Domain.Events;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;

namespace ProductsService.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand(Guid Id, string? Name, string? Description, double? Price, Guid[]? TagIds, bool? IsAvailable);

public sealed class UpdateProductCommandHandler(IProductRepository repo, IDomainEventPublisher eventPublisher)
    : ICommandHandler<UpdateProductCommand, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> HandleAsync(
        UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await repo.GetEntityByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return Result<ProductDto>.Fail("Product not found.", 404);

        if (command.Name is not null) product.Name = command.Name;
        if (command.Description is not null) product.Description = command.Description;
        if (command.Price is not null) product.Price = command.Price.Value;
        if (command.IsAvailable is not null) product.IsAvailable = command.IsAvailable.Value;

        var dto = await repo.UpdateAsync(product, command.TagIds, cancellationToken);
        await eventPublisher.PublishAsync(new ProductUpdatedEvent(product.Id), cancellationToken);
        return Result<ProductDto>.Ok(dto);
    }
}
