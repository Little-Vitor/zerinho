using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Infrastructure.Email;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationService.Infrastructure.Messaging;

public record ParticipantInvitedPayload(Guid TripId, string TripName, string Email, string InvitationToken);

public class ParticipantInvitedConsumer : BackgroundService
{
    private const string RoutingKey = "trip.participant-invited";

    private readonly RabbitMqOptions _options;
    private readonly SmtpOptions _smtpOptions;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<ParticipantInvitedConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(15),
        TimeSpan.FromSeconds(30),
    ];

    public ParticipantInvitedConsumer(
        IOptions<RabbitMqOptions> options,
        IOptions<SmtpOptions> smtpOptions,
        IEmailSender emailSender,
        ILogger<ParticipantInvitedConsumer> logger)
    {
        _options = options.Value;
        _smtpOptions = smtpOptions.Value;
        _emailSender = emailSender;
        _logger = logger;
    }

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
                var payload = JsonSerializer.Deserialize<ParticipantInvitedPayload>(json);

                if (payload is not null)
                {
                    var link = $"{_smtpOptions.FrontendBaseUrl}/invitations/accept?token={payload.InvitationToken}";
                    var html = $"""
                        <p>Você foi convidado para participar da viagem "{payload.TripName}" no Zerinho.</p>
                        <p><a href="{link}">Clique aqui para aceitar o convite</a></p>
                        <p>Se ainda não tiver uma conta, você poderá criá-la a partir desse mesmo link.</p>
                        """;

                    await _emailSender.SendAsync(payload.Email, $"Convite para a viagem {payload.TripName} - Zerinho", html, stoppingToken);
                }

                _channel.BasicAck(eventArgs.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar evento trip.participant-invited");
                _channel.BasicNack(eventArgs.DeliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(_options.ParticipantInvitedQueueName, autoAck: false, consumer);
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
                _channel.QueueDeclare(_options.ParticipantInvitedQueueName, durable: true, exclusive: false, autoDelete: false);
                _channel.QueueBind(_options.ParticipantInvitedQueueName, _options.ExchangeName, RoutingKey);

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

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
