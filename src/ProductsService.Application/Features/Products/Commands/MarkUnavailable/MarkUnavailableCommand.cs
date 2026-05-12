using Microsoft.Extensions.Logging;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;

namespace ProductsService.Application.Features.Products.Commands.MarkUnavailable;

public record MarkUnavailableCommand(StockDepletedEvent Event);

public sealed class MarkUnavailableCommandHandler(
    IProductRepository repo,
    ILogger<MarkUnavailableCommandHandler> logger)
    : ICommandHandler<MarkUnavailableCommand, Result>
{
    public async Task<Result> HandleAsync(
        MarkUnavailableCommand command, CancellationToken cancellationToken = default)
    {
        var evt = command.Event;
        var product = await repo.GetEntityByStockItemIdAsync(evt.StockItemId, cancellationToken);

        if (product is null)
        {
            logger.LogWarning("Product with StockItemId {StockItemId} not found; skipping.", evt.StockItemId);
            return Result.Fail("Product not found.", 404);
        }

        product.IsAvailable = false;
        await repo.UpdateAsync(product, null, cancellationToken);

        logger.LogInformation(
            "Product {ProductId} marked as unavailable (stock depleted).", product.Id);

        return Result.Ok();
    }
}
