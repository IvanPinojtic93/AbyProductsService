using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Products.Queries.GetTags;
using ProductsService.Domain.Entities;

namespace ProductsService.Tests.Unit.Application.Queries;

public class CachedGetTagsQueryHandlerTests
{
    private readonly ITagCacheService _cache;
    private readonly ITagRepository _tagRepo;
    private readonly CachedGetTagsQueryHandler _handler;

    public CachedGetTagsQueryHandlerTests()
    {
        _cache = Substitute.For<ITagCacheService>();
        _tagRepo = Substitute.For<ITagRepository>();
        _handler = new CachedGetTagsQueryHandler(_tagRepo, _cache);
    }

    private static Tag MakeTag(string name) => new() { Id = Guid.NewGuid(), Name = name };

    [Fact]
    public async Task HandleAsync_CacheHit_ReturnsTagNamesFromMap()
    {
        var map = new Dictionary<Guid, string>
        {
            [Guid.NewGuid()] = "electronics",
            [Guid.NewGuid()] = "clothing",
        };
        _cache.GetTagMapAsync(Arg.Any<CancellationToken>()).Returns(map);

        var result = await _handler.HandleAsync(new GetTagsQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo("electronics", "clothing");
    }

    [Fact]
    public async Task HandleAsync_CacheHit_ReturnsSortedNames()
    {
        // Cache always stores pre-sorted data; handler returns it as-is.
        var map = new Dictionary<Guid, string>
        {
            [Guid.NewGuid()] = "apple",
            [Guid.NewGuid()] = "mango",
            [Guid.NewGuid()] = "zebra",
        };
        _cache.GetTagMapAsync(Arg.Any<CancellationToken>()).Returns(map);

        var result = await _handler.HandleAsync(new GetTagsQuery());

        result.Value.Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task HandleAsync_CacheHit_DoesNotCallRepository()
    {
        _cache.GetTagMapAsync(Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, string> { [Guid.NewGuid()] = "electronics" });

        await _handler.HandleAsync(new GetTagsQuery());

        await _tagRepo.DidNotReceive().GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_CacheMiss_CallsRepositoryAndStoresMap()
    {
        _cache.GetTagMapAsync(Arg.Any<CancellationToken>()).Returns((Dictionary<Guid, string>?)null);
        _tagRepo.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns([MakeTag("electronics"), MakeTag("sale")]);

        var result = await _handler.HandleAsync(new GetTagsQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo("electronics", "sale");
        await _cache.Received(1).SetTagMapAsync(
            Arg.Is<Dictionary<Guid, string>>(m => m.Values.Contains("electronics") && m.Values.Contains("sale")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_CacheMiss_ReturnsSortedNames()
    {
        _cache.GetTagMapAsync(Arg.Any<CancellationToken>()).Returns((Dictionary<Guid, string>?)null);
        _tagRepo.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns([MakeTag("zebra"), MakeTag("apple"), MakeTag("mango")]);

        var result = await _handler.HandleAsync(new GetTagsQuery());

        result.Value.Should().BeInAscendingOrder();
    }
}
