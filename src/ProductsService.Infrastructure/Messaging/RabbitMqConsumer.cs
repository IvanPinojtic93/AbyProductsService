using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductsService.Infrastructure.Messaging.Handlers;
using ProductsService.Infrastructure.Settings;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace ProductsService.Infrastructure.Messaging;

public sealed class RabbitMqConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<RabbitMqSettings> opts,
    ILogger<RabbitMqConsumer> logger) : BackgroundService
{
    private const string QueueName = "products-service";
    private const string ExchangeName = "webshop.events";

    private readonly RabbitMqSettings _settings = opts.Value;
    private IConnection? _connection;
    private IModel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ConnectWithRetryAsync(stoppingToken);

        var consumer = new EventingBasicConsumer(_channel!);
        consumer.Received += (_, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            var routingKey = ea.RoutingKey;
            var tag = ea.DeliveryTag;

            Task.Run(async () =>
            {
                try
                {
                    await DispatchAsync(routingKey, body, stoppingToken);
                    _channel!.BasicAck(tag, multiple: false);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to process message with routing key {RoutingKey}.", routingKey);
                    _channel!.BasicNack(tag, multiple: false, requeue: false);
                }
            }, stoppingToken);
        };

        _channel!.BasicConsume(queue: QueueName, autoAck: false, consumer: consumer);
        logger.LogInformation("Products worker is listening for stock events.");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task DispatchAsync(string routingKey, string body, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetKeyedService(typeof(IMessageHandler), routingKey) as IMessageHandler;

        if (handler is not null)
            await handler.HandleAsync(body, cancellationToken);
        else
            logger.LogWarning("Unhandled routing key: {RoutingKey}", routingKey);
    }

    private async Task ConnectWithRetryAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password
        };

        var attempt = 0;
        while (!cancellationToken.IsCancellationRequested)
        {
            attempt++;
            try
            {
                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();
                _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
                _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
                _channel.QueueBind(QueueName, ExchangeName, "stock.depleted");
                _channel.QueueBind(QueueName, ExchangeName, "stock.replenished");
                _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);
                logger.LogInformation("Products worker connected to RabbitMQ.");
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "RabbitMQ not ready (attempt {Attempt}). Retrying in 5s...", attempt);
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
