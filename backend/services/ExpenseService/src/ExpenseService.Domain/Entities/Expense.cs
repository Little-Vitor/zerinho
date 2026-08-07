namespace ExpenseService.Domain.Entities;

public class Expense
{
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly ExpenseDate { get; private set; }
    public string? Location { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid PaidBy { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public bool Settled { get; private set; }
    public bool RestrictEditToCreator { get; private set; }

    private Expense() { }

    public Expense(
        Guid tripId, string name, string? description, decimal amount, DateOnly expenseDate,
        string? location, Guid categoryId, Guid paidBy, Guid createdBy, bool restrictEditToCreator)
    {
        Id = Guid.NewGuid();
        TripId = tripId;
        Name = name.Trim();
        Description = description;
        Amount = amount;
        ExpenseDate = expenseDate;
        Location = location;
        CategoryId = categoryId;
        PaidBy = paidBy;
        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;
        Settled = false;
        RestrictEditToCreator = restrictEditToCreator;
    }

    public void UpdateDetails(
        string name, string? description, decimal amount, DateOnly expenseDate,
        string? location, Guid categoryId, Guid paidBy, bool restrictEditToCreator)
    {
        Name = name.Trim();
        Description = description;
        Amount = amount;
        ExpenseDate = expenseDate;
        Location = location;
        CategoryId = categoryId;
        PaidBy = paidBy;
        RestrictEditToCreator = restrictEditToCreator;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkSettled()
    {
        Settled = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
