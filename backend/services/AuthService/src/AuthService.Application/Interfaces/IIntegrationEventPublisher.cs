namespace AuthService.Application.Interfaces;

public record PasswordResetRequestedEvent(Guid UserId, string Email, string Name, string ResetToken);

public record UserRegisteredEvent(Guid UserId, string Email, string Name);

public record AdminApprovalRequestedEvent(Guid UserId, string Name, string Email, string PlainToken);

public interface IIntegrationEventPublisher
{
    Task PublishPasswordResetRequestedAsync(PasswordResetRequestedEvent @event, CancellationToken ct = default);
    Task PublishUserRegisteredAsync(UserRegisteredEvent @event, CancellationToken ct = default);
    Task PublishAdminApprovalRequestedAsync(AdminApprovalRequestedEvent @event, CancellationToken ct = default);
}
