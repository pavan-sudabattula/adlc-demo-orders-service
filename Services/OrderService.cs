using OrdersService.Clients;
using OrdersService.Data;
using ShopFlow.Contracts;

namespace OrdersService.Services;

/// <summary>
/// Default <see cref="IOrderService"/>. Builds orders by fetching each product
/// from catalog-service, capturing its name and unit price onto the order line,
/// then persisting through the <see cref="IOrderStore"/>.
/// </summary>
public class OrderService : IOrderService
{
    private readonly ICatalogClient _catalog;
    private readonly IOrderStore _store;

    public OrderService(ICatalogClient catalog, IOrderStore store)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => _store.GetAllAsync(cancellationToken);

    public Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _store.GetAsync(id, cancellationToken);

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));

        var lines = new List<OrderLine>();
        foreach (var item in request.Items ?? new List<OrderItemRequest>())
        {
            var product = await _catalog.GetProductAsync(item.ProductId, cancellationToken);
            if (product is null)
                throw new InvalidOperationException($"Product {item.ProductId} was not found in catalog-service.");

            // Capture the unit price at the time the order is placed.
            lines.Add(new OrderLine(product.Id, product.Name, product.Price.Amount, item.Quantity));
        }

        var order = new OrderDto(Guid.NewGuid(), request.CustomerEmail, lines)
        {
            Status = OrderStatus.Pending,
        };

        await _store.AddAsync(order, cancellationToken);
        return order;
    }

    public async Task<OrderDto?> ConfirmAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _store.GetAsync(id, cancellationToken);
        if (order is null)
            return null;

        order.Status = OrderStatus.Confirmed;
        await _store.UpdateAsync(order, cancellationToken);
        return order;
    }
}
