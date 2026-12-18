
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
    public async Task<IActionResult> Profile()
    {
        var userdata = await _webService.GetUserProfileViewData(CurrentUserId);
        return View(userdata);
    }

    [Route("[action]")]
    public IActionResult TikTokAccount()
    {
        return View();
    }


    [Route("[action]")]
    public IActionResult ConnectAccount()
    {
        return ViewComponent("ConnectAccount");
    }
}