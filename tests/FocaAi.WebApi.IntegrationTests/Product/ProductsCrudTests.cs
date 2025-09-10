using System.Net;
using System.Net.Http.Json;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Product;

[Collection(nameof(IntegrationCollection))]
public class ProductsCrudTests(HttpClientFixture fixture)
{
    private readonly HttpClient _client = fixture.Client;

    private record CreateProductDto(string Title, string? Description, string? Note, string Slug, decimal PriceAmount);
    private record UpdateProductDto(string Title, string? Description, string? Note, string Slug, decimal PriceAmount);

    [Fact]
    public async Task Create_Get_Update_Delete_List_Product_Flow()
    {
        // Create
        var createDto = new CreateProductDto("Notebook Gamer", "RTX 4060", "Linha 2025", "Notebook Gamer RTX 4060", 7599.999m);
        var createResp = await _client.PostAsJsonAsync("/api/v1/products", createDto);
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<dynamic>();
        Assert.NotNull(created);
        Guid id = Guid.Parse((string)created.id);
        Assert.Equal("Notebook Gamer", (string)created.title);
        Assert.Equal("notebook-gamer-rtx-4060", (string)created.slug);
        Assert.Equal(7600.00m, (decimal)created.price);

        // Get by id
        var getResp = await _client.GetAsync($"/api/v1/products/{id}");
        Assert.Equal(HttpStatusCode.OK, getResp.StatusCode);
        var got = await getResp.Content.ReadFromJsonAsync<dynamic>();
        Assert.Equal(id.ToString(), (string)got.id);

        // Update
        var updateDto = new UpdateProductDto("Mouse Sem Fio", "RGB 16000 DPI", "Nova geração", "Mouse Sem Fio RGB", 199.457m);
        var updateResp = await _client.PutAsJsonAsync($"/api/v1/products/{id}", updateDto);
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);
        var updated = await updateResp.Content.ReadFromJsonAsync<dynamic>();
        Assert.Equal("Mouse Sem Fio", (string)updated.title);
        Assert.Equal("mouse-sem-fio-rgb", (string)updated.slug);
        Assert.Equal(199.46m, (decimal)updated.price);

        // List
        var listResp = await _client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);
        var list = await listResp.Content.ReadFromJsonAsync<List<dynamic>>();
        Assert.Contains(list, x => (string)x.id == id.ToString());

        // Delete (soft)
        var delResp = await _client.DeleteAsync($"/api/v1/products/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delResp.StatusCode);

        // Get should be 404
        var getAfterDel = await _client.GetAsync($"/api/v1/products/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDel.StatusCode);
    }

    [Fact]
    public async Task Get_Should_Return_404_For_Unknown()
    {
        var resp = await _client.GetAsync($"/api/v1/products/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
