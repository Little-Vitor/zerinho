namespace ExpenseService.Domain.Entities;

public class SettlementPayment
{
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public Guid FromUserId { get; private set; }
    public Guid ToUserId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime PaidAt { get; private set; }
    public bool Confirmed { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }

    private SettlementPayment() { }

    public SettlementPayment(Guid tripId, Guid fromUserId, Guid toUserId, decimal amount)
    {
        Id = Guid.NewGuid();
        TripId = tripId;
        FromUserId = fromUserId;
        ToUserId = toUserId;
        Amount = amount;
        PaidAt = DateTime.UtcNow;
        Confirmed = false;
    }

    public void Confirm()
    {
        Confirmed = true;
        ConfirmedAt = DateTime.UtcNow;
    }
}
