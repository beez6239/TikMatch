using System.ComponentModel.DataAnnotations;
using Datalayer;
using Microsoft.EntityFrameworkCore;

namespace TikMatcher.CustomValidators;

public class ConfirmPasswordValidator : ValidationAttribute
{
    private string Password { get; set; }
    public ConfirmPasswordValidator(string password)
    {
        Password = password;
    }
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        //get password 
        var property = validationContext.ObjectType.GetProperty(Password);
        string? password = (string?)property?.GetValue(validationContext.ObjectInstance);
        if (string.IsNullOrEmpty(password)) return new ValidationResult("Password field can't be empty");

        string? confirmpassword = (string?)value;
        
        if (string.IsNullOrEmpty(confirmpassword)) return new ValidationResult("ConfirmPassword field can't be empty");

        if (!string.Equals(password, confirmpassword)) return new ValidationResult("PASSWORD_NOTMATCH");

        return ValidationResult.Success;
    }

}


public class EmailValidator : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        string email = value?.ToString()?.Trim() ?? string.Empty;
        if(validationContext.GetRequiredService<ApplicationDbContext>() is ApplicationDbContext dbContext)
        {
            var IsFound = dbContext.Users.Where(x => string.Equals(x.Email, email, StringComparison.OrdinalIgnoreCase));

            if(IsFound is not null) return new ValidationResult("EMAIL_TAKEN");
        }

        return ValidationResult.Success;
    }
}



public class UsernameValidator : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        string username = value?.ToString()?.Trim() ?? string.Empty;

        if(validationContext.GetRequiredService<ApplicationDbContext>() is ApplicationDbContext dbContext)
        {
            var IsFound = dbContext.Users.Where(x => string.Equals(x.UserName, username, StringComparison.OrdinalIgnoreCase));

            if(IsFound is not null) return new ValidationResult("USERNAME_TAKEN");
        }

        return ValidationResult.Success;
    }
}
