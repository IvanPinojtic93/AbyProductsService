using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;
using ProductsService.Infrastructure.DomainEvents;

namespace ProductsService.Tests.Unit.Infrastructure;

public class TagCacheInvalidationHandlerTests
{
    private readonly ITagCacheService _cache;
    private readonly TagCacheInvalidationHandler _handler;

    public TagCacheInvalidationHandlerTests()
    {
        _cache = Substitute.For<ITagCacheService>();
        _handler = new TagCacheInvalidationHandler(_cache);
    }

    [Fact]
    public async Task HandleAsync_TagCreated_InvalidatesCache()
    {
        await _handler.HandleAsync(new TagCreatedEvent(Guid.NewGuid()));

        await _cache.Received(1).InvalidateTagsAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_TagUpdated_InvalidatesCache()
    {
        await _handler.HandleAsync(new TagUpdatedEvent(Guid.NewGuid()));

        await _cache.Received(1).InvalidateTagsAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_TagDeleted_InvalidatesCache()
    {
        await _handler.HandleAsync(new TagDeletedEvent(Guid.NewGuid()));

        await _cache.Received(1).InvalidateTagsAsync(Arg.Any<CancellationToken>());
    }
}
