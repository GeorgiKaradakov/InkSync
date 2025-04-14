using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IWhiteboardRepository
{
    Task CreateWhiteboardAsync(Whiteboard whiteboard, Guid userId);
    Task<List<Whiteboard>> GetWhiteboardsForUserAsync(Guid userId, string filter);
    Task DeleteWhiteboardAsync(Guid id);
}
