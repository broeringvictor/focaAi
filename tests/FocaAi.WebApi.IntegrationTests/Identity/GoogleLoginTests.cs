using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Identity;

[CollectionDefinition(nameof(ApiCollection))]
public class ApiCollection : ICollectionFixture<HttpClientFixture> { }

[Collection(nameof(ApiCollection))]
public class GoogleLoginTests
{
    private readonly HttpClient _client;
    private const string Endpoint = "/api/v1/identity/auth/google";

    public GoogleLoginTests(HttpClientFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact(DisplayName = "POST /identity/auth/google with invalid token returns 401 or 400")]
    public async Task InvalidToken_ReturnsUnauthorizedOrBadRequest()
    {
        // Arrange
        var payload = new { idToken = "bogus.invalid.token" };
        var json = JsonSerializer.Serialize(payload);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        using var resp = await _client.PostAsync(Endpoint, content);

        // Assert
        resp.StatusCode.Should().BeOneOf(HttpStatusCode.Unauthorized, HttpStatusCode.BadRequest);

        // If problem+json is returned, content-type should reflect that
        if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
        {
            resp.Content.Headers.ContentType?.MediaType.Should().BeOneOf("application/problem+json", "application/json");
        }
    }

    [Fact(DisplayName = "POST /identity/auth/google with empty body returns 400")]
    public async Task EmptyBody_ReturnsBadRequest()
    {
        // Arrange
        using var content = new StringContent("", Encoding.UTF8, "application/json");

        // Act
        using var resp = await _client.PostAsync(Endpoint, content);

        // Assert
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        // Content type often problem+json on validation errors
        resp.Content.Headers.ContentType?.MediaType.Should().BeOneOf("application/problem+json", "application/json");
    }
}
using System;
using System.Net.Http;

namespace FocaAi.WebApi.IntegrationTests.Support;

// Provides a single HttpClient per test collection.
// Set API_BASE_URL env var to override the default http://localhost:5227.
public class HttpClientFixture : IDisposable
{
    public HttpClient Client { get; }

    public HttpClientFixture()
    {
        var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL")?.Trim().TrimEnd('/')
                      ?? "http://localhost:5227";
        Client = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public void Dispose()
    {
        Client.Dispose();
    }
}

