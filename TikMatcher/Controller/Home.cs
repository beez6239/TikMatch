
using ApplicationDbContextUser;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ModelsJwtTokem;
using TikMatchBaseControllers;
using TikMatchWebDtos;
using TikMatcher.WebHelpers;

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
    public async Task<ActionResult<string?>> Login([FromBody]LoginDto login, string? ReturnUrl)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.SelectMany(x => x.Value?.Errors ?? []).Select(x => x.ErrorMessage).ToList();

            return BadRequest(errors);
        }

        var user = await _userManager.FindByNameAsync(login.Username);

        if (user is null) return Unauthorized("UNAUTHORIZED");

        var check = await _signinManager.CheckPasswordSignInAsync(user, login.Password, true);

        if (check.IsNotAllowed) return StatusCode(StatusCodes.Status403Forbidden);

        if (check.IsLockedOut) return StatusCode(StatusCodes.Status403Forbidden);

        if (!check.Succeeded) return Unauthorized("UNAUTHORIZED");

        var tokenresponse = await _tokenService.GenerateTokenAsync(user);

        Response.Cookies.Append("accessToken", tokenresponse?.AccessToken ?? "", WebHelpers.GetAccessCookieOptions());

        Response.Cookies.Append("refreshToken", tokenresponse?.RefreshToken ?? "", WebHelpers.GetRefreshCookieOptions(tokenresponse?.ExpiresAt ?? DateTime.UtcNow.AddDays(7)));

        return Url.Action("Dashboard", "DashBoard");

    }



    [Route("[action]")]
    public IActionResult Register()
    {
        return View();
    }


    [Route("[action]")]
    [HttpPost]
    public async Task<ActionResult<string?>> Register([FromBody]RegisterDto dto)
    {
        if(!ModelState.IsValid)
        {
            var errors = ModelState.SelectMany(x => x.Value?.Errors ?? []).Select(x => x.ErrorMessage).ToList();

            return BadRequest(errors);
        }

        var user = new ApplicationUser
        {
            Email = dto.Email,
            UserName = dto.Username,

        };
        
        var result = await _userManager.CreateAsync(user, dto.Password);
        
        if (!result.Succeeded) return BadRequest(result.Errors.Select(x => x.Description).ToList());

        await _userManager.AddToRoleAsync(user, "Creator");
         
        return Url.Action("Login");

    }


    [Route("[action]")]
    [HttpPost]
    public async Task<ActionResult> Refresh()
    {

        if (!Request.Cookies.TryGetValue("refreshToken", out var token)) return Unauthorized();

        var Isrevoked = await _tokenService.RevokeTokenAsync(token, CurrentUserId);

        if (!Isrevoked) return Unauthorized();

        var user = await _userManager.FindByIdAsync(CurrentUserId.ToString());

        if (user is null) return Unauthorized();

        var newtoken = await _tokenService.GenerateTokenAsync(user);

        if (newtoken is null) return BadRequest("Failed to generate refresh token");

        Response.Cookies.Append("accessToken", newtoken?.AccessToken ?? "", WebHelpers.GetAccessCookieOptions());


        Response.Cookies.Append("refreshToken", newtoken?.RefreshToken ?? "", WebHelpers.GetRefreshCookieOptions(newtoken?.ExpiresAt ?? DateTime.UtcNow.AddDays(7)));

        return Ok();

    }
}