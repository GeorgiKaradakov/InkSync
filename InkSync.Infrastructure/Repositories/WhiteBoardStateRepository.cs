using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;

namespace InkSync.Infrastructure.Repositories;

public class WhiteBoardStateRepository : IWhiteBoardStateRepository
{
    private readonly Dictionary<Guid, WhiteBoardState> _whiteboardStates = new();

    public WhiteBoardState GetState(Guid ID)
    {
        if (!_whiteboardStates.ContainsKey(ID))
            _whiteboardStates[ID] = new WhiteBoardState();

        return _whiteboardStates[ID];
    }

    public void SaveState(Guid ID, WhiteBoardState State)
    {
        _whiteboardStates[ID] = State;
    }
}
