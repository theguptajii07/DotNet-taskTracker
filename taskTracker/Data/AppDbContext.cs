using Microsoft.EntityFrameworkCore;
using taskTracker.Models;

namespace taskTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {}

        // DbSet Tables
        public DbSet<dataModel> TaskTracker { get; set; }
    }
}
