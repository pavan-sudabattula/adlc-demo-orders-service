using ShopFlow.Contracts;

namespace OrdersService.Data;

/// <summary>
/// Persistence abstraction for orders. The demo uses an in-memory store; a real
/// deployment would back this with a database.
/// </summary>
public interface IOrderStore
{
    IReadOnlyList<OrderDto> GetAll();

    OrderDto? Get(Guid id);

    void Add(OrderDto order);

    void Update(OrderDto order);
}
