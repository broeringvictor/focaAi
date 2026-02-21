using System.Net.Http.Json;
using System.Text.Json;

namespace FocaAi.WebApp.Services;

public class BackendApiClient(HttpClient httpClient)
{
    public async Task<LoginResult> LoginAsync(string email, string password, bool isPersistent)
    {
        var payload = new { Email = email, Password = password, IsPersistent = isPersistent };
        var response = await httpClient.PostAsJsonAsync("/api/v1/identity/sessions", payload);

        if (!response.IsSuccessStatusCode)
        {
            var (statusCode, detail) = await ParseProblemDetailsAsync(response);
            return new LoginResult
            {
                Success = false,
                StatusCode = statusCode,
                ErrorMessage = detail
            };
        }

        // The backend returns the tokens in the JSON body (in DEBUG mode):
        // { "roles": [...], "accessToken": "...", "refreshToken": "...", ... }
        var body = await response.Content.ReadAsStringAsync();
        var result = new LoginResult { Success = true };

        try
        {
            var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            // Response may be wrapped: { "data": { ... }, "message": "..." }
            var data = root.TryGetProperty("data", out var dataProp) ? dataProp : root;

            if (data.TryGetProperty("accessToken", out var accessToken))
                result.JwtToken = accessToken.GetString();

            if (data.TryGetProperty("refreshToken", out var refreshToken))
                result.JwtRefreshToken = refreshToken.GetString();
        }
        catch
        {
            // If we can't parse tokens from body, login technically succeeded
            // but we won't have tokens to set cookies
        }

        return result;
    }

    public async Task<RegisterResult> RegisterAsync(string email, string password, string confirmPassword)
    {
        var payload = new { Email = email, Password = password, ConfirmPassword = confirmPassword };
        var response = await httpClient.PostAsJsonAsync("/api/v1/identity/users", payload);

        if (!response.IsSuccessStatusCode)
        {
            var (_, detail) = await ParseProblemDetailsAsync(response);
            return new RegisterResult { Success = false, ErrorMessage = detail };
        }

        return new RegisterResult { Success = true };
    }

    private static async Task<(int StatusCode, string Message)> ParseProblemDetailsAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        try
        {
            var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            var statusCode = root.TryGetProperty("status", out var statusProp)
                ? statusProp.GetInt32()
                : (int)response.StatusCode;

            var detail = root.TryGetProperty("detail", out var detailProp)
                ? detailProp.GetString()
                : root.TryGetProperty("message", out var msgProp)
                    ? msgProp.GetString()
                    : body;

            return (statusCode, detail ?? body);
        }
        catch
        {
            return ((int)response.StatusCode, body);
        }
    }
}

public class LoginResult
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? JwtToken { get; set; }
    public string? JwtRefreshToken { get; set; }
}

public class RegisterResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}
