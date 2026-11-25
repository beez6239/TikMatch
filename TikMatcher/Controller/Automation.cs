using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;

namespace TikMatchAutomationControllers;

public class AutomationController : BaseController
{
    [Route("[action]")]
    public IActionResult Automation()
    {
        return View();
    }
}