using Microsoft.AspNetCore.Mvc;

namespace TikMatchConnectAccountViewComponents;

public class ConnectAccount : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View("connectAccount.cshtml");
    }
}