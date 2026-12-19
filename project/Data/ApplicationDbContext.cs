using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using project.Models;

namespace project.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
    public DbSet<Waitlist> Waitlists { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // User → Bookings
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Bookings)
            .WithOne(b => b.User)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User → Notifications
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Notifications)
            .WithOne(n => n.User)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User → Waitlists
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.WaitlistEntries)
            .WithOne(w => w.User)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.NoAction); // avoid multiple cascade paths

        // Category → Appointments
        builder.Entity<Category>()
            .HasMany(c => c.Appointments)
            .WithOne(a => a.Category)
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment → Bookings
        builder.Entity<Appointment>()
            .HasMany(a => a.Bookings)
            .WithOne(b => b.Appointment)
            .HasForeignKey(b => b.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Appointment → Waitlists
        builder.Entity<Appointment>()
            .HasMany(a => a.WaitlistEntries)
            .WithOne(w => w.Appointment)
            .HasForeignKey(w => w.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique: one user per appointment on waitlist
        // Admin Ownership
        builder.Entity<Category>()
            .HasOne(c => c.Admin)
            .WithMany()
            .HasForeignKey(c => c.AdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Appointment>()
            .HasOne(a => a.Admin)
            .WithMany()
            .HasForeignKey(a => a.AdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Waitlist>()
            .HasIndex(w => new { w.UserId, w.AppointmentId })
            .IsUnique();
    }
}
