using SwiftCart.Contracts.Events.Payload;

namespace SwiftCart.OrderService.Entities;

public class Order
{
    public Guid Id {get; set;}
    public Guid UserId {get; set;}
    public OrderStatus Status {get; set;}
    public decimal TotalAmount {get; set;}
    public string Currency {get; set;} = "INR";
    public string? IdempotencyKey {get; set;}
    public DateTime CreatedAtUtc {get; set;}
    public DateTime UpdatedAtUtc {get; set;}
    public byte[] RowVersion {get; set;} = Array.Empty<byte>();

    public List<OrderItem> Items {get; set;} = new();
}