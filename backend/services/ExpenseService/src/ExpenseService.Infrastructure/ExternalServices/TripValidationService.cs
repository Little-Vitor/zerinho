using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;

namespace ExpenseService.Infrastructure.ExternalServices;

public class TripValidationService : ITripValidationService
{
    private readonly HttpClient _httpClient;

    private record TripParticipantResponse(
        [property: JsonPropertyName("userId")] Guid UserId,
        [property: JsonPropertyName("role")] string Role);

    private record TripResponse(
        [property: JsonPropertyName("participants")] List<TripParticipantResponse> Participants);

    public TripValidationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<TripParticipantInfo>> GetTripParticipantsAsync(
        Guid tripId, string bearerToken, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/trips/{tripId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, ct);
        }
        catch (HttpRequestException)
        {
            throw new TripServiceUnavailableException();
        }

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            throw new NotTripParticipantException();
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new TripServiceUnavailableException();
        }

        var body = await response.Content.ReadFromJsonAsync<TripResponse>(cancellationToken: ct)
            ?? throw new TripServiceUnavailableException();

        return body.Participants
            .Select(p => new TripParticipantInfo(p.UserId, string.Equals(p.Role, "Admin", StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}
