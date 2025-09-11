namespace FocaAi.WebApi.IntegrationTests.Product;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

[Collection(nameof(IntegrationCollection))]
public class DeleteTest(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;
    private record CreateDto(string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Delete_Product_Returns204_And_Subsequent_Get_404()
    {
        var dto = new CreateDto("Delete Test Product", null, null, $"del-it-product-{Guid.NewGuid():N}", 3.3m);
        var create = await _client.PostAsJsonAsync("/api/v1/products", dto);
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        var json = await create.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var id = doc.RootElement.GetProperty("id").GetGuid();

        var del = await _client.DeleteAsync($"/api/v1/products/{id}");
        del.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var get = await _client.GetAsync($"/api/v1/products/{id}");
        get.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_Product_Twice_Returns404_Second_Time()
    {
        var dto = new CreateDto("Delete Twice Product", null, null, $"del2-it-product-{Guid.NewGuid():N}", 4.4m);
        var create = await _client.PostAsJsonAsync("/api/v1/products", dto);
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        var json = await create.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var id = doc.RootElement.GetProperty("id").GetGuid();

        var first = await _client.DeleteAsync($"/api/v1/products/{id}");
        first.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var second = await _client.DeleteAsync($"/api/v1/products/{id}");
        second.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_Product_NotFound_Returns404()
    {
        var resp = await _client.DeleteAsync($"/api/v1/products/{Guid.NewGuid()}");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

