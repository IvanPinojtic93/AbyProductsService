using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Queries.GetProducts;

namespace ProductsService.Tests.Unit.Application.Queries;

public class GetProductsQueryHandlerTests
{
    private readonly IProductRepository _repo;
    private readonly GetProductsQueryHandler _handler;

    public GetProductsQueryHandlerTests()
    {
        _repo = Substitute.For<IProductRepository>();
        _handler = new GetProductsQueryHandler(_repo);
    }

    private static ProductDto MakeDto(string name = "Widget") =>
        new(Guid.NewGuid(), name, "Desc", 9.99, [], true, Guid.NewGuid());

    private static (IEnumerable<ProductDto> Items, int Total) PagedResult(
        IEnumerable<ProductDto> items, int total = 0)
        => (items, total == 0 ? items.Count() : total);

    [Fact]
    public async Task HandleAsync_ProductsExist_ReturnsSuccess()
    {
        var products = new[] { MakeDto(), MakeDto("Gadget") };
        _repo.GetPagedAsync(
                Arg.Any<string?>(), Arg.Any<string[]?>(), Arg.Any<string>(), Arg.Any<bool>(),
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult(products, 2));

        var result = await _handler.HandleAsync(new GetProductsQuery());

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ProductsExist_ReturnsAllProducts()
    {
        var products = new[] { MakeDto("A"), MakeDto("B"), MakeDto("C") };
        _repo.GetPagedAsync(
                Arg.Any<string?>(), Arg.Any<string[]?>(), Arg.Any<string>(), Arg.Any<bool>(),
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult(products, 3));

        var result = await _handler.HandleAsync(new GetProductsQuery());

        result.Value!.Products.Should().HaveCount(3);
    }

    [Fact]
    public async Task HandleAsync_NoProducts_ReturnsEmptyCollection()
    {
        _repo.GetPagedAsync(
                Arg.Any<string?>(), Arg.Any<string[]?>(), Arg.Any<string>(), Arg.Any<bool>(),
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult([], 0));

        var result = await _handler.HandleAsync(new GetProductsQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value!.Products.Should().BeEmpty();
        result.Value.Total.Should().Be(0);
    }

    [Fact]
    public async Task HandleAsync_PassesQueryParamsToRepository()
    {
        _repo.GetPagedAsync(
                Arg.Any<string?>(), Arg.Any<string[]?>(), Arg.Any<string>(), Arg.Any<bool>(),
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult([]));
        var query = new GetProductsQuery("widget", ["tag1"], "price", true, 2, 6);

        await _handler.HandleAsync(query);

        await _repo.Received(1).GetPagedAsync(
            "widget", Arg.Is<string[]?>(t => t != null && t.Contains("tag1")),
            "price", true, 2, 6, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ReturnsTotalFromRepository()
    {
        _repo.GetPagedAsync(
                Arg.Any<string?>(), Arg.Any<string[]?>(), Arg.Any<string>(), Arg.Any<bool>(),
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult([MakeDto()], 42));

        var result = await _handler.HandleAsync(new GetProductsQuery());

        result.Value!.Total.Should().Be(42);
    }

    [Fact]
    public async Task HandleAsync_DefaultQuery_UsesDefaultParameters()
    {
        _repo.GetPagedAsync(
                Arg.Any<string?>(), Arg.Any<string[]?>(), Arg.Any<string>(), Arg.Any<bool>(),
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult([]));

        await _handler.HandleAsync(new GetProductsQuery());

        await _repo.Received(1).GetPagedAsync(
            null, null, "name", false, 1, 12, Arg.Any<CancellationToken>());
    }
}
