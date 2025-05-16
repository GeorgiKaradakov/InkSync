using System.ComponentModel.DataAnnotations;

namespace InkSync.Application.DTOs;

public class RegisterUserDTO
{
    [Required(ErrorMessage = "This field is required!")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "This field is required!")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "This field is required!")]
    [EmailAddress(ErrorMessage = "Provide a valid email!")]
    public string Email { get; set; }

    [Required(ErrorMessage = "This field is required!")]
    [RegularExpression(
        @"^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$",
        ErrorMessage = "Password must be 8+ chars with 1 uppercase, 1 digit, and 1 symbol."
    )]
    public string Password { get; set; }

    [Required(ErrorMessage = "This field is required!")]
    [Compare("Password", ErrorMessage = "Passwords does not match!")]
    public string RepeatPassword { get; set; }

    [Required]
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms")]
    public bool AgreeTermsAndConditions { get; set; }

    public string ReturnUrl { get; set; } = "/";
}
