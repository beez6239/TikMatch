
using TikMatch.Validators;

namespace ProfileValidators;

public class ProfileValidator : IProfileValidator
{
    private readonly IHttpClientFactory _clientFactory;
    public ProfileValidator(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;  
    }

    public Task<bool> ValidateFollowingToFollowerRatioAsync(int maximumFollowingToFollowerRatio)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ValidateProfileAgeAsync(int minimumAge)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ValidateProfileLocationAsync(List<string> allowedLocations, string currentlocation)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ValidateUsernameChangeHistoryAsync(int minimumMonthsSinceLastChange)
    {
        throw new NotImplementedException();
    }
}