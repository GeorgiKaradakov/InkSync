namespace InkSync.Domain.Entities;

public class UserTokens
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; } // Always store
    public User? User { get; private set; } = null!;

    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? DeviceInfo { get; private set; }
    public string? IpAddress { get; private set; }
}
