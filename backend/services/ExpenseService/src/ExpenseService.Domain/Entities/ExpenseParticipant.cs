namespace ExpenseService.Domain.Entities;

public class ExpenseParticipant
{
    public Guid Id { get; private set; }
    public Guid ExpenseId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal ShareAmount { get; private set; }

    private ExpenseParticipant() { }

    public ExpenseParticipant(Guid expenseId, Guid userId, decimal shareAmount)
    {
        Id = Guid.NewGuid();
        ExpenseId = expenseId;
        UserId = userId;
        ShareAmount = shareAmount;
    }
}
