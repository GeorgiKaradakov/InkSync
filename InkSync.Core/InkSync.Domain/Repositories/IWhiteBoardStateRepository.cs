using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IWhiteBoardStateRepository
{
    WhiteBoardState GetState(Guid ID);
    void SaveState(Guid ID, WhiteBoardState State);
}
