
using ModelsJwtTokem;
using TikMatchEnums;
using TikMatchWebDtos;
using TikTokDbModels;

namespace ContractsRepository;

public interface ITikTokAccountRepo
{
    public Task<bool> AddTikTokAccount(TikTokAccount account);

    public Task<bool> UpdateTikTokAccount(object account, Guid AccountId);

    public Task<object> GetTikTokAccount(Guid AccountId);

    public Task<bool> DeleteTikTokAccount(Guid AccountId);

}

public interface IDeferredSearchRepo
{
    public Task<bool> AddDeferredSearch(TikTokAccountRequest account);

    public Task<bool> UpdateDeferredSearch(object searchitem, Guid AccountId);

    public Task<DeferredSearch> GetDeferredSearches(Guid AccountId);

    public Task<bool> DeleteDeferredSearches(Guid SearchId);

}


public interface IAutomationUsageRepo
{
    public Task<bool> AddDAutomationUsage(Guid UserId, object AutomationUsage);

    public Task<bool> UpdateAutomationUsage(Guid UserId, object AutomationUsage);

    public Task<AutomationUsage> GetAutomationUsage(Guid UserId);

    public Task<bool> DeleteAutomationUsage(Guid UserId);

}



public interface IPlanLimitRepo
{
    public Task<bool> AddPlanLimit(Guid UserId, object Plan);

    public Task<bool> UpdatePlanLimit(object PlanLimit, Tier Plan);

    public Task<object> GetPlanLimit(Tier Plan);

    public Task<bool> DeletePlanLimit(Tier Plan);

}


public interface ISubscriptionepo
{
    public Task<bool> AddSubscription(Guid UserId, object Subscription);

    public Task<bool> UpdateSubscription(Guid UserId, object Subscription);

    public Task<object> GetSubscription(Guid UserId);

    public Task<bool> DeleteSubscription(Guid UserId);

}


public interface IUserLimitOverrideRepo
{
    public Task<bool> UserLimitOverride(Guid UserId, object Subscription);

    public Task<bool> UpdateUserLimitOverride(Guid UserId, object Subscription);

    public Task<object> GetUserLimitOverride(Guid UserId);

    public Task<bool> DeleteUserLimitOverride(Guid UserId);
}




public interface IRefreshTokenRepo
{
    public Task<bool> AddRefreshTokenAsync(RefreshToken token);
    public Task<bool> DeleteRefreshTokenAsync(string Token);
    public Task<bool> UpdateRefreshTokenAsync(RefreshToken Token);
    public Task<RefreshToken?> GetRefreshTokenAsync(string Token);
    public Task<bool> RevokeTokenAsync(string Token);

}



public interface IDataBaseExecution
{
    public Task<T> ExecuteTransactionAsync<T>(Func<Task<T>> function);

}
