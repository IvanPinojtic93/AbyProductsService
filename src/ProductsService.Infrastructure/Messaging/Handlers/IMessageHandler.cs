namespace ProductsService.Infrastructure.Messaging.Handlers;

public interface IMessageHandler
{
    static abstract string RoutingKey { get; }
    Task HandleAsync(string body, CancellationToken cancellationToken);
}
