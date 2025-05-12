using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IWhiteboardRepository
{
    Task CreateWhiteboardAsync(Whiteboard whiteboard, Guid userId);
    Task<List<Whiteboard>> GetWhiteboardsForUserAsync(Guid userId, string filter);
    Task UpdateWhiteboard(Whiteboard whiteboard);
    Task<Whiteboard?> GetWhiteboardByID(Guid id);
    Task JoinWhiteboardAsync(Guid whiteboardId, Guid userId, bool isOwner = false);
    Task DeleteWhiteboardAsync(Guid id);
}
