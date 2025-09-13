namespace FocaAi.WebApi.IntegrationTests.Product;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

[Collection(nameof(IntegrationCollection))]
public class GetBySlugTest(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    private record CreateDto(string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Get_Product_BySlug_ReturnsProduct()
    {
        var slug = $"this-is-my-product-{Guid.NewGuid():N}";
        var dto = new CreateDto(
            Title: "GetBySlug Test Product",
            Description: "Product for get by slug test",
            Note: "note",
            Slug: slug,
            Price: 7.7m
        );

        var create = await _client.PostAsJsonAsync("/api/v1/products", dto);
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        // Directly query by slug we sent
        var resp = await _client.GetAsync($"/api/v1/products/{slug}");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await resp.Content.ReadAsStringAsync();
        using var doc2 = JsonDocument.Parse(body);
        var p = doc2.RootElement;

        var id = p.GetProperty("id").GetGuid();
        id.Should().NotBe(Guid.Empty);
        p.GetProperty("title").GetString().Should().Be(dto.Title);
        p.GetProperty("slug").GetString().Should().Be(dto.Slug);
        p.GetProperty("price").GetDecimal().Should().Be(dto.Price);
    }
}