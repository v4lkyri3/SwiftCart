using Microsoft.EntityFrameworkCore;
using SwiftCart.UserService.Entities;

namespace SwiftCart.UserService.Data;
public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options ) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x=>x.Email).IsUnique();
            entity.Property(x=>x.Email).HasMaxLength(256).IsRequired();
            entity.Property(x=>x.PasswordHash).IsRequired();
            entity.Property(x=>x.FullName).HasMaxLength(200).IsRequired();
        });
    }
}