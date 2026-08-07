using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace UserService.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Token não contém o identificador do usuário.");

        return Guid.Parse(value);
    }
}
