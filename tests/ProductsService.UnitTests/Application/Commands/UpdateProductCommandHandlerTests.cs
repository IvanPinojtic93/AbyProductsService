using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Commands.UpdateProduct;
using ProductsService.Domain.Entities;

namespace ProductsService.Tests.Unit.Application.Commands;

public class UpdateProductCommandHandlerTests
{
    private readonly IProductRepository _repo;
    private readonly UpdateProductCommandHandler _handler;

    public UpdateProductCommandHandlerTests()
    {
        _repo = Substitute.For<IProductRepository>();
        var eventPublisher = Substitute.For<IDomainEventPublisher>();
        _handler = new UpdateProductCommandHandler(_repo, eventPublisher);
    }

    private static Product MakeProduct(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Name = "Widget",
        Description = "Old description",
        Price = 9.99,
        IsAvailable = true,
        StockItemId = Guid.NewGuid()
    };

    private static ProductDto DtoFromProduct(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, [], p.IsAvailable, p.StockItemId);

    [Fact]
    public async Task HandleAsync_ProductExists_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        var product = MakeProduct(id);
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        _repo.UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>())
            .Returns(info => DtoFromProduct(info.Arg<Product>()));
        var command = new UpdateProductCommand(id, "New Name", null, null, null, null);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ProductExists_ReturnsUpdatedProduct()
    {
        var id = Guid.NewGuid();
        var product = MakeProduct(id);
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        _repo.UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>())
            .Returns(info => DtoFromProduct(info.Arg<Product>()));
        var command = new UpdateProductCommand(id, "New Name", null, null, null, null);

        var result = await _handler.HandleAsync(command);

        result.Value!.Name.Should().Be("New Name");
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new UpdateProductCommand(id, "Name", null, null, null, null);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_DoesNotCallUpdate()
    {
        var id = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);
        var command = new UpdateProductCommand(id, "Name", null, null, null, null);

        await _handler.HandleAsync(command);

        await _repo.DidNotReceive().UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NullFields_DoNotOverwriteExistingValues()
    {
        var id = Guid.NewGuid();
        var product = MakeProduct(id);
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        _repo.UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>())
            .Returns(info => DtoFromProduct(info.Arg<Product>()));
        var command = new UpdateProductCommand(id, null, null, null, null, null);

        var result = await _handler.HandleAsync(command);

        result.Value!.Name.Should().Be("Widget");
        result.Value.Description.Should().Be("Old description");
        result.Value.Price.Should().Be(9.99);
        result.Value.IsAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_AllFieldsProvided_UpdatesAllFields()
    {
        var id = Guid.NewGuid();
        var tagId = Guid.NewGuid();
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeProduct(id));
        _repo.UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>())
            .Returns(info => DtoFromProduct(info.Arg<Product>()));
        var command = new UpdateProductCommand(id, "Gadget", "New desc", 49.99, [tagId], false);

        var result = await _handler.HandleAsync(command);

        result.Value!.Name.Should().Be("Gadget");
        result.Value.Description.Should().Be("New desc");
        result.Value.Price.Should().Be(49.99);
        result.Value.IsAvailable.Should().BeFalse();
        await _repo.Received(1).UpdateAsync(
            Arg.Any<Product>(),
            Arg.Is<Guid[]?>(ids => ids != null && ids.Contains(tagId)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ProductExists_CallsUpdateOnRepository()
    {
        var id = Guid.NewGuid();
        var product = MakeProduct(id);
        _repo.GetEntityByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        _repo.UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>())
            .Returns(info => DtoFromProduct(info.Arg<Product>()));
        var command = new UpdateProductCommand(id, "New Name", null, null, null, null);

        await _handler.HandleAsync(command);

        await _repo.Received(1).UpdateAsync(product, Arg.Any<Guid[]?>(), Arg.Any<CancellationToken>());
    }
}
