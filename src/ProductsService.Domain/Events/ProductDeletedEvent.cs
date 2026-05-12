namespace ProductsService.Domain.Events;

public record ProductDeletedEvent(Guid ProductId) : IDomainEvent;
