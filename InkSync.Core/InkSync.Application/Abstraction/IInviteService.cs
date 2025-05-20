using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Abstraction;

public interface IInviteService
{
    public Task<string> CreateInvite(InviteDTO dto, string? InviteeEmail = null);
    public Task<InviteDTO?> CheckIfInviteForUser(string inviterEmail, string? inviteeEmail = null);
    public Task<InviteDTO> GetInvite(Guid ID);
    public Task DeleteInvite(InviteDTO invite);

    public Task<Guid?> AcceptInvite(Guid InviteID, Guid UserID);
    public Task<bool> DeclineInvite(Guid InviteID);
}
