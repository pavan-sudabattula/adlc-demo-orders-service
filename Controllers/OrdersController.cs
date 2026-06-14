using Microsoft.AspNetCore.Mvc;
using OrdersService.Services;
using ShopFlow.Contracts;

namespace OrdersService.Controllers;

/// <summary>
/// Owns the order lifecycle. Creates orders by enriching incoming items with
/// product data fetched from catalog-service, and exposes read + confirm
/// transitions.
/// </summary>
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    /// <summary>GET /api/orders</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll()
    {
        var orders = await _orders.GetAllAsync();
        return Ok(orders);
    }

    /// <summary>GET /api/orders/{id}</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id)
    {
        var order = await _orders.GetByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    /// <summary>POST /api/orders</summary>
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request)
    {
        var order = await _orders.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>POST /api/orders/{id}/confirm — transitions Pending -> Confirmed.</summary>
    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult<OrderDto>> Confirm(Guid id)
    {
        var order = await _orders.ConfirmAsync(id);
        return order is null ? NotFound() : Ok(order);
    }
}
