namespace TripService.Application.Interfaces;

public record ParticipantInvitedEvent(Guid TripId, string TripName, string Email, string InvitationToken);

public interface IIntegrationEventPublisher
{
    Task PublishParticipantInvitedAsync(ParticipantInvitedEvent @event, CancellationToken ct = default);
}
