using InkSync.Application.Abstraction;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class WhiteBoardStateService : IWhiteBoardStateService
{
    private readonly IWhiteBoardStateRepository _repo;

    public WhiteBoardStateService(IWhiteBoardStateRepository _repo)
    {
        this._repo = _repo;
    }

    public WhiteBoardState GetState(Guid ID)
    {
        return _repo.GetState(ID);
    }

    public void AddStroke(Guid ID, Stroke stroke)
    {
        var state = _repo.GetState(ID);
        state.AddStroke(stroke);
        _repo.SaveState(ID, state);
    }
}
