using Microsoft.EntityFrameworkCore;
using SwiftCart.OrderService.Entities;

namespace SwiftCart.OrderService.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property( o => o.Status).HasConversion<int>();
            entity.Property(o => o.TotalAmount).HasPrecision(18,2);
            entity.Property(o => o.Currency).HasMaxLength(3).IsRequired();
            entity.Property(o => o.IdempotencyKey).HasMaxLength(100);
            entity.Property(o => o.RowVersion).IsRowVersion();

            entity.HasIndex(o => new {o.UserId,o.IdempotencyKey})
                .IsUnique()
                .HasFilter("[IdempotencyKey] IS NOT NULL");
            
            entity.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(x=>x.Id);
            entity.Property(x=>x.Sku).HasMaxLength(64).IsRequired();
            entity.Property(x=>x.UnitPrice).HasPrecision(18,2);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x=>x.Topic).HasMaxLength(200).IsRequired();
            entity.Property(x=>x.MessageKey).HasMaxLength(100).IsRequired();
            entity.Property(x=>x.EventType).HasMaxLength(100).IsRequired();
            entity.Property(x=>x.Payload).IsRequired();
            entity.Property(x=>x.Status).HasConversion<int>();
            entity.Property(x=>x.LastError).HasMaxLength(2000);

            entity.HasIndex(x=> new { x.Status,x.CreateAtUtc});
        });
    }
}