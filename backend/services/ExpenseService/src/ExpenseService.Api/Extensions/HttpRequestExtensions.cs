namespace ExpenseService.Api.Extensions;

public static class HttpRequestExtensions
{
    public static string GetBearerToken(this HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();
        return header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? header["Bearer ".Length..]
            : header;
    }
}
