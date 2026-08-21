namespace TripService.Application.DTOs;

public record ParticipantDto(Guid UserId, string Role, DateTime JoinedAt);

public record TripDto(
    Guid Id,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? CoverImageUrl,
    string Currency,
    Guid CreatedBy,
    bool Archived,
    IReadOnlyList<ParticipantDto> Participants);

public record TripSummaryDto(
    Guid Id,
    string Name,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? CoverImageUrl,
    string Currency,
    bool Archived,
    int ParticipantCount);

public record InvitationDto(Guid Id, string? Email, string Status, DateTime ExpiresAt, string Token);
