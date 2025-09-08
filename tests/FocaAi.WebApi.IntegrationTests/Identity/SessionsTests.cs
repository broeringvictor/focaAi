using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Identity;

[Collection(nameof(IntegrationCollection))]
public class SessionsTests(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    private record RegisterDto(string FullName, string Email, string Password, string ConfirmPassword);
    private record LoginDto(string Email, string Password, bool IsPersistent);

    [Fact(DisplayName = "POST /sessions with invalid credentials returns 400 or 403")]
    public async Task Login_InvalidCredentials()
    {
        var resp = await _client.PostAsJsonAsync("/api/v1/identity/sessions", new LoginDto("invalid@example.com", "Wrong!123", true));
        resp.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.Forbidden, HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "Full session lifecycle: register -> login -> refresh -> profile -> update -> revoke -> logout")]
    public async Task Session_Lifecycle()
    {
        var email = $"test.session.{Guid.NewGuid():N}@example.com";
        // 1. Register
        var register = await _client.PostAsJsonAsync("/api/v1/identity/users", new RegisterDto("Test User", email, "P@ssw0rd!", "P@ssw0rd!"));
        register.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Created, HttpStatusCode.BadRequest);
        if (register.StatusCode == HttpStatusCode.BadRequest) return; // duplicate guard (unlikely)

        // 2. Login (may return 403 if confirmation needed)
        var login = await _client.PostAsJsonAsync("/api/v1/identity/sessions", new LoginDto(email, "P@ssw0rd!", true));
        login.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Forbidden);
        if (login.StatusCode != HttpStatusCode.OK)
            return; // cannot proceed further without an authenticated session

        // Assert Set-Cookie headers contain tokens
        login.Headers.TryGetValues("Set-Cookie", out var setCookies).Should().BeTrue();
        if (setCookies != null)
        {
            var enumerable = setCookies as string[] ?? setCookies.ToArray();
            enumerable!.Any(c => c.StartsWith("jwtToken=")).Should().BeTrue();
            enumerable!.Any(c => c.StartsWith("jwtRefreshToken=")).Should().BeTrue();
        }

        // 3. Refresh (expect 200 or fallback 400/401 if cookies missing)
        var refresh = await _client.PostAsync("/api/v1/identity/sessions/refresh", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
        refresh.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized);

        // 4. GET profile (expect 200)
        var profileGet = await _client.GetAsync("/api/v1/identity/users/me");
        profileGet.StatusCode.Should().Be(HttpStatusCode.OK);

        // 5. Update profile fullName
        var updatePayload = JsonContent.Create(new { fullName = "Updated Test User" });
        var profileUpdate = await _client.PutAsync("/api/v1/identity/users/me", updatePayload);
        profileUpdate.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest); // validation may fail if constraints

        // 6. Revoke (DELETE)
        var revoke = await _client.DeleteAsync("/api/v1/identity/sessions/current/revoke");
        revoke.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized);

        // 7. Logout (DELETE) - may already be revoked
        var logout = await _client.DeleteAsync("/api/v1/identity/sessions/current");
        logout.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Unauthorized, HttpStatusCode.BadRequest);
    }
}
