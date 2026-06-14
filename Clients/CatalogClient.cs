using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ShopFlow.Contracts;

namespace OrdersService.Clients;

/// <summary>
/// HTTP implementation of <see cref="ICatalogClient"/>. The <see cref="HttpClient"/>
/// is configured (BaseAddress) by the typed-client registration in Program.cs.
/// </summary>
public class CatalogClient : ICatalogClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _http;

    public CatalogClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ProductDto?> GetProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Mirrors ApiRoutes.Catalog.GetById ("/api/products/{id}").
        var route = ApiRoutes.Catalog.GetById.Replace("{id}", id.ToString());

        using var response = await _http.GetAsync(route, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions, cancellationToken);
    }
}
