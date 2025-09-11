using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Product;

[Collection(nameof(IntegrationCollection))]
public class ProductsCrudTests(HttpClientFixture fixture)
{
    private readonly HttpClient _client = fixture.Client;

    // DTOs: property renamed to Price (API expectation) instead of PriceAmount
    private record CreateProductDto(string Title, string? Description, string? Note, string Slug, decimal Price);
    private record UpdateProductDto(string Title, string? Description, string? Note, string Slug, decimal Price);
    private sealed record ProductResponse(Guid Id, string Title, string? Description, string? Note, string Slug, decimal Price);

    [Fact]
    public async Task Create_Get_Update_Delete_List_Product_Flow()
    {
        var unique = Guid.NewGuid().ToString("N")[..6];
        var rawSlug = $"Notebook Gamer RTX 4060 {unique}";
        var expectedSlug = NormalizeSlugExpected(rawSlug);

        // Create
        var createDto = new CreateProductDto("Notebook Gamer", "RTX 4060", "Linha 2025", rawSlug, 7599.999m);
        var createResp = await _client.PostAsJsonAsync("/api/v1/products", createDto);
        if (createResp.StatusCode != HttpStatusCode.Created)
        {
            var body = await createResp.Content.ReadAsStringAsync();
            Assert.True(false, $"Esperado 201 Created. Status: {(int)createResp.StatusCode} {createResp.StatusCode}. Body: {body}");
        }
        var created = await createResp.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(created);
        var id = created!.Id;

        Assert.Equal("Notebook Gamer", created.Title);
        Assert.Equal(expectedSlug, created.Slug);
        Assert.Equal(7600.00m, created.Price);

        // Prefer Location header if API forneceu
        ProductResponse? got = null;
        if (createResp.Headers.Location is Uri loc)
            got = await TryReadProduct(loc.ToString());

        if (got is null)
            got = await GetProductWithRetryAsync(id, expectedSlug);

        Assert.NotNull(got);
        Assert.Equal(id, got!.Id);

        // Update (novo slug único)
        var newRawSlug = $"Mouse Sem Fio RGB {Guid.NewGuid():N}".Substring(0, 25);
        var newExpectedSlug = NormalizeSlugExpected(newRawSlug);
        var updateDto = new UpdateProductDto("Mouse Sem Fio", "RGB 16000 DPI", "Nova geração", newRawSlug, 199.457m);
        var updateResp = await _client.PutAsJsonAsync($"/api/v1/products/{id}", updateDto);
        if (updateResp.StatusCode != HttpStatusCode.OK)
        {
            var body = await updateResp.Content.ReadAsStringAsync();
            Assert.True(false, $"Esperado 200 OK no update. Status: {(int)updateResp.StatusCode} {updateResp.StatusCode}. Body: {body}");
        }
        var updated = await updateResp.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(updated);
        Assert.Equal("Mouse Sem Fio", updated!.Title);
        Assert.Equal(newExpectedSlug, updated.Slug);
        Assert.Equal(199.46m, updated.Price);

        // List
        var listResp = await _client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);
        var list = await listResp.Content.ReadFromJsonAsync<List<ProductResponse>>();
        Assert.NotNull(list);
        Assert.Contains(list!, x => x.Id == id);

        // Delete (soft)
        var delResp = await _client.DeleteAsync($"/api/v1/products/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delResp.StatusCode);

        // Get after delete should be 404 (por Id)
        var getAfterDel = await _client.GetAsync($"/api/v1/products/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDel.StatusCode);
    }

    [Fact]
    public async Task Get_Should_Return_404_For_Unknown()
    {
        var resp = await _client.GetAsync($"/api/v1/products/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    private async Task<ProductResponse?> GetProductWithRetryAsync(Guid id, string slug, int attempts = 5, int delayMs = 120)
    {
        for (var i = 0; i < attempts; i++)
        {
            var byId = await TryReadProduct($"/api/v1/products/{id}");
            if (byId is not null) return byId;

            var bySlug = await TryReadProduct($"/api/v1/products/slug/{slug}");
            if (bySlug is not null) return bySlug;

            await Task.Delay(delayMs);
        }
        return null;
    }

    private async Task<ProductResponse?> TryReadProduct(string url)
    {
        var resp = await _client.GetAsync(url);
        if (resp.StatusCode != HttpStatusCode.OK) return null;
        return await resp.Content.ReadFromJsonAsync<ProductResponse>();
    }

    // Repete lógica essencial do VO Slug para expectativa de testes (não depende do domínio)
    private static string NormalizeSlugExpected(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var normalized = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c);
        }
        var s = sb.ToString();
        s = Regex.Replace(s, @"[\s_./\\]+", "-");
        s = Regex.Replace(s, @"[^a-z0-9\-]", "");
        s = Regex.Replace(s, @"-+", "-");
        return s.Trim('-');
    }
}
