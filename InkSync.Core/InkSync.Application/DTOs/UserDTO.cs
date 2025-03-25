namespace InkSync.Application.DTOs;

public class UserDTO
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string RepeatedPassword { get; set; } = "";
    public bool AgreeTermsAndConditions { get; set; } = false;
    public bool RememberMe { get; set; } = false;
    public string? Role { get; set; }
}
