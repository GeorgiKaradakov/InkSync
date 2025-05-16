using System.ComponentModel.DataAnnotations;

namespace InkSync.Application.DTOs;

public class LoginUserDTO
{
    [Required(ErrorMessage = "This field is required!")]
    [EmailAddress(ErrorMessage = "Provide a valid email!")]
    public string Email { get; set; }

    [Required(ErrorMessage = "This field is required!")]
    public string Password { get; set; }

    public bool RememberMe { get; set; } = false;

    public string ReturnUrl { get; set; } = "/";
}
