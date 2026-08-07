namespace TripService.Application.DTOs;

public record NotificationDto(Guid Id, Guid TripId, string TripName, bool IsRead, DateTime CreatedAt);
