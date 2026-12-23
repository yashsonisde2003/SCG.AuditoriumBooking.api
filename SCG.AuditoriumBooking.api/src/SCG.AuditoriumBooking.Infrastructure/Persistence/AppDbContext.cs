
using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.api.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions)
        : base(dbContextOptions)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Booking> Bookings { get; set; }

    public DbSet<Auditorium> Auditoriums { get; set; }

    public DbSet<AuditoriumAvailability> AuditoriumAvailabilities { get; set; }

    public DbSet<AuditLog> AuditLogs { get; set; }

    public DbSet<AuditoriumRequest> AuditoriumRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasOne(a => a.Admin)
                .WithMany()
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Creator)
                .WithMany()
                .HasForeignKey(a => a.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Modifier)
                .WithMany()
                .HasForeignKey(a => a.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });




        modelBuilder.Entity<Booking>(entity =>
        {
            // User relationship
            entity.HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Auditorium relationship
            entity.HasOne(b => b.Auditorium)
                .WithMany()
                .HasForeignKey(b => b.AuditoriumId)
                .OnDelete(DeleteBehavior.Restrict);

            // Creator relationship
            entity.HasOne(b => b.Creator)
                .WithMany()
                .HasForeignKey(b => b.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Modifier relationship
            entity.HasOne(b => b.Modifier)
                .WithMany()
                .HasForeignKey(b => b.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Approver relationship
            entity.HasOne(b => b.Approver)
                .WithMany()
                .HasForeignKey(b => b.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Calendar and availability lookups
            entity.HasIndex(b => new
            {
                b.AuditoriumId,
                b.BookingDate,
                b.Status
            })
            .HasDatabaseName("IX_Bookings_Auditorium_Date_Status");

            // User booking history
            entity.HasIndex(b => new
            {
                b.UserId,
                b.CreatedAt
            })
            .HasDatabaseName("IX_Bookings_User_CreatedAt");

            // Only one approved booking per auditorium per day
            entity.HasIndex(b => new
            {
                b.AuditoriumId,
                b.BookingDate
            })
            .IsUnique()
            .HasFilter("[Status] = N'Approved'")
            .HasDatabaseName(
                "UX_Bookings_Auditorium_BookingDate_Approved");
        });


        // Auditorium availability configuration
        modelBuilder.Entity<AuditoriumAvailability>(entity =>
        {
            entity.HasOne(a => a.Auditorium)
                .WithMany()
                .HasForeignKey(a => a.AuditoriumId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Modifier)
                .WithMany()
                .HasForeignKey(a => a.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new
            {
                a.AuditoriumId,
                a.AvailabilityDate
            })
                .IsUnique()
                .HasDatabaseName(
                    "UX_AuditoriumAvailabilities_Auditorium_Date");
        });

        modelBuilder.Entity<AuditoriumRequest>(entity =>
        {
            entity.HasOne(r => r.Reviewer)
                .WithMany()
                .HasForeignKey(r => r.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(r => r.Email);
            entity.HasIndex(r => r.Status);
            entity.HasIndex(r => r.RequestedAt);
        });
    }
}
