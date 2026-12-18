using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;

namespace TikMatchAutomationControllers;


[Authorize]
public class AutomationController : BaseController
{
    [Route("[action]")]
    public IActionResult Automation()
    {
        return View();
    }
}