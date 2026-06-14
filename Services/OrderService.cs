using OrdersService.Clients;
using OrdersService.Data;
using ShopFlow.Contracts;

namespace OrdersService.Services;

/// <summary>
/// Default <see cref="IOrderService"/>. Builds orders by fetching each product
/// from catalog-service, capturing its name and price onto the order line, and
/// summing line totals into the order total.
/// </summary>
public class OrderService : IOrderService
{
    private readonly ICatalogClient _catalog;
    private readonly IOrderStore _store;

    public OrderService(ICatalogClient catalog, IOrderStore store)
    {
        _catalog = catalog;
        _store = store;
    }

    public Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_store.GetAll());

    public Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(_store.Get(id));

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var lines = new List<OrderLine>();
        var total = Money.Zero();

        foreach (var item in request.Items)
        {
            var product = await _catalog.GetProductAsync(item.ProductId, cancellationToken);
            if (product is null)
                throw new InvalidOperationException($"Product {item.ProductId} was not found in catalog-service.");

            var line = new OrderLine
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
            };

            lines.Add(line);
            total = total.Add(line.LineTotal);
        }

        var order = new OrderDto
        {
            Id = Guid.NewGuid(),
            CustomerEmail = request.CustomerEmail,
            Lines = lines,
            Total = total,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow,
        };

        _store.Add(order);
        return order;
    }

    public Task<OrderDto?> ConfirmAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = _store.Get(id);
        if (order is null)
            return Task.FromResult<OrderDto?>(null);

        var confirmed = order with { Status = OrderStatus.Confirmed };
        _store.Update(confirmed);
        return Task.FromResult<OrderDto?>(confirmed);
    }
}
