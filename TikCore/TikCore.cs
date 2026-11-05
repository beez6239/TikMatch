
using Microsoft.Playwright;
using TikContracts;
using TikBrowserStarter;
using TikCoreModels;
using Utilities;
using ContractsTeleCommunicators;
using ContractsTasksRunner;
namespace TikCores;

public class TikCore : ITikCore
{
    private IPage? _page;
    private readonly ITeleCommunicator _telecommunicator;

     private readonly ITaskRunner _taskRunner;

    public TikCore(ITeleCommunicator telecommunicator, ITaskRunner taskRunner)
    {
        _telecommunicator = telecommunicator;
        _taskRunner = taskRunner;
    }
    public async Task InitPage()
    {
        _page = await BrowserStarter.StartBrowser();
    }
    public async Task<bool> TikSessionLogin(TikLogin tiklogin, string Url, CancellationToken ct)
    {
        try
        {

            if (_page == null) throw new Exception("Page not initialized");

            ArgumentNullException.ThrowIfNull(tiklogin);
            ArgumentException.ThrowIfNullOrEmpty(Url);

            await _page.GotoAsync(Url);
            await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded, new PageWaitForLoadStateOptions { Timeout = 60000 });

            var allowcookie = _page.GetByRole(AriaRole.Button, new() { Name = "Allow all" });
            await allowcookie.WaitForAsync(new() { State = WaitForSelectorState.Visible , Timeout = 60000});
            await allowcookie.ClickAsync();

            var loginButton = _page.Locator("#header-login-button:visible").First;
            await loginButton.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await loginButton.ClickAsync();


            var modal = _page.GetByRole(AriaRole.Dialog).Locator("#loginContainer");

            await modal.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            var isvisible = await modal.IsVisibleAsync();

            if (!isvisible) throw new Exception("Failed to display modal");

            var emailphone = modal.GetByRole(AriaRole.Link, new() { Name = "Use phone or email" });
            await emailphone.ClickAsync();

            var loginmodal = _page.GetByRole(AriaRole.Dialog);
            await loginmodal.WaitForAsync(new() { State = WaitForSelectorState.Visible });

            var loginmodalvisible = await loginmodal.IsVisibleAsync();
            if (!loginmodalvisible) throw new Exception("Login modal failed to display");

            var usernameoremailbtn = loginmodal.GetByRole(AriaRole.Button, new() { Name = "Username or email" });
            await usernameoremailbtn.ClickAsync();

            await Task.Delay(1000, ct);

            var isdetailscorrect = await InsertLoginDetails(tiklogin.Username, tiklogin.Password, loginmodal);
            if (!isdetailscorrect) return false;

            var twostepmodal = _page.GetByRole(AriaRole.Dialog).Locator("#idv-modal-container");

            await twostepmodal.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Visible });

            if (!await twostepmodal.IsVisibleAsync()) throw new Exception("Continue modal failed to display");

            await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded, new PageWaitForLoadStateOptions { Timeout = 60 });

            var verifybtn = twostepmodal.GetByText("Email", new() { Exact = true }).Locator("xpath=../..");

            try
            {
                await verifybtn.WaitForAsync(new() { State = WaitForSelectorState.Visible});
            }
            catch (Exception ex)
            {
                throw new Exception("Can't find two step button", ex);
            }

            await verifybtn.ClickAsync();

            var message = Utility.TeleTwoStepCodeRequestMessage(tiklogin.Username, "Tiktok");

            var IsRequested = await _telecommunicator.SendMessageToTele(message);
            if (!IsRequested) throw new Exception("Failed to request two step code");

            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            using var combinedcts = CancellationTokenSource.CreateLinkedTokenSource(ct, cts.Token);
            var delay = TimeSpan.FromSeconds(30);


            var loggedIn = await _taskRunner.RunTaskWithRetry(async () =>
            {
                var code = await _telecommunicator.RetrieveTeleMessages(tiklogin.Username) ?? throw new NullReferenceException("Two step code is null"); 

                return await InsertTwoStepCode(code, twostepmodal);

            }, delay, combinedcts.Token);
            
          return loggedIn;

        }
        catch (Exception)
        {
            throw;
        }
    }

    protected virtual async Task<bool> InsertLoginDetails(string username, string password, ILocator? locator)
    {
        if (_page == null) throw new Exception("Page not initialized");
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) throw new Exception("Username or Password is Invalid");

        if (locator is null) throw new NullReferenceException("Login modal locator is null/not found");
        await locator.GetByPlaceholder("Username or email").ClearAsync();
        await locator.GetByPlaceholder("Username or email").FillAsync(username);

        await locator.GetByPlaceholder("Password").ClearAsync();
        await locator.GetByPlaceholder("Password").FillAsync(password);

        var continuebtn = locator.GetByRole(AriaRole.Button, new() { Name = "Continue" });
        await continuebtn.ClickAsync();

        var continuemodal = _page.GetByRole(AriaRole.Dialog);
        await continuemodal.WaitForAsync(new() { State = WaitForSelectorState.Visible });

        return await continuemodal.IsVisibleAsync();

    }


    protected virtual async Task<bool> InsertTwoStepCode(string code, ILocator? locator)
    {
        if (_page == null) throw new Exception("Page not initialized");

        if (locator is null) throw new NullReferenceException("Two step modal locator is null/not found");

        await locator.GetByPlaceholder("Enter 6-digit code").ClearAsync();

        await locator.GetByPlaceholder("Enter 6-digit code").FillAsync(code);

        var nextbtn = locator.GetByRole(AriaRole.Button, new () { Name = "Next"});

        await nextbtn.ClickAsync();

        await _page.WaitForLoadStateAsync( LoadState.DOMContentLoaded);

        var failedattempt = locator.GetByText("Verification code is expired or incorrect. Try again.", new () { Exact = true});

        if(await failedattempt.IsVisibleAsync()) throw new Exception("Failed to sign in... try again");

        return true;

    }

    public Task<bool> TikSessionLogout(TikLogin tiklogin, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> FollowFriend(string Username, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UnFollowFriend(string Username, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SendMessage(string Username, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task<string> GetSession()
    {
        if (_page == null) throw new NullReferenceException("No session found");

        return await _page.Context.StorageStateAsync();

    }
}