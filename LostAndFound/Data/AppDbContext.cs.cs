using LostAndFound.Models;
using Microsoft.EntityFrameworkCore;


namespace LostAndFound.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<LostItem> LostItems { get; set; }

        public DbSet <Category> Categories { get; set; }

        public DbSet<Location> Locations { get; set; }

        public DbSet<StatusHistory> StatusHistories { get; set; }

    }
}
