namespace InkSync.Domain.Entities;

public class Whiteboard
{
    public Guid ID { get; private set; }
    public string Name { get; private set; }
    public string? ImageURL { get; private set; }
    public bool IsTrashed { get; private set; }

    public Whiteboard(Guid id, string name, string? imageURL, bool isTrashed)
    {
        this.ID = id;
        this.Name = name;
        this.ImageURL = ImageURL;
        this.IsTrashed = isTrashed;
    }

    public Whiteboard(string name)
    {
        this.ID = Guid.NewGuid();
        this.Name = name;
        this.IsTrashed = false;
    }
}
