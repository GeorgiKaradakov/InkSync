namespace InkSync.Domain.Entities;

public class User
{
    public Guid ID { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string UserName { get; private set; }
    public string Email { get; private set; }
    public string PassHash { get; private set; }
    public DateTime? BirthDay { get; private set; }
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? Role { get; private set; }

    public User(string firstName, string lastName, string userName, string email, string passHash)
    {
        this.ID = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        PassHash = passHash;
    }

    public User(
        Guid id,
        string firstName,
        string lastName,
        string userName,
        string email,
        string passHash
    )
    {
        this.ID = id;
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        PassHash = passHash;
    }

    public User(
        Guid id,
        string firstName,
        string lastName,
        string userName,
        string email,
        string passHash,
        DateTime? birthDay,
        string? role
    )
    {
        ID = id;
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        PassHash = passHash;
        BirthDay = birthDay;
        Role = role;
    }

    public User(
        Guid id,
        string firstName,
        string lastName,
        string userName,
        string email,
        DateTime? birthDay,
        string? description,
        string? imageUrl,
        string? role
    )
    {
        ID = id;
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        BirthDay = birthDay;
        Description = description;
        ImageUrl = imageUrl;
        Role = role;
    }

    public User(
        string firstName,
        string lastName,
        string userName,
        string email,
        string passHash,
        DateTime? birthDay,
        string? role
    )
        : this(Guid.NewGuid(), firstName, lastName, userName, email, passHash, birthDay, role) { }
}
