using System.Net.Http.Json;
using System.Text.Json;

namespace TABIBK.Services;

public sealed class AccountApiClient(HttpClient client, ILogger<AccountApiClient> logger)
{
    public async Task<bool> RegisterAsync(string fullName, string phoneNumber, string email, string password,
        CancellationToken cancellationToken) =>
        await PostAsync<RegistrationResponse>("api/auth/register", new { fullName, phoneNumber, email, password },
            cancellationToken) is { UserId: > 0 };

    public async Task<bool> VerifyAsync(string email, string code, CancellationToken cancellationToken) =>
        await PostAsync<VerificationResponse>("api/auth/verify-otp", new { email, code }, cancellationToken) is { Success: true };

    public Task<AccountLoginResponse?> LoginAsync(string email, string password, CancellationToken cancellationToken) =>
        PostAsync<AccountLoginResponse>("api/auth/login", new { email, password }, cancellationToken);

    private async Task<T?> PostAsync<T>(string endpoint, object input, CancellationToken cancellationToken)
        where T : class
    {
        if (client.BaseAddress is null)
        {
            logger.LogWarning("The front-end account API address is not configured.");
            return null;
        }

        try
        {
            using var response = await client.PostAsJsonAsync(endpoint, input, cancellationToken);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                : null;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested &&
            exception is HttpRequestException or OperationCanceledException or JsonException)
        {
            logger.LogWarning("Could not read an account API response from {Endpoint}.", endpoint);
            return null;
        }
    }

    private sealed record RegistrationResponse(int UserId);
    private sealed record VerificationResponse(bool Success);
}

public sealed record AccountLoginResponse(string? AccessToken, DateTimeOffset ExpiresAt);
