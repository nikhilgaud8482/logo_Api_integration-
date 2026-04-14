using Microsoft.EntityFrameworkCore;
using LogoIntegrationAPI.Models;

namespace LogoIntegrationAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Logo> Logos { get; set; }
    }
}