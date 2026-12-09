namespace SwiftCart.OrderService.Entities;

public class OutboxMessage
{
    public Guid Id {get; set;}
    public string Topic {get; set;} = string.Empty;
    public string MessageKey {get; set;} = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreateAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }   
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
    public OutboxStatus Status { get; set; }     
}