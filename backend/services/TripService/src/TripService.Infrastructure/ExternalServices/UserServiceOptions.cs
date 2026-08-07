namespace TripService.Infrastructure.ExternalServices;

public class UserServiceOptions
{
    public const string SectionName = "UserService";

    public string BaseUrl { get; set; } = "http://localhost:5002";
}
