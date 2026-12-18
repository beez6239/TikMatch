
using System.ComponentModel.DataAnnotations;
using TikMatcher.CustomValidators;

namespace TikMatchWebDtos;

public class TikTokAccountRequest
{
    public string UserId { get; set; } = string.Empty;
    public string TikTokUsername { get; set; } = string.Empty;
}



public class TikTokAccountResponse
{
    public string UserId { get; set; } = string.Empty;
    public string TikTokUsername { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string LastCheckedAt { get; set; } = string.Empty;
    public long DiscoveredAccounts { get; set; }
    public long DeferredSearch { get; set; }

}


public class LoginDto
{

    [Required(ErrorMessage = "USERNAME_REQUIRED")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "PASSWORD_REQUIRED")]
    public string Password { get; set; } = string.Empty;

}



public class RegisterDto
{

    [Required(ErrorMessage = "EMAIL_REQUIRED")]

    [EmailValidator]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "USERNAME_REQUIRED")]
    [UsernameValidator]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "PASSWORD_REQUIRED")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "CONFIRMPASSWORD_REQUIRED")]

    [ConfirmPasswordValidator("Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    
}

