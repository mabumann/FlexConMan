using FlexConMan.VenueService.Models;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.VenueService.Data;

public class VenueDbContext : DbContext
{
    public VenueDbContext(DbContextOptions<VenueDbContext> options)
        : base(options)
    {
    }

    public DbSet<ConferenceCenter> ConferenceCenters { get; set; }
    public DbSet<Room> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.ConferenceCenter)
            .WithMany(cc => cc.Rooms)
            .HasForeignKey(r => r.CcId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
