namespace FocaAi.WebApi.IntegrationTests.Product;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

[Collection(nameof(IntegrationCollection))]
public class CreateTest(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    private record CreateDto(string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Post_Product_ReturnsCreatedAndBody()
    {
        var dto = new CreateDto(
            Title: "Integration Test Product",
            Description: "A product created during integration tests",
            Note: "note",
            Slug: $"it-product-{Guid.NewGuid():N}",
            Price: 19.9m
        );

        var resp = await _client.PostAsJsonAsync("/api/v1/products", dto);
        resp.StatusCode.Should().Be(HttpStatusCode.Created);

        var content = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;

        root.GetProperty("id").GetGuid().Should().NotBe(Guid.Empty);
        root.GetProperty("title").GetString().Should().Be(dto.Title);
        root.GetProperty("slug").GetString().Should().Be(dto.Slug);
        root.GetProperty("price").GetDecimal().Should().Be(dto.Price);
    }

    [Fact]
    public async Task Post_Product_DuplicateSlug_Returns409()
    {
        var slug = $"dup-slug-{Guid.NewGuid():N}";
        var first = new CreateDto("Prod 1", null, null, slug, 10m);
        var second = new CreateDto("Prod 2", null, null, slug, 11m);

        var r1 = await _client.PostAsJsonAsync("/api/v1/products", first);
        r1.StatusCode.Should().Be(HttpStatusCode.Created);

        var r2 = await _client.PostAsJsonAsync("/api/v1/products", second);
        r2.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var body = await r2.Content.ReadAsStringAsync();
        body.Should().Match(s => s.Contains("slug", StringComparison.OrdinalIgnoreCase) || s.Contains("existe", StringComparison.OrdinalIgnoreCase),
            "a mensagem de conflito deve indicar o motivo (slug duplicado)");
    }
}