namespace NotificationService.Infrastructure.Email;

public class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string FromAddress { get; set; } = "no-reply@apprateio.local";
    public string FromName { get; set; } = "Zerinho";
    public string FrontendBaseUrl { get; set; } = "http://localhost:5173";
}
