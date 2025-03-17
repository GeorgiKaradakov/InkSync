using InkSync.Domain.Entities;

namespace InkSync.Application.Abstraction;

public interface IWhiteBoardStateService
{
    WhiteBoardState GetState(Guid ID);
    void AddStroke(Guid ID, Stroke stroke);
}
