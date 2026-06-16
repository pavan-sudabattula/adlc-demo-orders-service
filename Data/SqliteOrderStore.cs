using Microsoft.EntityFrameworkCore;
using ShopFlow.Contracts;

namespace OrdersService.Data;

/// <summary>
/// EF Core / SQLite implementation of <see cref="IOrderStore"/>. Translates
/// between the immutable <see cref="OrderDto"/> contract and the mutable
/// <see cref="OrderEntity"/> persistence model.
/// </summary>
public class SqliteOrderStore : IOrderStore
{
    private readonly OrdersDbContext _context;

    public SqliteOrderStore(OrdersDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Orders
            .Include(o => o.Lines)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(ToDto).ToList();
    }

    public async Task<OrderDto?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Orders
            .Include(o => o.Lines)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        return entity is null ? null : ToDto(entity);
    }

    public async Task AddAsync(OrderDto order, CancellationToken cancellationToken = default)
    {
        if (order is null) throw new ArgumentNullException(nameof(order));

        _context.Orders.Add(ToEntity(order));
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(OrderDto order, CancellationToken cancellationToken = default)
    {
        if (order is null) throw new ArgumentNullException(nameof(order));

        var entity = await _context.Orders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == order.Id, cancellationToken);

        if (entity is null)
            throw new InvalidOperationException($"Order {order.Id} was not found.");

        // The demo only mutates status after creation; line items are immutable.
        entity.Status = order.Status;
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static OrderDto ToDto(OrderEntity entity)
    {
        var lines = entity.Lines
            .Select(l => new OrderLine(l.ProductId, l.Name, l.Price, l.Quantity))
            .ToList();

        return new OrderDto(entity.Id, entity.CustomerEmail, lines)
        {
            Status = entity.Status,
        };
    }

    private static OrderEntity ToEntity(OrderDto dto) => new()
    {
        Id = dto.Id,
        CustomerEmail = dto.CustomerEmail,
        Status = dto.Status,
        Lines = dto.Lines
            .Select(l => new OrderLineEntity
            {
                ProductId = l.ProductId,
                Name = l.Name,
                Price = l.Price,
                Quantity = l.Quantity,
            })
            .ToList(),
    };
}
