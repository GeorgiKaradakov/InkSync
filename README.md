# InkSync

**InkSync** is a real-time collaborative whiteboarding app — multiple users can draw, sketch, and annotate on shared canvases simultaneously, with changes synced instantly across all participants.

---

## Tech Stack

- **Backend:** ASP.NET Core 9.0 (C#), MVC + SignalR
- **Frontend:** Razor Views, Tailwind CSS, HTML5 Canvas, `perfect-freehand`
- **Database:** SQL Server (raw ADO.NET, repository pattern)
- **Auth:** JWT Bearer tokens + refresh token rotation
- **Real-time:** SignalR WebSockets

---

## Key Features

- **Live collaborative drawing** — strokes are broadcast to all users on the board in real time, including cursor positions
- **Full board state sync** — new users joining an active session receive the complete current canvas state
- **Workspace management** — create, share, soft-delete, and restore whiteboards; separate views for own vs. shared boards
- **Invitation system** — invite collaborators by email or via shareable link, with role-based access control
- **Notification hub** — real-time invite and activity notifications via a persistent SignalR connection

---

## How to Run

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server instance (local or remote)

### 1. Environment variables

Create two `.env` files in the **repository root**:

**`.env.infra`**
```env
CONNECTION_STRING=Server=<host>;Database=InkSync;User Id=<user>;Password=<password>;
```

**`.env.present`**
```env
Issuer=<jwt-issuer>
Audience=<jwt-audience>
SecretKey=<jwt-signing-key-min-32-chars>
```

### 2. Database

Run your SQL scripts against the SQL Server instance to create the required tables (Users, Whiteboards, Strokes, Invites, Tokens, Notifications). No migration tool is used — raw SQL.

### 3. Run

```bash
dotnet run --project InkSync.Presentation/InkSync.Mvc/InkSync.Mvc.csproj
```

The app starts at `https://localhost:5001` and redirects to `/MyWhiteboards/MyProjects` by default.

---

## Known Limitations

- Database schema must be applied manually (no EF Core migrations)
- Undo/Redo UI is present but not fully wired up
- React frontend in `InkSync.Presentation/InkSync.React` is experimental and unfinished
- No password reset or account deletion flow yet
- Error logging uses `Console.WriteLine` rather than a structured logger
- The drawings in a whiteboard are not persistent
