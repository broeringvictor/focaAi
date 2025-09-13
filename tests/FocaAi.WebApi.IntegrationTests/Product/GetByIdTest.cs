namespace FocaAi.WebApi.IntegrationTests.Product;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

[Collection(nameof(IntegrationCollection))]
public class GetByIdTest(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    private record CreateDto(string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Get_Product_ById_ReturnsProduct()
    {
        var dto = new CreateDto(
            Title: "GetById Test Product",
            Description: "Product for get by id test",
            Note: "note",
            Slug: $"getbyid-it-product-{Guid.NewGuid():N}",
            Price: 7.7m
        );

        var create = await _client.PostAsJsonAsync("/api/v1/products", dto);
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        var content = await create.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;
        var id = root.GetProperty("id").GetGuid();

        var resp = await _client.GetAsync($"/api/v1/products/id={id}");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await resp.Content.ReadAsStringAsync();
        using var doc2 = JsonDocument.Parse(body);
        var p = doc2.RootElement;

        p.GetProperty("id").GetGuid().Should().Be(id);
        p.GetProperty("title").GetString().Should().Be(dto.Title);
        p.GetProperty("slug").GetString().Should().Be(dto.Slug);
        p.GetProperty("price").GetDecimal().Should().Be(dto.Price);
    }
}