using Microsoft.Extensions.Logging;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Commands.MarkAvailable;
using ProductsService.Domain.Events;
using ProductsService.Infrastructure.Messaging.Handlers;
using System.Text.Json;

namespace ProductsService.Tests.Unit.Infrastructure.Messaging.Handlers;

public class StockReplenishedHandlerTests
{
    private readonly ICommandHandler<MarkAvailableCommand, Result> _commandHandler;
    private readonly StockReplenishedHandler _handler;

    public StockReplenishedHandlerTests()
    {
        _commandHandler = Substitute.For<ICommandHandler<MarkAvailableCommand, Result>>();
        var logger = Substitute.For<ILogger<StockReplenishedHandler>>();
        _handler = new StockReplenishedHandler(_commandHandler, logger);
    }

    [Fact]
    public void RoutingKey_HasExpectedValue()
    {
        StockReplenishedHandler.RoutingKey.Should().Be("stock.replenished");
    }

    [Fact]
    public async Task HandleAsync_ValidBody_CallsCommandHandler()
    {
        var body = JsonSerializer.Serialize(new StockReplenishedEvent(Guid.NewGuid()));

        await _handler.HandleAsync(body, CancellationToken.None);

        await _commandHandler.Received(1)
            .HandleAsync(Arg.Any<MarkAvailableCommand>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidBody_DoesNotCallCommandHandler()
    {
        await _handler.HandleAsync("not-json", CancellationToken.None);

        await _commandHandler.DidNotReceive()
            .HandleAsync(Arg.Any<MarkAvailableCommand>(), Arg.Any<CancellationToken>());
    }
}
