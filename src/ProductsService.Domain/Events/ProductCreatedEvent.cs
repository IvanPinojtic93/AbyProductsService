namespace ProductsService.Domain.Events;

public record ProductCreatedEvent(Guid ProductId) : IDomainEvent;
