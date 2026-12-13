
using Microsoft.AspNetCore.Mvc;
using TikMatchBaseControllers;
using TikMatchWebDtos;

namespace TikMatchAccountControllers;

public class DashBoardController : BaseController
{
    public DashBoardController()
    {

    }

    [Route("[action]")]

    public IActionResult Home()
    {
        return View();
    }



    

}