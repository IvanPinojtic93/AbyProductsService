using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Commands.CreateProduct;
using ProductsService.Domain.Entities;

namespace ProductsService.Tests.Unit.Application.Commands;

public class CreateProductCommandHandlerTests
{
    private const string DefaultName = "Widget";
    private const string DefaultDescription = "A great widget";

    private readonly IProductRepository _repo;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _repo = Substitute.For<IProductRepository>();
        var eventPublisher = Substitute.For<IDomainEventPublisher>();
        _handler = new CreateProductCommandHandler(_repo, eventPublisher);
    }

    private static ProductDto MakeDto(string name = DefaultName) => new(
        Guid.NewGuid(), name, DefaultDescription, 9.99, ["tag1"], true, Guid.NewGuid());

    [Fact]
    public async Task HandleAsync_ValidCommand_ReturnsSuccess()
    {
        _repo.CreateAsync(Arg.Any<Product>(), Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand(DefaultName, DefaultDescription, 9.99, [], true);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_ReturnsCreatedProduct()
    {
        _repo.CreateAsync(Arg.Any<Product>(), Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand(DefaultName, DefaultDescription, 9.99, [], true);

        var result = await _handler.HandleAsync(command);

        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be(DefaultName);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_CallsRepositoryCreate()
    {
        _repo.CreateAsync(Arg.Any<Product>(), Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand(DefaultName, DefaultDescription, 9.99, null, true);

        await _handler.HandleAsync(command);

        await _repo.Received(1).CreateAsync(Arg.Any<Product>(), Arg.Any<Guid[]>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NullTagIds_CallsCreateWithEmptyArray()
    {
        _repo.CreateAsync(Arg.Any<Product>(), Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand(DefaultName, null, 9.99, null, true);

        await _handler.HandleAsync(command);

        await _repo.Received(1).CreateAsync(
            Arg.Any<Product>(),
            Arg.Is<Guid[]>(ids => ids.Length == 0),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NullDescription_UsesEmptyString()
    {
        Product? created = null;
        _repo.CreateAsync(
                Arg.Do<Product>(p => created = p),
                Arg.Any<Guid[]>(),
                Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand(DefaultName, null, 9.99, null, true);

        await _handler.HandleAsync(command);

        created!.Description.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_SetsProductFieldsCorrectly()
    {
        Product? created = null;
        var tagIds = new[] { Guid.NewGuid(), Guid.NewGuid() };
        _repo.CreateAsync(
                Arg.Do<Product>(p => created = p),
                Arg.Any<Guid[]>(),
                Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand("Gadget", "Nice gadget", 49.99, tagIds, false);

        await _handler.HandleAsync(command);

        created!.Name.Should().Be("Gadget");
        created.Description.Should().Be("Nice gadget");
        created.Price.Should().Be(49.99);
        created.IsAvailable.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_WithTagIds_PassesTagIdsToRepository()
    {
        var tagId1 = Guid.NewGuid();
        var tagId2 = Guid.NewGuid();
        _repo.CreateAsync(Arg.Any<Product>(), Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(MakeDto());
        var command = new CreateProductCommand(DefaultName, null, 9.99, [tagId1, tagId2], true);

        await _handler.HandleAsync(command);

        await _repo.Received(1).CreateAsync(
            Arg.Any<Product>(),
            Arg.Is<Guid[]>(ids => ids.Contains(tagId1) && ids.Contains(tagId2)),
            Arg.Any<CancellationToken>());
    }
}
