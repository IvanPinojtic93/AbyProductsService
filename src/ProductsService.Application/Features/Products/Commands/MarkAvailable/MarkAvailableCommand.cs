using Microsoft.Extensions.Logging;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;

namespace ProductsService.Application.Features.Products.Commands.MarkAvailable;

public record MarkAvailableCommand(StockReplenishedEvent Event);

public sealed class MarkAvailableCommandHandler(
    IProductRepository repo,
    ILogger<MarkAvailableCommandHandler> logger)
    : ICommandHandler<MarkAvailableCommand, Result>
{
    public async Task<Result> HandleAsync(
        MarkAvailableCommand command, CancellationToken cancellationToken = default)
    {
        var evt = command.Event;
        var product = await repo.GetEntityByStockItemIdAsync(evt.StockItemId, cancellationToken);

        if (product is null)
        {
            logger.LogWarning("Product with StockItemId {StockItemId} not found; skipping.", evt.StockItemId);
            return Result.Fail("Product not found.", 404);
        }

        product.IsAvailable = true;
        await repo.UpdateAsync(product, null, cancellationToken);

        logger.LogInformation(
            "Product {ProductId} marked as available (stock replenished).", product.Id);

        return Result.Ok();
    }
}
