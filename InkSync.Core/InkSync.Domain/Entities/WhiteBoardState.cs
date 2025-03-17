namespace InkSync.Domain.Entities;

public class WhiteBoardState
{
    public Guid ID { get; private set; }
    public List<Stroke> FreeHandDrawings { get; private set; }

    public WhiteBoardState(Guid id, List<Stroke> strokes)
    {
        this.ID = id;
        this.FreeHandDrawings = strokes;
    }

    public WhiteBoardState()
    {
        this.ID = Guid.NewGuid();
        this.FreeHandDrawings = new List<Stroke>();
    }

    public void AddStroke(Stroke stroke)
    {
        if (stroke is null)
            throw new ArgumentNullException(nameof(stroke));

        this.FreeHandDrawings.Add(stroke);
    }
}
