namespace UserService.Application.DTOs;

public record UserProfileDto(Guid Id, string Email, string Name, string? AvatarUrl, string? PixKey);
