
using System.Security.Claims;
using ApplicationDbContextUser;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TikMatchBaseControllers;

public class BaseController : Controller, IActionFilter
{
    protected Guid CurrentUserId = Guid.Empty;
    public BaseController()
    {

    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // if (!context.ModelState.IsValid)
        // {
        //     context.Result = new BadRequestObjectResult(context.ModelState);
        // }
        if (Guid.TryParse(HttpContext.User.FindFirstValue("UserIdentifier"), out var Id))

            CurrentUserId = Id;
    }






}