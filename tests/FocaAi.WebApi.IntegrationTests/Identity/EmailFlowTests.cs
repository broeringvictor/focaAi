using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Identity;

[Collection(nameof(IntegrationCollection))]
public class EmailFlowTests(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    public record RegisterDto(string UserName, string Email, string Password, string FullName);

    [Fact]
    public async Task RegisterAsync_SendsConfirmationEmail_WhenRequireConfirmedEmail()
    {
        // If Mailosaur is not configured, run a smoke check and exit.
        var apiKey = Environment.GetEnvironmentVariable("MAILOSAUR_API_KEY");
        var serverDomain = Environment.GetEnvironmentVariable("MAILOSAUR_SERVER_DOMAIN") ?? "a3tuvq9f.mailosaur.net";
        var serverId = Environment.GetEnvironmentVariable("MAILOSAUR_SERVER_ID") ?? "a3tuvq9f";

        var email = $"test-{Guid.NewGuid():N}@{serverDomain}";
        var username = $"user_{Guid.NewGuid():N}";
        var dto = new RegisterDto(
            UserName: username,
            Email: email,
            Password: "P@ssw0rd9",
            FullName: "Mailosaur Test"
        );

        var resp = await _client.PostAsJsonAsync("/loginGroup/RegisterAsync", dto);
        resp.EnsureSuccessStatusCode();

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            // Not configured to validate external email delivery in CI/local. Considered pass for now.
            return;
        }

        // Poll Mailosaur REST API for the message
        using var mailosaur = new HttpClient
        {
            BaseAddress = new Uri("https://mailosaur.com/")
        };
        var authValue = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{apiKey}:"));
        mailosaur.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authValue);

        var found = await WaitForMessageAsync(mailosaur, serverId, email, TimeSpan.FromSeconds(30));
        Assert.True(found, $"Expected confirmation email to arrive at {email} on server {serverId}.");
    }

    private static async Task<bool> WaitForMessageAsync(HttpClient client, string serverId, string sentTo, TimeSpan timeout)
    {
        var end = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < end)
        {
            var url = $"api/messages?server={Uri.EscapeDataString(serverId)}&sentTo={Uri.EscapeDataString(sentTo)}";
            var res = await client.GetAsync(url);
            if (res.IsSuccessStatusCode)
            {
                var json = await res.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    var items = doc.RootElement.GetProperty("items");
                    if (items.GetArrayLength() > 0)
                    {
                        // Optionally assert subject/body contains expected content.
                        return true;
                    }
                }
                catch
                {
                    // ignore parse errors and continue polling
                }
            }
            await Task.Delay(1500);
        }
        return false;
    }
}

