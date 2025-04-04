namespace InkSync.Domain.Entities;

public class UserTokens
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; } // Always store
    public User? User { get; set; } = null!;

    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; set; }
    public string? DeviceInfo { get; set; }
    public string? IpAddress { get; set; }

    public UserTokens(Guid userId, string token, DateTime expiry)
    {
        this.Id = Guid.NewGuid();
        this.UserId = userId;
        this.Token = token;
        this.ExpiresAt = expiry;
        this.IsRevoked = false;
    }

    public UserTokens(Guid id, Guid userId, string token, DateTime expiry)
    {
        this.Id = id;
        this.UserId = userId;
        this.Token = token;
        this.ExpiresAt = expiry;
        this.IsRevoked = false;
    }

    public UserTokens(
        Guid id,
        Guid userId,
        string token,
        DateTime expiry,
        bool isRevoked,
        DateTime? revokedAt,
        string? deviceInfo,
        string? ipAddress
    )
    {
        this.Id = id;
        this.UserId = userId;
        this.Token = token;
        this.ExpiresAt = expiry;
        this.IsRevoked = isRevoked;
        this.RevokedAt = revokedAt;
        this.DeviceInfo = deviceInfo;
        this.IpAddress = ipAddress;
    }
}
