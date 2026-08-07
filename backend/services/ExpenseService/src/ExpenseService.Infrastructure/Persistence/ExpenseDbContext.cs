using ExpenseService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence;

public class ExpenseDbContext : DbContext
{
    public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseParticipant> ExpenseParticipants => Set<ExpenseParticipant>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ExpenseAttachment> ExpenseAttachments => Set<ExpenseAttachment>();
    public DbSet<SettlementPayment> SettlementPayments => Set<SettlementPayment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("expenses");

        modelBuilder.Entity<Expense>(builder =>
        {
            builder.ToTable("expenses");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Amount).HasColumnType("decimal(12,2)");
            builder.Property(e => e.Location).HasMaxLength(300);
            builder.HasIndex(e => e.TripId);
        });

        modelBuilder.Entity<ExpenseParticipant>(builder =>
        {
            builder.ToTable("expense_participants");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.ShareAmount).HasColumnType("decimal(12,2)");
            builder.HasIndex(p => p.ExpenseId);
            builder.HasIndex(p => new { p.ExpenseId, p.UserId }).IsUnique();
        });

        modelBuilder.Entity<Category>(builder =>
        {
            builder.ToTable("categories");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Icon).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Color).IsRequired().HasMaxLength(20);
            builder.HasIndex(c => c.TripId);

            builder.HasData(DefaultCategories.Seed());
        });

        modelBuilder.Entity<ExpenseAttachment>(builder =>
        {
            builder.ToTable("expense_attachments");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.FileUrl).IsRequired().HasMaxLength(2048);
            builder.Property(a => a.FileName).IsRequired().HasMaxLength(300);
            builder.Property(a => a.ContentType).IsRequired().HasMaxLength(150);
            builder.HasIndex(a => a.ExpenseId);
        });

        modelBuilder.Entity<SettlementPayment>(builder =>
        {
            builder.ToTable("settlement_payments");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Amount).HasColumnType("decimal(12,2)");
            builder.HasIndex(s => new { s.TripId, s.FromUserId, s.ToUserId });
        });

        modelBuilder.Entity<AuditLog>(builder =>
        {
            builder.ToTable("audit_logs");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.EntityType).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Action).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(a => a.TripId);
        });
    }
}
