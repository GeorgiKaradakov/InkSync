using InkSync.Domain.Entities;

namespace InkSync.Application.Abstraction;

public interface IInviteService
{
    public Task<string> CreateInvite(Guid InviterID, string role, string? InviteeEmail = null);
    public Task<Invite> GetInvite(Guid ID);
    public Task DeleteInvite(Invite invite);
}
