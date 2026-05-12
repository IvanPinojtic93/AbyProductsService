using Microsoft.Extensions.DependencyInjection;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;

namespace ProductsService.Infrastructure.DomainEvents;

public sealed class ProductDomainEventPublisher(IServiceProvider serviceProvider) : IDomainEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent
    {
        var handlers = serviceProvider.GetServices<IDomainEventHandler<TEvent>>();
        foreach (var handler in handlers)
            await handler.HandleAsync(domainEvent, cancellationToken);
    }
}
