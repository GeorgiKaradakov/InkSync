namespace InkSync.Application.DTOs;

public class UserTokensDTO
{
    public string Token { get; set; } = null!;
    public Guid UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public string? DeviceInfo { get; set; }
}
