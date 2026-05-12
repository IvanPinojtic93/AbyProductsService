using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products.Commands.DeleteProduct;
using ProductsService.Domain.Entities;

namespace ProductsService.Tests.Unit.Application.Commands;

public class DeleteProductCommandHandlerTests
{
    private readonly IProductRepository _repo;
    private readonly DeleteProductCommandHandler _handler;

    public DeleteProductCommandHandlerTests()
    {
        _repo = Substitute.For<IProductRepository>();
        var eventPublisher = Substitute.For<IDomainEventPublisher>();
        _handler = new DeleteProductCommandHandler(_repo, eventPublisher);
    }

    private static Product MakeProduct(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Name = "Widget",
        Price = 9.99,
        IsAvailable = true
    };

    [Fact]
    public async Task HandleAsync_ProductExists_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeProduct(id));
        var command = new DeleteProductCommand(id);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ProductExists_CallsDeleteOnRepository()
    {
        var id = Guid.NewGuid();
        var product = MakeProduct(id);
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        var command = new DeleteProductCommand(id);

        await _handler.HandleAsync(command);

        await _repo.Received(1).DeleteAsync(product, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new DeleteProductCommand(id);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ReturnsExpectedError()
    {
        var id = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new DeleteProductCommand(id);

        var result = await _handler.HandleAsync(command);

        result.Error.Should().Be("Product not found.");
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_DoesNotCallDelete()
    {
        var id = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new DeleteProductCommand(id);

        await _handler.HandleAsync(command);

        await _repo.DidNotReceive().DeleteAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }
}
