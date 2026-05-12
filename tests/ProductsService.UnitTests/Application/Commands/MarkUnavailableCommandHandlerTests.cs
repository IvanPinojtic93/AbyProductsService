using Microsoft.Extensions.Logging;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products.Commands.MarkUnavailable;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;

namespace ProductsService.Tests.Unit.Application.Commands;

public class MarkUnavailableCommandHandlerTests
{
    private readonly IProductRepository _repo;
    private readonly MarkUnavailableCommandHandler _handler;

    public MarkUnavailableCommandHandlerTests()
    {
        _repo = Substitute.For<IProductRepository>();
        var logger = Substitute.For<ILogger<MarkUnavailableCommandHandler>>();
        _handler = new MarkUnavailableCommandHandler(_repo, logger);
    }

    private static Product MakeProduct(Guid? stockItemId = null) => new()
    {
        Id = Guid.NewGuid(),
        Name = "Widget",
        Price = 9.99,
        IsAvailable = true,
        StockItemId = stockItemId ?? Guid.NewGuid()
    };

    [Fact]
    public async Task HandleAsync_ProductExists_ReturnsSuccess()
    {
        var stockItemId = Guid.NewGuid();
        _repo.GetEntityByStockItemIdAsync(stockItemId, Arg.Any<CancellationToken>()).Returns(MakeProduct(stockItemId));
        var command = new MarkUnavailableCommand(new StockDepletedEvent(stockItemId));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ProductExists_SetsIsAvailableToFalse()
    {
        var stockItemId = Guid.NewGuid();
        var product = MakeProduct(stockItemId);
        _repo.GetEntityByStockItemIdAsync(stockItemId, Arg.Any<CancellationToken>()).Returns(product);
        var command = new MarkUnavailableCommand(new StockDepletedEvent(stockItemId));

        await _handler.HandleAsync(command);

        product.IsAvailable.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_ProductExists_CallsUpdateOnRepository()
    {
        var stockItemId = Guid.NewGuid();
        var product = MakeProduct(stockItemId);
        _repo.GetEntityByStockItemIdAsync(stockItemId, Arg.Any<CancellationToken>()).Returns(product);
        var command = new MarkUnavailableCommand(new StockDepletedEvent(stockItemId));

        await _handler.HandleAsync(command);

        await _repo.Received(1).UpdateAsync(product, Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_Returns404()
    {
        var stockItemId = Guid.NewGuid();
        _repo.GetEntityByStockItemIdAsync(stockItemId, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new MarkUnavailableCommand(new StockDepletedEvent(stockItemId));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_DoesNotCallUpdate()
    {
        var stockItemId = Guid.NewGuid();
        _repo.GetEntityByStockItemIdAsync(stockItemId, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new MarkUnavailableCommand(new StockDepletedEvent(stockItemId));

        await _handler.HandleAsync(command);

        await _repo.DidNotReceive().UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>());
    }
}
