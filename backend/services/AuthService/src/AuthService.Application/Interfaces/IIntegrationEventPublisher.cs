namespace AuthService.Application.Interfaces;

public record PasswordResetRequestedEvent(Guid UserId, string Email, string Name, string ResetToken);

public record UserRegisteredEvent(Guid UserId, string Email, string Name);

public interface IIntegrationEventPublisher
{
    Task PublishPasswordResetRequestedAsync(PasswordResetRequestedEvent @event, CancellationToken ct = default);
    Task PublishUserRegisteredAsync(UserRegisteredEvent @event, CancellationToken ct = default);
}
