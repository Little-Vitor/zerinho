namespace ExpenseService.Application.Interfaces;

public record TripParticipantInfo(Guid UserId, bool IsAdmin);

public interface ITripValidationService
{
    /// <summary>
    /// Verifica junto ao Trip Service se o usuário participa da viagem informada.
    /// O token do usuário autenticado é repassado para preservar o contexto de autorização.
    /// </summary>
    Task<IReadOnlyList<TripParticipantInfo>> GetTripParticipantsAsync(Guid tripId, string bearerToken, CancellationToken ct = default);
}
