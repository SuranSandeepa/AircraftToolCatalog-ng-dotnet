using AeroTool_API.Entity;
using Microsoft.EntityFrameworkCore;

namespace AeroTool_API.Data
{
    //Inherit from DbContext
    public class AppDbContext : DbContext
    {
        // Constructor to pass options to the base class
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // 1. Core Inventory
        public DbSet<Tool> Tools { get; set; } = null!;

        // 2. Admin Security
        public DbSet<AdminUser> AdminUsers { get; set; } = null!;
    }
}