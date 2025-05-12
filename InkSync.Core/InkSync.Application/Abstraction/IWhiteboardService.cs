using InkSync.Application.DTOs;

namespace InkSync.Application.Abstraction;

public interface IWhiteboardService
{
    Task<WhiteboardDTO> CreateWhiteboard(Guid userID, string name);
    Task<List<WhiteboardDTO>> GetWhiteboardsPerUser(Guid userId, string filter);
    Task<WhiteboardDTO> GetWhiteboardByID(string whiteboardId, string userId);
    Task UpdateWhiteboard(WhiteboardDTO whiteboard);
    Task<bool> JoinWhiteboard(Guid whiteboardId, Guid userId);
    Task DeleteWhiteboard(Guid id);
}
