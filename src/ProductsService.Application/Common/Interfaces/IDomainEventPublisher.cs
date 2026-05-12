using ProductsService.Domain.Events;

namespace ProductsService.Application.Common.Interfaces;

public interface IDomainEventPublisher
{
    Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent;
}
