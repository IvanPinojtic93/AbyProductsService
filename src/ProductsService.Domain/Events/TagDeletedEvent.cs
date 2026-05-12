namespace ProductsService.Domain.Events;

public record TagDeletedEvent(Guid TagId) : IDomainEvent;
