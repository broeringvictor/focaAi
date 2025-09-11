namespace FocaAi.WebApi.IntegrationTests.Product;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

[Collection(nameof(IntegrationCollection))]
public class UpdateTest(HttpClientFixture fx)
{
    private readonly HttpClient _client = fx.Client;

    private record CreateDto(string Title, string? Description, string? Note, string Slug, decimal Price);
    private record UpdateDto(string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Put_Product_UpdatesFields()
    {
        var slug = $"upd-it-product-{Guid.NewGuid():N}";
        var createDto = new CreateDto("Update Test Product", "desc", "note", slug, 10m);
        var createResp = await _client.PostAsJsonAsync("/api/v1/products", createDto);
        createResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdJson = await createResp.Content.ReadAsStringAsync();
        using var createdDoc = JsonDocument.Parse(createdJson);
        var id = createdDoc.RootElement.GetProperty("id").GetGuid();

        var updateDto = new UpdateDto(
            Title: "Updated Title",
            Description: "Updated description",
            Note: "updated note",
            Slug: slug + "-v2",
            Price: 11.5m);

        var updateResp = await _client.PutAsJsonAsync($"/api/v1/products/{id}", updateDto);
        updateResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var updateJson = await updateResp.Content.ReadAsStringAsync();
        using var updateDoc = JsonDocument.Parse(updateJson);
        var root = updateDoc.RootElement;
        root.GetProperty("id").GetGuid().Should().Be(id);
        root.GetProperty("title").GetString().Should().Be(updateDto.Title);
        root.GetProperty("slug").GetString().Should().Be(updateDto.Slug);
        root.GetProperty("price").GetDecimal().Should().Be(updateDto.Price);
    }

    [Fact]
    public async Task Put_Product_NotFound_Returns404()
    {
        var updateDto = new UpdateDto("Missing", null, null, $"missing-{Guid.NewGuid():N}", 1m);
        var resp = await _client.PutAsJsonAsync($"/api/v1/products/{Guid.NewGuid()}", updateDto);
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}