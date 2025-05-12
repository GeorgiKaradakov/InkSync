namespace InkSync.Domain.Entities;

public class Invite
{
    public Guid ID { get; private set; }

    public Guid InviterID { get; private set; }
    public User? Inviter { get; private set; }

    public Guid? InviteeID { get; private set; }
    public User? Invitee { get; private set; }

    public string Role { get; private set; }

    public Invite(Guid ID, Guid inviterID, Guid? inviteeID, string role)
    {
        this.ID = ID;
        this.InviterID = inviterID;
        this.InviteeID = inviteeID;
        this.Role = role;
    }

    public Invite(Guid ID, User? inviter, User? invitee, string role)
    {
        this.ID = ID;
        this.Inviter = inviter;
        this.Invitee = invitee;
        this.Role = role;
    }

    public Invite(Guid inviterID, Guid? inviteeID, string role)
    {
        this.ID = Guid.NewGuid();
        this.InviterID = inviterID;
        this.InviteeID = inviteeID;
        this.Role = role;
    }
}
