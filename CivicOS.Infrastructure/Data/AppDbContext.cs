using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Entities;
using CivicOS.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace CivicOS.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<IncidentUpdate> IncidentUpdates { get; set; }
        public DbSet<IncidentComment> IncidentComments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).HasConversion<int>();
            });

            // Incident configuration
            modelBuilder.Entity<Incident>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Title).IsRequired().HasMaxLength(200);
                entity.Property(i => i.Description).IsRequired();
                entity.Property(i => i.LocationText).IsRequired().HasMaxLength(300);
                entity.Property(i => i.Category).HasConversion<int>();
                entity.Property(i => i.Severity).HasConversion<int>();
                entity.Property(i => i.Status).HasConversion<int>();
                entity.Property(i => i.UrgencyLevel).HasConversion<int>();

                // Incident → ReportedBy (one user reports many incidents)
                entity.HasOne(i => i.ReportedBy)
                    .WithMany(u => u.ReportedIncidents)
                    .HasForeignKey(i => i.ReportedById)
                    .OnDelete(DeleteBehavior.Restrict);

                // Incident → AssignedTo (one admin assigned many incidents)
                entity.HasOne(i => i.AssignedTo)
                    .WithMany(u => u.AssignedIncidents)
                    .HasForeignKey(i => i.AssignedToId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<IncidentComment>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Message).IsRequired().HasMaxLength(1000);
                entity.Property(c => c.AuthorName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.AuthorRole).IsRequired().HasMaxLength(50);

                entity.HasOne(c => c.Incident)
                    .WithMany(i => i.Comments)
                    .HasForeignKey(c => c.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.Author)
                    .WithMany()
                    .HasForeignKey(c => c.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // IncidentUpdate configuration
            modelBuilder.Entity<IncidentUpdate>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Note).HasMaxLength(500);
                entity.Property(u => u.OldStatus).HasConversion<int>();
                entity.Property(u => u.NewStatus).HasConversion<int>();

                entity.HasOne(u => u.Incident)
                    .WithMany(i => i.Updates)
                    .HasForeignKey(u => u.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.UpdatedBy)
                    .WithMany(u => u.Updates)
                    .HasForeignKey(u => u.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data — one superadmin and one admin for demo
            var superAdminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var adminId = Guid.Parse("22222222-2222-2222-2222-222222222222");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = superAdminId,
                    FullName = "Super Admin",
                    Email = "superadmin@civicos.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.SuperAdmin,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Id = adminId,
                    FullName = "City Admin",
                    Email = "admin@civicos.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            ); // <-- Correctly closing User seed

            var incident1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var incident2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var incident3Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
            var incident4Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

            modelBuilder.Entity<Incident>().HasData(
                new Incident
                {
                    Id = incident1Id,
                    Title = "Large Fire at Industrial Zone",
                    Description = "Massive fire reported at the industrial area near downtown. Multiple units responding.",
                    Category = IncidentCategory.Fire,
                    Severity = IncidentSeverity.Critical,
                    Status = IncidentStatus.InProgress,
                    LocationText = "Industrial Zone, Block 5, Downtown",
                    ReportedAt = DateTime.UtcNow.AddHours(-2),
                    UpdatedAt = DateTime.UtcNow.AddHours(-1),
                    EscalationScore = 200,
                    UrgencyLevel = UrgencyLevel.Emergency,
                    DuplicateCount = 5,
                    ReportedById = superAdminId,
                    AssignedToId = adminId
                },
                new Incident
                {
                    Id = incident2Id,
                    Title = "Flooding in Residential Area",
                    Description = "Heavy rainfall causing flooding in residential streets. Several homes affected.",
                    Category = IncidentCategory.Flood,
                    Severity = IncidentSeverity.High,
                    Status = IncidentStatus.Acknowledged,
                    LocationText = "Green Valley Residential, Street 12",
                    ReportedAt = DateTime.UtcNow.AddHours(-5),
                    UpdatedAt = DateTime.UtcNow.AddHours(-4),
                    EscalationScore = 152,
                    UrgencyLevel = UrgencyLevel.Emergency,
                    DuplicateCount = 3,
                    ReportedById = superAdminId
                },
                new Incident
                {
                    Id = incident3Id,
                    Title = "Power Outage in North District",
                    Description = "Complete power outage affecting over 200 homes in the north district.",
                    Category = IncidentCategory.PowerOutage,
                    Severity = IncidentSeverity.Medium,
                    Status = IncidentStatus.Reported,
                    LocationText = "North District, Sectors 7-12",
                    ReportedAt = DateTime.UtcNow.AddHours(-1),
                    UpdatedAt = DateTime.UtcNow.AddHours(-1),
                    EscalationScore = 88,
                    UrgencyLevel = UrgencyLevel.Elevated,
                    DuplicateCount = 8,
                    ReportedById = superAdminId
                },
                new Incident
                {
                    Id = incident4Id,
                    Title = "Road Collapse on Main Highway",
                    Description = "Large pothole collapse on the main highway causing traffic disruption.",
                    Category = IncidentCategory.RoadDamage,
                    Severity = IncidentSeverity.High,
                    Status = IncidentStatus.Resolved,
                    LocationText = "Main Highway, KM 15",
                    ReportedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddHours(-3),
                    EscalationScore = 70,
                    UrgencyLevel = UrgencyLevel.Urgent,
                    DuplicateCount = 2,
                    ReportedById = superAdminId,
                    AssignedToId = adminId
                } // <-- Properly filled out and closed incident4 
            ); // <-- Correctly closing Incident seed
           
        }


    }
}
