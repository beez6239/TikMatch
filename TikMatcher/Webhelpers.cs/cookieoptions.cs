


namespace TikMatcher.WebHelpers;

public static class WebHelpers
{
    public static CookieOptions GetRefreshCookieOptions(DateTime ExpireAt)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Expires = ExpireAt,
            SameSite = SameSiteMode.Strict,
            Secure = true,
            Path = "/"
        };
    }


    public static CookieOptions GetAccessCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Expires = DateTime.UtcNow.AddDays(7),
            SameSite = SameSiteMode.Strict,
            Secure = true,
            Path = "/"
        };
    }
}