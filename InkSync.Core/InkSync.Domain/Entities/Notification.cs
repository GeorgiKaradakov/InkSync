public class Notification
{
    public Guid ID { get; private set; }
    public Guid ReceiverID { get; private set; }

    public string Message { get; private set; }
    public DateTime SendAt { get; private set; }
    public bool IsRead { get; private set; }

    public bool IsInvite { get; private set; }
    public Guid? InviteID { get; private set; }

    public Notification(
        Guid ReceiverID,
        string Message,
        DateTime SendAt,
        bool IsInvite,
        Guid? InviteID
    )
    {
        this.ID = Guid.NewGuid();
        this.ReceiverID = ReceiverID;
        this.Message = Message;
        this.SendAt = SendAt;
        this.IsRead = false;

        this.IsInvite = IsInvite;
        this.InviteID = this.IsInvite ? InviteID : null;
    }

    public Notification(
        Guid ID,
        Guid ReceiverID,
        string Message,
        DateTime SendAt,
        bool IsRead,
        bool IsInvite,
        Guid? InviteID
    )
    {
        this.ID = ID;
        this.ReceiverID = ReceiverID;
        this.Message = Message;
        this.SendAt = SendAt;
        this.IsRead = IsRead;

        this.IsInvite = IsInvite;
        this.InviteID = this.IsInvite ? InviteID : null;
    }
}
