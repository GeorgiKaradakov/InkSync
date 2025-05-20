namespace InkSync.Application.DTOs;

public class NotificationDTO
{
    public Guid ID { get; set; }
    public Guid ReceiverID { get; set; }

    public string Message { get; set; }
    public DateTime SendAt { get; set; }
    public bool IsRead { get; set; }

    public bool IsInvite { get; set; }
    public Guid? InviteID { get; set; }
}
