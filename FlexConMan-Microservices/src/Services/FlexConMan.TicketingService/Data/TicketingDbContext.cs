using FlexConMan.TicketingService.Models;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.TicketingService.Data;

public class TicketingDbContext : DbContext
{
    public TicketingDbContext(DbContextOptions<TicketingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<PendingPurchase> PendingPurchases { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.CustomerId);

        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.SessionId);

        modelBuilder.Entity<PendingPurchase>()
            .HasIndex(p => p.CustomerId);

        modelBuilder.Entity<PendingPurchase>()
            .HasIndex(p => p.Status);
    }
}
