using ShopFlow.Contracts;

namespace OrdersService.Clients;

/// <summary>
/// Thin client over catalog-service. orders-service does not own product data;
/// it fetches it here to build order lines.
/// </summary>
public interface ICatalogClient
{
    /// <summary>
    /// Fetches a single product by id from catalog-service, or null if the
    /// product does not exist (HTTP 404).
    /// </summary>
    Task<ProductDto?> GetProductAsync(Guid id, CancellationToken cancellationToken = default);
}
