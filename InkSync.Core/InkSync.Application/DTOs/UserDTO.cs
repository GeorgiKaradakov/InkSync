namespace InkSync.Application.DTOs;

public class UserDTO
{
    public Guid ID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public DateTime? BirthDay { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? Role { get; set; }
}
