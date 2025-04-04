namespace InkSync.Application.DTOs;

public class RefreshTokenDTO
{
    public string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
}
