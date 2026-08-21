using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Infrastructure.Email;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationService.Infrastructure.Messaging;

public record AdminApprovalRequestedPayload(Guid UserId, string Name, string Email, string PlainToken);

public class AdminApprovalRequestedConsumer : BackgroundService
{
    private const string RoutingKey = "auth.admin-approval-requested";

    private readonly RabbitMqOptions _options;
    private readonly SmtpOptions _smtpOptions;
    private readonly AdminNotificationOptions _adminNotificationOptions;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<AdminApprovalRequestedConsumer> _logger;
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

    public AdminApprovalRequestedConsumer(
        IOptions<RabbitMqOptions> options,
        IOptions<SmtpOptions> smtpOptions,
        IOptions<AdminNotificationOptions> adminNotificationOptions,
        IEmailSender emailSender,
        ILogger<AdminApprovalRequestedConsumer> logger)
    {
        _options = options.Value;
        _smtpOptions = smtpOptions.Value;
        _adminNotificationOptions = adminNotificationOptions.Value;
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
                var payload = JsonSerializer.Deserialize<AdminApprovalRequestedPayload>(json);

                if (payload is not null && !string.IsNullOrWhiteSpace(_adminNotificationOptions.Email))
                {
                    var name = WebUtility.HtmlEncode(payload.Name);
                    var email = WebUtility.HtmlEncode(payload.Email);
                    var link = $"{_smtpOptions.FrontendBaseUrl}/api/auth/approve?token={Uri.EscapeDataString(payload.PlainToken)}";
                    var html = $"""
                        <p>Novo cadastro aguardando liberação no Zerinho.</p>
                        <p><strong>Nome:</strong> {name}</p>
                        <p><strong>E-mail:</strong> {email}</p>
                        <p><a href="{link}">Clique aqui para liberar o cadastro</a></p>
                        """;

                    await _emailSender.SendAsync(
                        _adminNotificationOptions.Email,
                        "Novo cadastro aguardando liberação — Zerinho",
                        html,
                        stoppingToken);
                }

                _channel.BasicAck(eventArgs.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar evento auth.admin-approval-requested");
                _channel.BasicNack(eventArgs.DeliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(_options.AdminApprovalRequestedQueueName, autoAck: false, consumer);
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
                _channel.QueueDeclare(_options.AdminApprovalRequestedQueueName, durable: true, exclusive: false, autoDelete: false);
                _channel.QueueBind(_options.AdminApprovalRequestedQueueName, _options.ExchangeName, RoutingKey);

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
