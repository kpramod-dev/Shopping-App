using rsShop.ShoppingCartAPI.Models.Dto;

namespace rsShop.ShoppingCartAPI.Service.IService
{
    public interface ICouponService
    {
        Task<CouponDto> GetCoupon(string couponCode);
    }
}
