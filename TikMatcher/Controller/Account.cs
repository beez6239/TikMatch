
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;

namespace TikMatchAccountControllers;

[Authorize]
public class AccountController : BaseController
{
    public AccountController() : base ()
    {

    }

    [Route("[action]")]
    public IActionResult Profile()
    {
        return View();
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