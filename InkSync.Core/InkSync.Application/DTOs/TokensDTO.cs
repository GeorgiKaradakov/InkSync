namespace InkSync.Application.DTOs;

public class TokensDTO
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
}
