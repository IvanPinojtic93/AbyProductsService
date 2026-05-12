using Microsoft.Extensions.Logging;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Commands.MarkAvailable;
using ProductsService.Domain.Events;
using System.Text.Json;

namespace ProductsService.Infrastructure.Messaging.Handlers;

public sealed class StockReplenishedHandler(
    ICommandHandler<MarkAvailableCommand, Result> commandHandler,
    ILogger<StockReplenishedHandler> logger) : IMessageHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static string RoutingKey => "stock.replenished";

    public async Task HandleAsync(string body, CancellationToken cancellationToken)
    {
        StockReplenishedEvent? evt;
        try { evt = JsonSerializer.Deserialize<StockReplenishedEvent>(body, JsonOptions); }
        catch (JsonException ex) { logger.LogWarning(ex, "Could not deserialize stock.replenished event."); return; }
        if (evt is null) { logger.LogWarning("Could not deserialize stock.replenished event."); return; }
        await commandHandler.HandleAsync(new MarkAvailableCommand(evt), cancellationToken);
    }
}
