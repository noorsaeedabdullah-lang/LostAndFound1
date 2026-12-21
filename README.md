# Lost & Found Management System

A web application for reporting and managing lost items, built with **ASP.NET Core MVC (.NET 10)** and **SQL Server**.

## Features

- Full CRUD for lost items, categories, tags, users and roles
- Search lost items by city
- Admin dashboard
- Cookie-based authentication with hashed passwords (ASP.NET Core `PasswordHasher`)
- Permission-based authorization: 25 permissions grouped into roles and enforced with ASP.NET Core policies
- Image upload for lost items with size and type validation, resizing and WebP conversion (ImageSharp)

## Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core MVC, .NET 10, C# |
| Data | Entity Framework Core (code-first migrations), SQL Server |
| Architecture | Repository Pattern (generic + specific repositories), Dependency Injection |
| Images | SixLabors.ImageSharp |

## Database

Designed with EF Core code-first, including one-to-many and many-to-many relationships between items, categories, tags, users, roles and permissions.

## Getting Started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (or SQL Server Express / LocalDB)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Run locally

```bash
git clone https://github.com/noorsaeedabdullah-lang/LostAndFound1.git
cd LostAndFound1/LostAndFound

# store your connection string outside the repo (User Secrets)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=LostAndFoundDB;Trusted_Connection=True;TrustServerCertificate=True;"

dotnet ef database update
dotnet run
```

The connection string in `appsettings.json` is only a placeholder. Real credentials are kept in User Secrets and never committed.

## Project Structure

```
LostAndFound/
├── Controllers/     MVC controllers (items, categories, tags, users, roles, permissions, account)
├── Models/          Entities and view models
├── Data/            AppDbContext
├── Repositories/    Generic and specific repositories
├── Security/        Permission names used by authorization policies
├── Services/        Image processing and password hashing
├── Migrations/      EF Core migrations
└── Views/           Razor views
```

<!-- Screenshots: add 3-4 images here, e.g. ![Dashboard](docs/dashboard.png) -->

## Author

**Noor Saeed** · [GitHub](https://github.com/noorsaeedabdullah-lang)
