using CampusLostFound.Domain.Entities;
using CampusLostFound.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusLostFound.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<CollegeStudentDirectory> CollegeStudents => Set<CollegeStudentDirectory>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<MatchRecord> Matches => Set<MatchRecord>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // College Students
        builder.Entity<CollegeStudentDirectory>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasIndex(e => e.StudentId).IsUnique();
            b.Property(e => e.StudentId).HasMaxLength(8).IsRequired();
            b.Property(e => e.FullName).HasMaxLength(150).IsRequired();
            b.Property(e => e.FatherName).HasMaxLength(150).IsRequired();
            b.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired();
            b.Property(e => e.Department).HasMaxLength(100);
        });

        // Items
        builder.Entity<Item>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasIndex(e => e.ReportReference).IsUnique();
            b.Property(e => e.ReportReference).HasMaxLength(30).IsRequired();
            b.Property(e => e.Title).HasMaxLength(200).IsRequired();
            b.Property(e => e.Location).HasMaxLength(250).IsRequired();
            b.Property(e => e.PublicDescription).HasMaxLength(1000).IsRequired();
            b.Property(e => e.PrivateDetails).HasMaxLength(2000);
            b.Property(e => e.ReporterStudentId).HasMaxLength(8);
        });

        // Match Records
        builder.Entity<MatchRecord>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasOne(e => e.LostItem)
                .WithMany()
                .HasForeignKey(e => e.LostItemId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(e => e.FoundItem)
                .WithMany()
                .HasForeignKey(e => e.FoundItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Notifications
        builder.Entity<Notification>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasIndex(e => e.UserId);
        });
    }
}
