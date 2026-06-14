using ShopFlow.Contracts;

namespace OrdersService.Services;

/// <summary>
/// Application logic for the order lifecycle. Coordinates the catalog client
/// (for product enrichment) and the order store (for persistence).
/// </summary>
public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

    /// <summary>Transitions an order from Pending to Confirmed. Null if not found.</summary>
    Task<OrderDto?> ConfirmAsync(Guid id, CancellationToken cancellationToken = default);
}
