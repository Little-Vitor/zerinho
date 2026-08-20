using System.Text;
using System.Text.Json;
using AuthService.Application.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace AuthService.Infrastructure.Messaging;

public class RabbitMqEventPublisher : IIntegrationEventPublisher, IDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqEventPublisher(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;

        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password,
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(_options.ExchangeName, ExchangeType.Topic, durable: true);
    }

    public Task PublishPasswordResetRequestedAsync(PasswordResetRequestedEvent @event, CancellationToken ct = default)
    {
        Publish("auth.password-reset-requested", @event);
        return Task.CompletedTask;
    }

    public Task PublishUserRegisteredAsync(UserRegisteredEvent @event, CancellationToken ct = default)
    {
        Publish("auth.user-registered", @event);
        return Task.CompletedTask;
    }

    public Task PublishAdminApprovalRequestedAsync(AdminApprovalRequestedEvent @event, CancellationToken ct = default)
    {
        Publish("auth.admin-approval-requested", @event);
        return Task.CompletedTask;
    }

    private void Publish<T>(string routingKey, T payload)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";

        _channel.BasicPublish(_options.ExchangeName, routingKey, properties, body);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}
