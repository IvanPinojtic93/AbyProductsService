using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;

namespace ProductsService.Infrastructure.DomainEvents;

public sealed class TagCacheInvalidationHandler(ITagCacheService cache)
    : IDomainEventHandler<TagCreatedEvent>,
      IDomainEventHandler<TagUpdatedEvent>,
      IDomainEventHandler<TagDeletedEvent>
{
    public Task HandleAsync(TagCreatedEvent domainEvent, CancellationToken cancellationToken = default)
        => cache.InvalidateTagsAsync(cancellationToken);

    public Task HandleAsync(TagUpdatedEvent domainEvent, CancellationToken cancellationToken = default)
        => cache.InvalidateTagsAsync(cancellationToken);

    public Task HandleAsync(TagDeletedEvent domainEvent, CancellationToken cancellationToken = default)
        => cache.InvalidateTagsAsync(cancellationToken);
}
