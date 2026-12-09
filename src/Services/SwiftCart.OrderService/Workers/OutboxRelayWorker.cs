using Microsoft.EntityFrameworkCore;
using SwiftCart.Messaging;
using SwiftCart.OrderService.Data;
using SwiftCart.OrderService.Entities;

namespace SwiftCart.OrderService.Workers;
public class OutboxRelayWorker : BackgroundService
{
    private readonly IEventPublisher _publisher;
    private readonly ILogger<OutboxRelayWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);
    private static readonly int MaxAttempts =5;


    public OutboxRelayWorker(IServiceScopeFactory scopeFactory, IEventPublisher publisher, ILogger<OutboxRelayWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _publisher = publisher;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _logger.LogInformation("Outbox relay worker has started!");

        while(!ct.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(ct);
            }
            catch(Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Outbox relay iteration failed.");
            }

            await Task.Delay(PollInterval,ct);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

        var messages = await db.OutboxMessages
            .Where(x=>x.Status == OutboxStatus.Pending)
            .OrderBy(x=>x.CreateAtUtc)
            .Take(20)
            .ToListAsync(ct);

        if (messages.Count == 0)
            return;

        foreach(var message in messages)
        {
            try
            {
                await _publisher.PublishRawAsync(message.Topic,message.MessageKey,message.Payload,ct);

                message.Status = OutboxStatus.Published;
                message.PublishedAtUtc = DateTime.UtcNow;
                message.LastError = null;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                message.AttemptCount++;

                if(message.AttemptCount >= MaxAttempts)
                {
                    message.Status = OutboxStatus.Poisoned;
                }

                _logger.LogWarning(ex, "Failed to publish outbox message {MessageId}, attemp {Attempt}",message.Id, message.AttemptCount);
            }
        } 

        await db.SaveChangesAsync(ct);
    }
}