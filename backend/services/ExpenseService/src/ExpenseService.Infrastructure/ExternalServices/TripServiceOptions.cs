namespace ExpenseService.Infrastructure.ExternalServices;

public class TripServiceOptions
{
    public const string SectionName = "TripService";

    public string BaseUrl { get; set; } = "http://localhost:5003";
}
