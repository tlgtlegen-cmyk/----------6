# Student Registration MVC Application

## Project description

This ASP.NET Core MVC application manages students. It includes server-side search, five-record pagination, CRUD operations, and secure JPEG/PNG profile image uploads.

## Technologies

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core 8
- SQLite
- Razor Views
- Bootstrap
- SkiaSharp image decoding and re-encoding

## Requirements

- .NET 8 SDK or later
- Windows, Linux, or macOS

## Installation

```powershell
dotnet restore StudentApp.csproj
dotnet tool restore
```

If `dotnet ef` is not installed locally:

```powershell
dotnet tool install --global dotnet-ef
```

## Database configuration

The SQLite database is configured in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=studentapp.db"
}
```

The database is migrated automatically at startup and can also be managed manually.

## EF Core migration commands

```powershell
dotnet ef migrations add AddProfileImagePath
dotnet ef database update
```

## Run

```powershell
dotnet run --project StudentApp.csproj
```

Open `http://localhost:5000/Students` or the HTTPS/HTTP URL printed by `dotnet run`.

## Search

The `searchString` parameter searches `FirstName`, `LastName`, and `Specialty` using server-side EF Core `Where()`. Input is trimmed. Empty input shows all records.

## Pagination

The index returns exactly five records per page. EF Core performs `CountAsync()`, `OrderBy(s => s.Id)`, `Skip(...)`, and `Take(...)`. Search parameters are included in every page link.

## Secure image upload

Create and Edit accept `IFormFile`. Validation rejects empty files, files larger than 2 MB, unsupported extensions/MIME types, and content that SkiaSharp cannot decode as JPEG or PNG. A GUID filename is generated and the image is re-encoded before storage.

Uploads are stored outside `wwwroot` in `Uploads/ProfileImages` and served only through the `Students/ProfileImage` endpoint.

## Project structure

- `Controllers/StudentsController.cs`: CRUD, search, pagination, upload and controlled image serving
- `Models/Student.cs`: Student entity
- `Data/ApplicationDbContext.cs`: EF Core context and seed data
- `ViewModels/StudentIndexViewModel.cs`: Index page state
- `Views/Students`: Student Razor views
- `Uploads/ProfileImages`: Valid uploaded images
- `Migrations`: EF Core migration history
