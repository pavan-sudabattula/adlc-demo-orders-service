using Microsoft.EntityFrameworkCore;

namespace OrdersService.Data;

/// <summary>
/// EF Core context backing the SQLite order store. Persists <see cref="OrderEntity"/>
/// aggregates (orders with their lines).
/// </summary>
public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderEntity>(order =>
        {
            order.HasKey(o => o.Id);
            order.Property(o => o.CustomerEmail).IsRequired();
            order.Property(o => o.Status).HasConversion<int>();

            order.HasMany(o => o.Lines)
                 .WithOne()
                 .HasForeignKey(l => l.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderLineEntity>(line =>
        {
            line.HasKey(l => l.Id);
            line.Property(l => l.Name).IsRequired();
            line.Property(l => l.Price).HasColumnType("TEXT"); // exact decimal storage on SQLite
        });
    }
}
