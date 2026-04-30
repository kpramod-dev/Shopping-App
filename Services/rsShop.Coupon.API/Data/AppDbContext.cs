using Microsoft.EntityFrameworkCore;
using rsShop.Coupon.API.Models; // Ensure this using is present and correct

namespace rsShop.Coupon.API.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        public DbSet<Coupon> Coupons { get; set; }
    }
}
