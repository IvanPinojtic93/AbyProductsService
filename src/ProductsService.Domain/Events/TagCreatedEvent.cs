namespace ProductsService.Domain.Events;

public record TagCreatedEvent(Guid TagId) : IDomainEvent;
