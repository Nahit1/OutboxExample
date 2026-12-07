using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OutboxExample.Infrastructure.Data;
using OutboxExample.Infrastructure.Entities;
using OutboxExample.WebAPI.Events;

namespace OutboxExample.WebAPI.Controllers;

public record CreateOrderRequest(string CustomerName, decimal TotalAmount);

[ApiController]
[Route("api/orders")]
public class OrdersController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var order = Order.Create(request.CustomerName, request.TotalAmount);

        db.Orders.Add(order);
        
        db.OutboxMessages.Add(OutboxMessage.From(
            new OrderPlaced(order.Id, order.CustomerName, order.TotalAmount, order.CreatedAt)));
        
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, new { order.Id });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return order is null ? NotFound() : Ok(order);
    }
}
