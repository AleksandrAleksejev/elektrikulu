using Elektrikulu.Models;
using Microsoft.EntityFrameworkCore;

namespace Elektrikulu.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Devices> Devices { get; set; }
        public DbSet<Usages> Usages { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
    }
}