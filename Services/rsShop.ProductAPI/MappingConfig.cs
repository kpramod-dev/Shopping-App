using AutoMapper;
using rsShop.ProductAPI.Models;
using rsShop.ProductAPI.Models.Dto;

namespace rsShop.ProductAPI
{
    public static class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<ProductDto, Product>().ReverseMap();
            });
            return mappingConfig;
        }
    }
}
