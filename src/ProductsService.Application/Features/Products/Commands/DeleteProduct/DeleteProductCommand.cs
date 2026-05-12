using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;

namespace ProductsService.Application.Features.Products.Commands.DeleteProduct;

public record DeleteProductCommand(Guid Id);

public sealed class DeleteProductCommandHandler(IProductRepository repo, IDomainEventPublisher eventPublisher)
    : ICommandHandler<DeleteProductCommand, Result>
{
    public async Task<Result> HandleAsync(
        DeleteProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await repo.GetEntityByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return Result.Fail("Product not found.", 404);

        await repo.DeleteAsync(product, cancellationToken);
        await eventPublisher.PublishAsync(new ProductDeletedEvent(command.Id), cancellationToken);
        return Result.Ok();
    }
}
