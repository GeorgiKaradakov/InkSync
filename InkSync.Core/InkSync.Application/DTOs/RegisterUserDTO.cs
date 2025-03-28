namespace InkSync.Application.DTOs;

public class RegisterUserDTO
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public bool AgreeTermsAndConditions { get; set; } = false;
}
