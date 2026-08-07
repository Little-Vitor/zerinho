using System.Security.Cryptography;
using TripService.Application.Interfaces;

namespace TripService.Infrastructure.Security;

public class InvitationTokenGenerator : IInvitationTokenGenerator
{
    public string Generate()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }
}
