using Microsoft.EntityFrameworkCore;
using TankManagementAPI.Models;

namespace TankManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tank> Tanks { get; set; }
    }
}