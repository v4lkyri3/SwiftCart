using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwiftCart.OrderService.Models;
using SwiftCart.OrderService.Data;
using SwiftCart.OrderService.Entities;
using SwiftCart.Contracts.Events;
using SwiftCart.Contracts.Events.Payload;
using System.Text.Json;
using Microsoft.Data.SqlClient;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;
    public OrdersController(OrderDbContext order)
    {
        _db = order;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request, [FromHeader(Name ="Idempotency-Key")] string? idempotencyKey)
    {
        if(!Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            return Unauthorized();
        
        if(string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length > 100)
            return BadRequest(new {error = "Idempotency key is required and needs to be between 1-100 characters"});

        var existing = await _db.Orders.AsNoTracking().FirstOrDefaultAsync(x=> x.UserId == userId && x.IdempotencyKey == idempotencyKey);

        if(existing is not null)
        {
            return Ok(new { existing.Id, Status=existing.Status.ToString(),existing.TotalAmount});
        }

        // Creating a new Order

        var now = DateTime.UtcNow;

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = OrderStatus.Pending,
            Currency = request.Currency.ToUpperInvariant(),
            IdempotencyKey = idempotencyKey,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Items = request.Items.Select( x => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = x.ProductId,
                Sku = x.Sku,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(x=>x.UnitPrice*x.Quantity);

        //Handling Outbox record creation

        var eventId = Guid.NewGuid();
        var correlationId = Request.Headers["X-Correlation-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString();

        var envelope = new EventEnvelope<OrderCreatedPayload>(
            eventId,
            EventNames.OrderCreated,
            1,
            now,
            correlationId,
            new OrderCreatedPayload(
                order.Id,
                userId,
                order.TotalAmount,
                order.Currency,
                order.Items.Select(x=> new OrderLineItem (x.ProductId,x.Sku, x.Quantity, x.UnitPrice)).ToList()
            )
        );

        _db.Orders.Add(order);

        var outboxMessage = new OutboxMessage
        {
            Id = eventId,
            Topic = KafkaTopics.OrderEvents,
            MessageKey = order.Id.ToString(),
            EventType = EventNames.OrderCreated,
            Payload = JsonSerializer.Serialize(envelope),
            CreateAtUtc = now,
            Status = OutboxStatus.Pending
        };
        _db.OutboxMessages.Add(outboxMessage);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number:2601 or 2627})
        {
            _db.ChangeTracker.Clear();

            var winner = await _db.Orders
                .AsNoTracking()
                .FirstAsync(x=>x.UserId == userId && x.IdempotencyKey == idempotencyKey);

            return Ok(new { winner.Id, Status=winner.Status.ToString(),winner.TotalAmount});
        }
        
        return Created($"/api/order/{order.Id}",
            new { order.Id, Status = order.Status.ToString(), order.TotalAmount});
    }
}