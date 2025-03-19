using InkSync.Application.Abstraction;
using InkSync.Domain.Entities;
using InkSync.Domain.ValueObjects;
using Microsoft.AspNetCore.SignalR;

namespace InkSync.Infrastructure.Hubs;

public class WhiteBoardHub : Hub
{
    private readonly IWhiteBoardStateService _stateService;

    public WhiteBoardHub(IWhiteBoardStateService stateService)
    {
        this._stateService = stateService;
    }

    public async Task SendFreeHandDrawing(Guid ID, List<Point> points, string color, int brushSize)
    {
        try
        {
            var stroke = new Stroke(points, color, brushSize);
            _stateService.AddStroke(ID, stroke);

            await Clients.Others.SendAsync("ReceiveFreeHandDrawing", points, color, brushSize);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public async Task SendMouseCoordinates(string userName, float mx, float my)
    {
        try
        {
            await Clients.Others.SendAsync("ReceiveMouseCoordiantes", userName, mx, my);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public async Task RequestFullBoard(Guid ID)
    {
        var state = _stateService.GetState(ID);

        await Clients.Caller.SendAsync("ReceiveFullBoard", state.FreeHandDrawings);
    }
}
