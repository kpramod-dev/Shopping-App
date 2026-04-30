using rsShop.EmailAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace rsShop.EmailAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<EmailLogger> EmailLoggers { get; set; }


    }
}
