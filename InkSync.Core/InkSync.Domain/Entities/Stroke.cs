using InkSync.Domain.ValueObjects;

namespace InkSync.Domain.Entities;

public class Stroke
{
    public Guid ID { get; private set; }
    public List<Point> Points { get; private set; }
    public string Color { get; private set; }
    public int BrushSize { get; private set; }

    public Stroke(Guid id, List<Point> points, string color, int brushSize)
    {
        this.ID = id;
        this.Points = points;
        this.Color = color;
        this.BrushSize = brushSize;
    }

    public Stroke(List<Point> points, string color, int brushSize)
    {
        this.ID = Guid.NewGuid();
        this.Points = points;
        this.Color = color;
        this.BrushSize = brushSize;
    }
}
