using rsShop.ShoppingCartAPI.Models.Dto;

namespace rsShop.ShoppingCartAPI.Service.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
