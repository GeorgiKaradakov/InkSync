namespace InkSync.Application.DTOs;

public class WhiteboardDTO
{
    public Guid UserID { get; set; }
    public Guid WhiteboardID { get; set; }
    public string Name { get; set; }
    public string? ImageURL { get; set; }
    public bool IsTrashed { get; set; }
}
