namespace ExpenseService.Application.DTOs;

public record ExpenseParticipantDto(Guid UserId, decimal ShareAmount);

public record ExpenseDto(
    Guid Id,
    Guid TripId,
    string Name,
    string? Description,
    decimal Amount,
    DateOnly ExpenseDate,
    string? Location,
    Guid CategoryId,
    Guid PaidBy,
    Guid CreatedBy,
    bool Settled,
    bool RestrictEditToCreator,
    IReadOnlyList<ExpenseParticipantDto> Participants);

public record CategoryDto(Guid Id, string Name, string Icon, string Color, Guid? TripId, bool IsDefault);

public record AttachmentDto(Guid Id, string FileUrl, string FileName, string ContentType, DateTime UploadedAt);
