namespace ProductsService.Domain.Events;

public record TagUpdatedEvent(Guid TagId) : IDomainEvent;
