using System.ComponentModel.DataAnnotations; 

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

        if (!string.Equals(password, confirmpassword)) return new ValidationResult("Passwords do not match");

        return ValidationResult.Success;
    }
}