using System.Text;
using System.Text.Json;
using FlexConMan.Shared.Contracts.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FlexConMan.Shared.Infrastructure.Messaging;

public class RabbitMqMessageBus : IMessageBus, IDisposable
{
    private readonly RabbitMqSettings _settings;
    private readonly ILogger<RabbitMqMessageBus> _logger;
    private IConnection? _connection;
    private IModel? _channel;
    private readonly object _lock = new();

    public RabbitMqMessageBus(
        IOptions<RabbitMqSettings> settings,
        ILogger<RabbitMqMessageBus> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    private void EnsureConnection()
    {
        if (_connection is { IsOpen: true } && _channel is { IsOpen: true })
            return;

        lock (_lock)
        {
            if (_connection is { IsOpen: true } && _channel is { IsOpen: true })
                return;

            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.Username,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _logger.LogInformation("Connected to RabbitMQ at {Host}:{Port}",
                _settings.Host, _settings.Port);
        }
    }

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
        where T : IntegrationEvent
    {
        EnsureConnection();

        var exchangeName = typeof(T).Name;
        _channel!.ExchangeDeclare(exchangeName, ExchangeType.Fanout, durable: true);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.MessageId = message.EventId.ToString();
        properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

        _channel.BasicPublish(
            exchange: exchangeName,
            routingKey: string.Empty,
            basicProperties: properties,
            body: body);

        _logger.LogDebug("Published {EventType} with ID {EventId}",
            exchangeName, message.EventId);

        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default)
        where T : IntegrationEvent
    {
        EnsureConnection();

        var exchangeName = typeof(T).Name;
        var queueName = $"{exchangeName}.{Environment.MachineName}";

        _channel!.ExchangeDeclare(exchangeName, ExchangeType.Fanout, durable: true);
        _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(queueName, exchangeName, string.Empty);

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var message = JsonSerializer.Deserialize<T>(json);

                if (message != null)
                {
                    await handler(message);
                    _channel.BasicAck(ea.DeliveryTag, false);

                    _logger.LogDebug("Processed {EventType} with ID {EventId}",
                        exchangeName, message.EventId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing {EventType}", exchangeName);
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(queueName, autoAck: false, consumer);

        _logger.LogInformation("Subscribed to {EventType} on queue {QueueName}",
            exchangeName, queueName);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}
