using ShopFlow.Contracts;

namespace OrdersService.Data;

/// <summary>
/// Persistence abstraction for orders. Backed by EF Core / SQLite
/// (<see cref="SqliteOrderStore"/>) in this service.
/// </summary>
public interface IOrderStore
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OrderDto?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(OrderDto order, CancellationToken cancellationToken = default);

    Task UpdateAsync(OrderDto order, CancellationToken cancellationToken = default);
}
