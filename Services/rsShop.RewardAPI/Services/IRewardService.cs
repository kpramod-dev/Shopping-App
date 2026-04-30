using rsShop.RewardAPI.Message;

namespace rsShop.RewardAPI.Services
{
    public interface IRewardService
    {
        Task UpdateRewards(RewardsMessage rewardsMessage);
    }
}
