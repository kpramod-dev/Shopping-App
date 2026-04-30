using AutoMapper;
using rsShop.CouponAPI.Models;
using rsShop.CouponAPI.DTOs;

namespace rsShop.CouponAPI
{
    public class MappingConfig
    {
        public MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Coupon, CouponDto>();
                config.CreateMap<CouponDto, Coupon>();
            });
            return mappingConfig;
        }
    }
}
