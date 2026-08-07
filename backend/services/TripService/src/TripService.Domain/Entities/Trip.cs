namespace TripService.Domain.Entities;

public class Trip
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public string? CoverImageUrl { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public Guid CreatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public bool Archived { get; private set; }

    private Trip() { }

    public Trip(string name, string? description, DateOnly? startDate, DateOnly? endDate, string currency, Guid createdBy)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        Currency = currency;
        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;
        Archived = false;
    }

    public void UpdateDetails(string name, string? description, DateOnly? startDate, DateOnly? endDate, string? coverImageUrl, string currency)
    {
        Name = name.Trim();
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        CoverImageUrl = coverImageUrl;
        Currency = currency;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        Archived = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
