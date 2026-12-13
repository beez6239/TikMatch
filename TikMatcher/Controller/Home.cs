
using ApplicationDbContextUser;
using ContractsRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ModelsJwtTokem;
using TikMatchBaseControllers;
using TikMatchWebDtos;

namespace TikMatchAccountControllers;

public class HomeController : BaseController
{

    private readonly IJwtTokenService _tokenService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signinManager;
    public HomeController(IJwtTokenService tokenService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signinManager)
    {
        _tokenService = tokenService;
        _userManager = userManager;
        _signinManager = signinManager;
    }

    [Route("[action]")]
    [Route("/")]
    public IActionResult Login()
    {
        return View();
    }



    [Route("[action]")]
    [HttpPost]
    public async Task<ActionResult<JwtTokenResponse?>> Login(LoginDto login, string? ReturnUrl)
    {
        if(!ModelState.IsValid) return BadRequest();

        var user = await _userManager.FindByNameAsync(login.Username);
        
        if(user is null) return Unauthorized();

        var check = await _signinManager.CheckPasswordSignInAsync(user, login.Password, true);

        if(!check.Succeeded) return Unauthorized();

        return await _tokenService.GenerateTokenAsync(user);



    }



    [Route("[action]")]
    public IActionResult Register()
    {
        return View();
    }


    [Route("[action]")]
    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if(!ModelState.IsValid) return BadRequest();

        var user = new ApplicationUser
        {
            Email = dto.Email,
            UserName = dto.Username,
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

         await _userManager.AddToRoleAsync(user, "User");
         
        return Ok();
    }


    [Route("[action]")]
    [HttpPost]
    public async Task<ActionResult<JwtTokenResponse?>> Refresh()
    {

        if (!Request.Cookies.TryGetValue("Refresh-Token", out var token)) return Unauthorized();
          
        var Isrevoked = await _tokenService.RevokeTokenAsync(token);

        if(!Isrevoked) return Unauthorized();

        var user = await _userManager.FindByIdAsync(CurrentUserId.ToString());

        if (user is null) return Unauthorized();

        var newtoken =  await _tokenService.GenerateTokenAsync(user);

        if(newtoken is null) return BadRequest("Failed to generate refresh token");
        
        return newtoken;

    }
}