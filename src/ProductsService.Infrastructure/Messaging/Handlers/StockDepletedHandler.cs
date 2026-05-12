using Microsoft.Extensions.Logging;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Commands.MarkUnavailable;
using ProductsService.Domain.Events;
using System.Text.Json;

namespace ProductsService.Infrastructure.Messaging.Handlers;

public sealed class StockDepletedHandler(
    ICommandHandler<MarkUnavailableCommand, Result> commandHandler,
    ILogger<StockDepletedHandler> logger) : IMessageHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static string RoutingKey => "stock.depleted";

    public async Task HandleAsync(string body, CancellationToken cancellationToken)
    {
        StockDepletedEvent? evt;
        try { evt = JsonSerializer.Deserialize<StockDepletedEvent>(body, JsonOptions); }
        catch (JsonException ex) { logger.LogWarning(ex, "Could not deserialize stock.depleted event."); return; }
        if (evt is null) { logger.LogWarning("Could not deserialize stock.depleted event."); return; }
        await commandHandler.HandleAsync(new MarkUnavailableCommand(evt), cancellationToken);
    }
}
