using Microsoft.EntityFrameworkCore;
using TripService.Domain.Entities;

namespace TripService.Infrastructure.Persistence;

public class TripDbContext : DbContext
{
    public TripDbContext(DbContextOptions<TripDbContext> options) : base(options) { }

    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripParticipant> TripParticipants => Set<TripParticipant>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("trips");

        modelBuilder.Entity<Trip>(builder =>
        {
            builder.ToTable("trips");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Currency).IsRequired().HasMaxLength(3);
            builder.Property(t => t.CoverImageUrl).HasMaxLength(2048);
        });

        modelBuilder.Entity<TripParticipant>(builder =>
        {
            builder.ToTable("trip_participants");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Role).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(p => new { p.TripId, p.UserId }).IsUnique();
            builder.HasIndex(p => p.UserId);
        });

        modelBuilder.Entity<Invitation>(builder =>
        {
            builder.ToTable("invitations");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(256);
            builder.Property(i => i.Token).IsRequired();
            builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(i => i.Token).IsUnique();
            builder.HasIndex(i => i.TripId);
        });

        modelBuilder.Entity<Notification>(builder =>
        {
            builder.ToTable("notifications");
            builder.HasKey(n => n.Id);
            builder.Property(n => n.TripName).IsRequired().HasMaxLength(200);
            builder.Property(n => n.InvitationToken).IsRequired();
            builder.HasIndex(n => n.UserId);
        });
    }
}
