namespace TripService.Application.Interfaces;

public interface IUserLookupService
{
    /// <summary>
    /// Verifica junto ao User Service se já existe uma conta cadastrada com o e-mail informado.
    /// O token do usuário autenticado é repassado para preservar o contexto de autorização.
    /// </summary>
    Task<Guid?> FindUserIdByEmailAsync(string email, string bearerToken, CancellationToken ct = default);
}
