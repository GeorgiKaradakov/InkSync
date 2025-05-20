using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace InkSync.Infrastructure.Hubs;

public class JwtIDProvider : IUserIdProvider
{
    public string GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirst(ClaimTypes.NameIdentifier)!.Value;
    }
}
