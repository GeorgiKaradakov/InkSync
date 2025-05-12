using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IInviteRepository
{
    Task CreateInvite(Invite invite);
    Task<Invite?> GetInvite(Guid ID);
    Task<Invite?> GetInvite(string InviterEmail, string InviteeEmail);
    Task<Invite?> CheckIfInviteIsForUser(string InviterEmail);
    Task<Invite?> CheckIfInviteIsForUser(string InviterEmail, string InviteeEmail);
    Task DeleteInvite(Guid ID);
}
