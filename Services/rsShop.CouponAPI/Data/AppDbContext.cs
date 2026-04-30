using Microsoft.EntityFrameworkCore;
using rsShop.CouponAPI.Models;

namespace rsShop.CouponAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Coupon> Coupons { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>().HasData(
                new Coupon { CouponId = 1, CouponCode = "SAVE10", DiscountAmount = 10, MinAmount = 20 },
                new Coupon { CouponId = 2, CouponCode = "SAVE20", DiscountAmount = 20, MinAmount = 40 },
                new Coupon { CouponId = 3, CouponCode = "SAVE30", DiscountAmount = 30, MinAmount = 60 }
            );
        }
    }
}
