using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class WhiteboardService : IWhiteboardService
{
    private readonly IWhiteboardRepository _whiteboardRepository;

    public WhiteboardService(IWhiteboardRepository whiteboardRepository)
    {
        this._whiteboardRepository = whiteboardRepository;
    }

    public async Task<WhiteboardDTO> CreateWhiteboard(Guid userID, string name)
    {
        Whiteboard whiteboard = new(name);
        await _whiteboardRepository.CreateWhiteboardAsync(whiteboard, userID);

        return MapperUtil.MapToWhiteboardDTO(whiteboard, userID);
    }

    public async Task<List<WhiteboardDTO>> GetWhiteboardsPerUser(Guid userId, string filter)
    {
        var list = await _whiteboardRepository.GetWhiteboardsForUserAsync(userId, filter);
        return list.Select(x => MapperUtil.MapToWhiteboardDTO(x, userId)).ToList();
    }

    public async Task DeleteWhiteboard(Guid id)
    {
        await _whiteboardRepository.DeleteWhiteboardAsync(id);
    }
}
