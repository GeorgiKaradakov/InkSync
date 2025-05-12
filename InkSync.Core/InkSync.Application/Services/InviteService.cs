using System.Security.Cryptography;
using InkSync.Application.Abstraction;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class InviteService : IInviteService
{
    private readonly IInviteRepository _inviteRepo;
    private readonly IUserRepository _userRepo;

    public InviteService(IInviteRepository repo, IUserRepository userRepo)
    {
        this._inviteRepo = repo;
        this._userRepo = userRepo;
    }

    public async Task<string> CreateInvite(Guid InviterID, string role, string? InviteeEmail)
    {
        User? user = await _userRepo.GetUserByEmailAsync(InviteeEmail);
        Invite invite = new Invite(InviterID, user is null ? null : user.ID, role);

        await _inviteRepo.CreateInvite(invite);

        return CreateUrl(invite.ID);
    }

    public async Task<Invite> GetInvite(Guid ID)
    {
        try
        {
            var invite = await _inviteRepo.GetInvite(ID);
            if (invite is not null)
                return invite;
            else
                return null;
        }
        catch (System.ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task DeleteInvite(Invite invite)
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

    private string CreateUrl(Guid inviteID)
    {
        string url = "http://localhost:5170/InvitationPage/Index/";

        return $"{url}{inviteID.ToString()}";
    }
}
