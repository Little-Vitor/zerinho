namespace AuthService.Infrastructure.Messaging;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "apprateio";
    public string Password { get; set; } = "apprateio";
    public string ExchangeName { get; set; } = "apprateio.events";
}
