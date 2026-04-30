using rsShop.EmailAPI.Message;
using rsShop.EmailAPI.Models.Dto;

namespace rsShop.EmailAPI.Services
{
    public interface IEmailService
    {
        Task EmailCartAndLog(CartDto cartDto);
        Task RegisterUserEmailAndLog(string email);
        Task LogOrderPlaced(RewardsMessage rewardsDto);
    }
}
