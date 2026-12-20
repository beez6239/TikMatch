
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;
using WevViewServices;

namespace TikMatchAccountControllers;

[Authorize]
public class AccountController : BaseController
{
    public readonly IWebViewService _webService;
    public AccountController(IWebViewService webService) : base ()
    {
        _webService = webService;
    }

    [Route("[action]")]
    public async Task<IActionResult> Profile(CancellationToken ct)
    {
        var profiledata = await _webService.GetUserProfileViewDataAsync(CurrentUserId, ct);
        return View(profiledata);
    }

    [Route("[action]")]
    public async Task<IActionResult> TikTokAccount(CancellationToken ct)
    {

        var accountsdata = await _webService.GetUserAccountsViewDataAsync(CurrentUserId, ct);
        return View(accountsdata);
    }


    [Route("[action]")]
    public IActionResult ConnectAccount()
    {
        return ViewComponent("ConnectAccount");
    }
}