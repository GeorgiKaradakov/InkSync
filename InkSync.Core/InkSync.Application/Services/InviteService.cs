using System.Security.Cryptography;
using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class InviteService : IInviteService
{
    private readonly IInviteRepository _inviteRepo;
    private readonly IUserRepository _userRepo;
    private readonly IWhiteboardRepository _whiteboardRepo;
    private readonly INotificationRepository _notifRepo;

    public InviteService(
        IInviteRepository repo,
        IUserRepository userRepo,
        IWhiteboardRepository whiteboardRepo,
        INotificationRepository notifRepo
    )
    {
        this._inviteRepo = repo;
        this._userRepo = userRepo;
        this._whiteboardRepo = whiteboardRepo;
        this._notifRepo = notifRepo;
    }

    public async Task<string> CreateInvite(InviteDTO dto, string? inviteeEmail = null)
    {
        User? user = await _userRepo.GetUserByEmailAsync(inviteeEmail is null ? "" : inviteeEmail);
        Invite invite = new Invite(
            dto.ID,
            dto.InviterID,
            user is null ? null : user.ID,
            dto.Role,
            dto.WhiteboardID
        );

        await _inviteRepo.CreateInvite(invite);

        return CreateUrl(invite.ID);
    }

    public async Task<InviteDTO> GetInvite(Guid ID)
    {
        try
        {
            var invite = await _inviteRepo.GetInvite(ID);
            var user = await _userRepo.GetUserByIdAsync(invite.InviterID);

            if (invite is not null)
                return MapperUtil.MapToInviteDTO(invite, user is null ? null : user.Email);
            else
                return null;
        }
        catch (System.ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task DeleteInvite(InviteDTO invite)
    {
        try
        {
            await _inviteRepo.DeleteInvite(invite.ID);
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task<InviteDTO?> CheckIfInviteForUser(
        string inviterEmail,
        string? inviteeEmail = null
    )
    {
        Invite? invite;
        if (inviteeEmail is null)
            invite = await _inviteRepo.CheckIfInviteIsForUser(inviterEmail);
        else
            invite = await _inviteRepo.CheckIfInviteIsForUser(inviterEmail, inviteeEmail);

        return MapperUtil.MapToInviteDTO(invite);
    }

    public async Task<Guid?> AcceptInvite(Guid InviteID, Guid UserID)
    {
        var invite = await _inviteRepo.GetInvite(InviteID);
        if (invite is null)
            return null;

        try
        {
            await _whiteboardRepo.JoinWhiteboardAsync(invite.WhiteboardID, UserID);
            await _notifRepo.DeleteNotificationByInviteId(InviteID);
            await _inviteRepo.DeleteInvite(InviteID);

            return invite.WhiteboardID;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    public async Task<bool> DeclineInvite(Guid InviteID)
    {
        var invite = await _inviteRepo.GetInvite(InviteID);
        if (invite is null)
            return false;

        try
        {
            await _notifRepo.DeleteNotificationByInviteId(InviteID);
            await _inviteRepo.DeleteInvite(InviteID);
            return true;
        }
        catch (System.Exception)
        {
            return false;
        }
    }

    private string CreateUrl(Guid inviteID)
    {
        string url = "http://localhost:5170/InvitationPage/Index/";

        return $"{url}{inviteID.ToString()}";
    }
}
