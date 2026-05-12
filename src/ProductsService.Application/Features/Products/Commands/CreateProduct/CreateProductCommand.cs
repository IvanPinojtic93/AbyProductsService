using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;

namespace ProductsService.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, string? Description, double Price, Guid[]? TagIds, bool IsAvailable);

public sealed class CreateProductCommandHandler(IProductRepository repo, IDomainEventPublisher eventPublisher)
    : ICommandHandler<CreateProductCommand, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> HandleAsync(
        CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Description = command.Description ?? string.Empty,
            Price = command.Price,
            IsAvailable = command.IsAvailable
        };

        var dto = await repo.CreateAsync(product, command.TagIds ?? [], cancellationToken);
        await eventPublisher.PublishAsync(new ProductCreatedEvent(product.Id), cancellationToken);
        return Result<ProductDto>.Ok(dto);
    }
}
