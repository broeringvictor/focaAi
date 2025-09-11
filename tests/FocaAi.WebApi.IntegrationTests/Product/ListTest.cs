namespace FocaAi.WebApi.IntegrationTests.Product;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

[Collection(nameof(IntegrationCollection))]
public class ListTest(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    private record CreateDto(string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Get_Products_List_ContainsCreatedProduct()
    {
        var slug = $"list-it-product-{Guid.NewGuid():N}";
        var dto = new CreateDto(
            Title: "List Test Product",
            Description: "Product for list test",
            Note: "note",
            Slug: slug,
            Price: 5.5m
        );

        var create = await _client.PostAsJsonAsync("/api/v1/products", dto);
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        var resp = await _client.GetAsync("/api/v1/products");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var arr = doc.RootElement;
        arr.GetArrayLength().Should().BeGreaterThan(0); // changed assertion

        var found = false;
        foreach (var item in arr.EnumerateArray())
        {
            if (item.GetProperty("slug").GetString() == slug)
            {
                found = true;
                break;
            }
        }

        found.Should().BeTrue();
    }
}