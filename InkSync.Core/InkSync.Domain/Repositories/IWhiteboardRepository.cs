using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IWhiteboardRepository
{
    Task CreateWhiteboardAsync(Whiteboard whiteboard, Guid userId);
    Task<List<Whiteboard>> GetWhiteboardsForUserAsync(Guid userId, string filter);
    Task UpdateWhiteboard(Whiteboard whiteboard);
    Task<Whiteboard?> GetWhiteboardByID(Guid id);
    Task DeleteWhiteboardAsync(Guid id);
}
