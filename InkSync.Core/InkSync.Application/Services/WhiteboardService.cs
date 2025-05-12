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

    public async Task<WhiteboardDTO?> GetWhiteboardByID(string whiteboardId, string userId)
    {
        var WhiteboardID = Guid.Parse(whiteboardId);
        var UserID = Guid.Parse(userId);
        var whiteboard = await _whiteboardRepository.GetWhiteboardByID(WhiteboardID);

        try
        {
            if (whiteboard is null)
            {
                throw new ArgumentException("whiteboard does not exist");
            }

            return MapperUtil.MapToWhiteboardDTO(whiteboard, UserID);
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }

        return null;
    }

    public async Task UpdateWhiteboard(WhiteboardDTO whiteboard)
    {
        try
        {
            await _whiteboardRepository.UpdateWhiteboard(MapperUtil.MapToWhiteboard(whiteboard));
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task<bool> JoinWhiteboard(Guid whiteboardId, Guid userId)
    {
        try
        {
            await _whiteboardRepository.JoinWhiteboardAsync(whiteboardId, userId);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task DeleteWhiteboard(Guid id)
    {
        try
        {
            await _whiteboardRepository.DeleteWhiteboardAsync(id);
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
