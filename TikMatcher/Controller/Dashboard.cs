
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;
using TikMatchWebDtos;

namespace TikMatchAccountControllers;

[Authorize]
public class DashBoardController : BaseController
{
    public DashBoardController()
    {
         
    }

    [Route("[action]")]

    public IActionResult DashBoard()
    {
        return View();
    }



    

}