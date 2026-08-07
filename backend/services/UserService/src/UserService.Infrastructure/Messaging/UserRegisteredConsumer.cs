using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using UserService.Application.Commands;

namespace UserService.Infrastructure.Messaging;

public record UserRegisteredEventPayload(Guid UserId, string Email, string Name);

public class UserRegisteredConsumer : BackgroundService
{
    private readonly RabbitMqOptions _options;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<UserRegisteredConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    private const string RoutingKey = "auth.user-registered";

    public UserRegisteredConsumer(
        IOptions<RabbitMqOptions> options,
        IServiceScopeFactory scopeFactory,
        ILogger<UserRegisteredConsumer> logger)
    {
        _options = options.Value;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(15),
        TimeSpan.FromSeconds(30),
    ];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ConnectWithRetryAsync(stoppingToken);

        if (_channel is null)
        {
            return;
        }

        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (_, eventArgs) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                var payload = JsonSerializer.Deserialize<UserRegisteredEventPayload>(json);

                if (payload is not null)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(
                        new CreateProfileFromEventCommand(payload.UserId, payload.Email, payload.Name),
                        stoppingToken);
                }

                _channel.BasicAck(eventArgs.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar evento auth.user-registered");
                _channel.BasicNack(eventArgs.DeliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(_options.QueueName, autoAck: false, consumer);
    }

    private async Task ConnectWithRetryAsync(CancellationToken stoppingToken)
    {
        var attempt = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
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
                _channel.QueueDeclare(_options.QueueName, durable: true, exclusive: false, autoDelete: false);
                _channel.QueueBind(_options.QueueName, _options.ExchangeName, RoutingKey);

                _connection.ConnectionShutdown += OnConnectionShutdown;

                if (attempt > 0)
                {
                    _logger.LogInformation("Conexão com o RabbitMQ estabelecida após {Attempts} tentativa(s).", attempt + 1);
                }

                return;
            }
            catch (Exception ex)
            {
                var delay = RetryDelays[Math.Min(attempt, RetryDelays.Length - 1)];
                _logger.LogWarning(
                    ex,
                    "Falha ao conectar ao RabbitMQ (tentativa {Attempt}). Nova tentativa em {Delay}s.",
                    attempt + 1,
                    delay.TotalSeconds);

                attempt++;

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }
    }

    private void OnConnectionShutdown(object? sender, ShutdownEventArgs e)
    {
        _logger.LogWarning("Conexão com o RabbitMQ foi encerrada: {Reason}", e.ReplyText);
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
