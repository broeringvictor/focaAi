using System.Net.Http.Json;
using System.Text.Json;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Identity;

[Collection(nameof(IntegrationCollection))]
public class EmailFlowTests(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    // Matches API CreateUserDto shape
    public record TestRegisterDto(string FullName, string Email, string Password, string ConfirmPassword);

    [Fact]
    public async Task RegisterAsync_SendsConfirmationEmail_WhenRequireConfirmedEmail()
    {
        var apiKey = Environment.GetEnvironmentVariable("MAILOSAUR_API_KEY");
        var serverDomain = Environment.GetEnvironmentVariable("MAILOSAUR_SERVER_DOMAIN") ?? "a3tuvq9f.mailosaur.net";
        var serverId = Environment.GetEnvironmentVariable("MAILOSAUR_SERVER_ID") ?? "a3tuvq9f";

        var email = $"test-{Guid.NewGuid():N}@{serverDomain}";
        var dto = new TestRegisterDto(
            FullName: "Mailosaur Test",
            Email: email,
            Password: "P@ssw0rd9",
            ConfirmPassword: "P@ssw0rd9"
        );

        // New registration route
        var resp = await _client.PostAsJsonAsync("/api/v1/identity/users", dto);
        resp.EnsureSuccessStatusCode();

        // If Mailosaur not configured just smoke-test registration
        if (string.IsNullOrWhiteSpace(apiKey))
            return;

        using var mailosaur = new HttpClient { BaseAddress = new Uri("https://mailosaur.com/") };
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
                        return true;
                }
                catch { }
            }
            await Task.Delay(1500);
        }
        return false;
    }
}
