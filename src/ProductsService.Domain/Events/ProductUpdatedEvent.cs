namespace ProductsService.Domain.Events;

public record ProductUpdatedEvent(Guid ProductId) : IDomainEvent;
