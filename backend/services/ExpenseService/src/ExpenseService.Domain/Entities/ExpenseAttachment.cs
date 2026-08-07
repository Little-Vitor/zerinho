namespace ExpenseService.Domain.Entities;

public class ExpenseAttachment
{
    public Guid Id { get; private set; }
    public Guid ExpenseId { get; private set; }
    public string FileUrl { get; private set; } = default!;
    public string FileName { get; private set; } = default!;
    public string ContentType { get; private set; } = default!;
    public DateTime UploadedAt { get; private set; }

    private ExpenseAttachment() { }

    public ExpenseAttachment(Guid expenseId, string fileUrl, string fileName, string contentType)
    {
        Id = Guid.NewGuid();
        ExpenseId = expenseId;
        FileUrl = fileUrl;
        FileName = fileName;
        ContentType = contentType;
        UploadedAt = DateTime.UtcNow;
    }
}
