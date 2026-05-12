namespace ProductsService.Domain.Events;

public record StockDepletedEvent(Guid StockItemId);
