using InkSync.Application.DTOs;

namespace InkSync.Application.Abstraction;

public interface IWhiteboardService
{
    Task<WhiteboardDTO> CreateWhiteboard(Guid userID, string name);
    Task<List<WhiteboardDTO>> GetWhiteboardsPerUser(Guid userId, string filter);
    Task DeleteWhiteboard(Guid id);
}
