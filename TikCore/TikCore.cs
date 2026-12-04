
using Microsoft.Playwright;
using TikContracts;
using TikCoreModels;
using ContractsTeleCommunicators;
using ContractsTasksRunner;
using TikCoreRandomize;
namespace TikCores;

public class TikCore : ITikCore
{
    private readonly string TikTokUrl = "https://www.tiktok.com/";

    public TikCore()
    {
       
    }

    public Task<bool> TikSessionLogout(object page, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> FollowFriend(object Page, string Username, CancellationToken ct)
    {
         ArgumentNullException.ThrowIfNull(Page);

        if (string.IsNullOrWhiteSpace(Username)) throw new ArgumentNullException(nameof(Username));

        if (Page is not IPage page) throw new InvalidOperationException("Page not type of IPage object... ");

        var newtab = await page.Context.NewPageAsync();
        try
        {
            await newtab.GotoAsync($"{TikTokUrl}@{Username}", new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });

            await Randomize.ScrollPageRandomizer(newtab, ct);

            var Followingbtn = newtab.GetByTestId("tux-web-text").Filter(new LocatorFilterOptions() { HasTextString = "Following" });

            if (await Followingbtn.IsVisibleAsync())
                throw new InvalidOperationException("Account followed");

            var followbtn = newtab.GetByTestId("tux-web-text").Filter(new LocatorFilterOptions() { HasTextString = "Follow" });

            if (await followbtn.IsVisibleAsync())
                await followbtn.ClickAsync();

            return true;
        }
        catch(Exception)
        {
            throw;
        }
        finally
        {
            await newtab.CloseAsync();
        }
    }

    public async Task<bool> VerifyFollow(object Page, string Username, CancellationToken ct)
    {

        ArgumentNullException.ThrowIfNull(Page);

        if (string.IsNullOrWhiteSpace(Username)) throw new ArgumentNullException(nameof(Username));

        if (Page is not IPage page) throw new InvalidOperationException("Page not type of IPage object... ");

        var newtab = await page.Context.NewPageAsync();

        try
        {
            await newtab.GotoAsync($"{TikTokUrl}@{Username}", new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });

            var followbtn = page.GetByTestId("tux-web-text").Filter(new LocatorFilterOptions() { HasTextString = "Follow" });

            if(await followbtn.IsVisibleAsync())
            {
                return false;
            }
            return true;
        }
        catch(Exception)
        {
            throw;
        }
        finally
        {
            await newtab.CloseAsync();
        }
    }

    public async Task<bool> UnFollowFriend(object page , string Username, CancellationToken ct)
    {
       return false; 
    }

    // public Task<bool> SendMessage(string Username, CancellationToken ct)
    // {
    //     throw new NotImplementedException();
    // }

    public async Task<string> VerifyLogin(object Page, CancellationToken ct)
    {


        ArgumentNullException.ThrowIfNull(Page);

        if (Page is not IPage page) throw new InvalidOperationException("Page not type of IPage object... ");

        var newtab = await page.Context.NewPageAsync();
        try
        {
            await page.GotoAsync(TikTokUrl, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });

            await Randomize.ScrollPageRandomizer(newtab, ct);

            var profilebtn = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Profile" });

            if (!await profilebtn.IsVisibleAsync())
                return string.Empty;

            await profilebtn.ClickAsync();
            await page.WaitForLoadStateAsync();

            string currentUrl = page.Url;

            int index = currentUrl.IndexOf('@');

            if(index < 0) return string.Empty;

            var username = currentUrl[(index - 1) ..];

            return username;
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            await newtab.CloseAsync();
        }
    }

        
}