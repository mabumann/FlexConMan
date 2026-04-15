using FlexConMan.ConferenceService.Models;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.ConferenceService.Data;

public class ConferenceDbContext : DbContext
{
    public ConferenceDbContext(DbContextOptions<ConferenceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Conference> Conferences { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Presentation> Presentations { get; set; }
    public DbSet<Contingent> Contingents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Session>()
            .HasOne(s => s.Conference)
            .WithMany(c => c.Sessions)
            .HasForeignKey(s => s.ConferenceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Session>()
            .HasOne(s => s.Presentation)
            .WithMany(p => p.Sessions)
            .HasForeignKey(s => s.PreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Session>()
            .HasOne(s => s.Contingent)
            .WithMany(cg => cg.Sessions)
            .HasForeignKey(s => s.ContingentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
