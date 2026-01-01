using Homesteader.Models;
using Microsoft.EntityFrameworkCore;

namespace Homesteader.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Crop> Crops { get; set; }
        public DbSet<Fertilizer> Fertilizers { get; set; }

    }
}
