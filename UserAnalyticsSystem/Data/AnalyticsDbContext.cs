using Microsoft.EntityFrameworkCore;
using UserAnalyticsSystem.Models;

namespace UserAnalyticsSystem.Data
{
    public class AnalyticsDbContext : DbContext
    {
        public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>()
                .HasIndex(e => e.Timestamp); // Add index on Timestamp
        }
    }
}
