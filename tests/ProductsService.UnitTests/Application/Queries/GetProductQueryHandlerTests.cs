using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Queries.GetProduct;

namespace ProductsService.Tests.Unit.Application.Queries;

public class GetProductQueryHandlerTests
{
    private readonly IProductRepository _repo;
    private readonly GetProductQueryHandler _handler;

    public GetProductQueryHandlerTests()
    {
        _repo = Substitute.For<IProductRepository>();
        _handler = new GetProductQueryHandler(_repo);
    }

    private static ProductDto MakeDto(Guid? id = null) =>
        new(id ?? Guid.NewGuid(), "Widget", "A widget", 9.99, ["tag1"], true, Guid.NewGuid());

    [Fact]
    public async Task HandleAsync_ProductExists_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeDto(id));
        var query = new GetProductQuery(id);

        var result = await _handler.HandleAsync(query);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ProductExists_ReturnsMappedProduct()
    {
        var id = Guid.NewGuid();
        var dto = MakeDto(id);
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(dto);
        var query = new GetProductQuery(id);

        var result = await _handler.HandleAsync(query);

        result.Value!.Id.Should().Be(id);
        result.Value.Name.Should().Be("Widget");
        result.Value.Price.Should().Be(9.99);
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((ProductDto?)null);
        var query = new GetProductQuery(id);

        var result = await _handler.HandleAsync(query);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ReturnsExpectedError()
    {
        var id = Guid.NewGuid();
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((ProductDto?)null);
        var query = new GetProductQuery(id);

        var result = await _handler.HandleAsync(query);

        result.Error.Should().Be("Product not found.");
    }

    [Fact]
    public async Task HandleAsync_QueriesRepositoryById()
    {
        var id = Guid.NewGuid();
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeDto(id));
        var query = new GetProductQuery(id);

        await _handler.HandleAsync(query);

        await _repo.Received(1).GetByIdAsync(id, Arg.Any<CancellationToken>());
    }
}
