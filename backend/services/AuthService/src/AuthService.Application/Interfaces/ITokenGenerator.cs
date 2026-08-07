namespace AuthService.Application.Interfaces;

public record AccessTokenResult(string Token, DateTime ExpiresAt);

public interface ITokenGenerator
{
    AccessTokenResult GenerateAccessToken(Guid userId, string email, string name);

    string GenerateRefreshTokenPlainText();

    string Hash(string plainText);
}
