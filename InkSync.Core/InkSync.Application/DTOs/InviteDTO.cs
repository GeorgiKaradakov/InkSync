namespace InkSync.Application.DTOs;

public class InviteDTO
{
    public Guid ID { get; set; }
    public Guid WhiteboardID { get; set; }
    public Guid InviterID { get; set; }
    public Guid? InviteeID { get; set; }
    public string? InviterEmail { get; set; }
    public string Role { get; set; }
}
