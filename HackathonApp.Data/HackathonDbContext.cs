using Microsoft.EntityFrameworkCore;
using HackathonApp.Data.Entities;

namespace HackathonApp.Data
{
    public class HackathonDbContext : DbContext
    {
        public HackathonDbContext(DbContextOptions<HackathonDbContext> options)
            : base(options) { }

        public DbSet<Project> Projects => Set<Project>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TeamName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ProjectName).IsRequired().HasMaxLength(120);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.EventDate).HasColumnType("date");
                entity.Property(e => e.Score).HasColumnType("decimal(5,2)");
                entity.Property(e => e.Members).IsRequired();
                entity.Property(e => e.Captain).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.TeamName);
            });
        }
    }
}
