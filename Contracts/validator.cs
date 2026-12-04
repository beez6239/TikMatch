namespace TikMatch.Validators;

public interface IProfileValidator
{
    Task<bool> ValidateProfileLocationAsync(List<string> allowedLocations, string currentlocation);

    Task<bool> ValidateProfileAgeAsync(int minimumAge); 

    Task<bool> ValidateUsernameChangeHistoryAsync(int minimumMonthsSinceLastChange);

    Task<bool> ValidateFollowingToFollowerRatioAsync(int maximumFollowingToFollowerRatio);
}