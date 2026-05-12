using Microsoft.Extensions.Logging;
using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products.Commands.MarkUnavailable;
using ProductsService.Domain.Events;
using ProductsService.Infrastructure.Messaging.Handlers;
using System.Text.Json;

namespace ProductsService.Tests.Unit.Infrastructure.Messaging.Handlers;

public class StockDepletedHandlerTests
{
    private readonly ICommandHandler<MarkUnavailableCommand, Result> _commandHandler;
    private readonly StockDepletedHandler _handler;

    public StockDepletedHandlerTests()
    {
        _commandHandler = Substitute.For<ICommandHandler<MarkUnavailableCommand, Result>>();
        var logger = Substitute.For<ILogger<StockDepletedHandler>>();
        _handler = new StockDepletedHandler(_commandHandler, logger);
    }

    [Fact]
    public void RoutingKey_HasExpectedValue()
    {
        StockDepletedHandler.RoutingKey.Should().Be("stock.depleted");
    }

    [Fact]
    public async Task HandleAsync_ValidBody_CallsCommandHandler()
    {
        var body = JsonSerializer.Serialize(new StockDepletedEvent(Guid.NewGuid()));

        await _handler.HandleAsync(body, CancellationToken.None);

        await _commandHandler.Received(1)
            .HandleAsync(Arg.Any<MarkUnavailableCommand>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidBody_DoesNotCallCommandHandler()
    {
        await _handler.HandleAsync("not-json", CancellationToken.None);

        await _commandHandler.DidNotReceive()
            .HandleAsync(Arg.Any<MarkUnavailableCommand>(), Arg.Any<CancellationToken>());
    }
}
