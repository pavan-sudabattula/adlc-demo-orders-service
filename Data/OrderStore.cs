using System.Collections.Concurrent;
using ShopFlow.Contracts;

namespace OrdersService.Data;

/// <summary>
/// In-memory, thread-safe order store seeded with one sample confirmed order so
/// that GET /api/orders returns data on a fresh start.
/// </summary>
public class OrderStore : IOrderStore
{
    private readonly ConcurrentDictionary<Guid, OrderDto> _orders = new();

    public OrderStore()
    {
        Seed();
    }

    public IReadOnlyList<OrderDto> GetAll()
        => _orders.Values.OrderBy(o => o.CreatedAt).ToList();

    public OrderDto? Get(Guid id)
        => _orders.TryGetValue(id, out var order) ? order : null;

    public void Add(OrderDto order)
        => _orders[order.Id] = order;

    public void Update(OrderDto order)
        => _orders[order.Id] = order;

    private void Seed()
    {
        var unitPrice = new Money(29.99m);
        var line = new OrderLine
        {
            ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            ProductName = "ShopFlow Sample Widget",
            Quantity = 2,
            UnitPrice = unitPrice,
        };

        var sample = new OrderDto
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            CustomerEmail = "sample.customer@shopflow.example",
            Lines = new[] { line },
            Total = line.LineTotal,
            Status = OrderStatus.Confirmed,
            CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
        };

        _orders[sample.Id] = sample;
    }
}
