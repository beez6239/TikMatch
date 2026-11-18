
using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;

namespace TikMatchAccountControllers;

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
    [Route("/")]
    public IActionResult TikTokAccount()
    {
        return View();
    }


    [Route("[action]")]
    public IActionResult ConnectAccount(string UserId)
    {
        return ViewComponent("ConnectAccount");
    }
}