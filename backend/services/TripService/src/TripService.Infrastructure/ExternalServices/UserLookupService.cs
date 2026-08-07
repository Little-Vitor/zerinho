using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TripService.Application.Interfaces;

namespace TripService.Infrastructure.ExternalServices;

public class UserLookupService : IUserLookupService
{
    private readonly HttpClient _httpClient;

    private record UserProfileResponse([property: JsonPropertyName("id")] Guid Id);

    public UserLookupService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Guid?> FindUserIdByEmailAsync(string email, string bearerToken, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/by-email?email={Uri.EscapeDataString(email)}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var body = await response.Content.ReadFromJsonAsync<UserProfileResponse>(cancellationToken: ct);
        return body?.Id;
    }
}
