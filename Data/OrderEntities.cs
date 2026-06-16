using System;
using System.Collections.Generic;
using ShopFlow.Contracts;

namespace OrdersService.Data;

/// <summary>
/// EF Core persistence model for an order. Kept separate from the
/// <see cref="OrderDto"/> contract because the contract type is immutable
/// (constructor-only, computed <c>Lines</c> collection) and therefore not
/// directly mappable by EF. <see cref="SqliteOrderStore"/> maps between the two.
/// </summary>
public class OrderEntity
{
    public Guid Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public OrderStatus Status { get; set; }

    public List<OrderLineEntity> Lines { get; set; } = new();
}

/// <summary>EF Core persistence model for a single order line.</summary>
public class OrderLineEntity
{
    public int Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}
