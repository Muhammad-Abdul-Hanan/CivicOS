using CivicOS.WinForms.Models;
using Microsoft.EntityFrameworkCore;

namespace CivicOS.WinForms.LocalData
{
    public class LocalDbContext : DbContext
    {
        public DbSet<LocalIncident> Incidents { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CivicOS", "local.db");

            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LocalIncident>(entity =>
            {
                entity.HasKey(e => e.LocalId);
                entity.Property(e => e.LocalId).ValueGeneratedOnAdd();
                entity.Property(e => e.RemoteId).IsRequired();
                entity.HasIndex(e => e.RemoteId).IsUnique();
            });
        }
    }
}