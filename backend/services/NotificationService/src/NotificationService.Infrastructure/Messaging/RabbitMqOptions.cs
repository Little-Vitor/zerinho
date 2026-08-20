namespace NotificationService.Infrastructure.Messaging;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "apprateio";
    public string Password { get; set; } = "apprateio";
    public string ExchangeName { get; set; } = "apprateio.events";
    public string PasswordResetQueueName { get; set; } = "notification-service.password-reset-requested";
    public string ParticipantInvitedQueueName { get; set; } = "notification-service.participant-invited";
    public string AdminApprovalRequestedQueueName { get; set; } = "notification-service.admin-approval-requested";
}
