# ResQNet

**ResQNet – Disaster Relief Coordination Management System**

ResQNet is an ASP.NET Core Web API project developed using a 3-tier architecture. It separates API endpoints, business logic, and data access into independent layers.

## Technology Stack

- ASP.NET Core 10 Web API
- C#
- Entity Framework Core 10
- Microsoft SQL Server
- SQL Server hosted on MonsterASP
- DTOs and AutoMapper
- Dependency Injection
- REST API

## Project Architecture

```text
ResQNet/
│
├── .gitignore
├── README.md
│
└── ResQNet.API/
    │
    ├── ResQNet.slnx
    ├── ResQNet.API.csproj
    ├── Program.cs
    ├── appsettings.json
    │
    ├── Controllers/
    ├── DTOs/
    ├── Mapper/
    │
    ├── ResQNet.BLL/
    │   ├── Services/
    │   │   └── Interfaces/
    │   └── DependencyInjection.cs
    │
    └── ResQNet.DAL/
        ├── Models/
        ├── Repositories/
        │   └── Interfaces/
        ├── EF/
        ├── Migrations/
        └── DependencyInjection.cs
```

## Requirements

Install the following before running the project:

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. [Visual Studio Code](https://code.visualstudio.com/) or Visual Studio
3. SQL Server access
4. EF Core CLI tool (dotnet-ef 10)

Check installations:

```powershell
dotnet --version
dotnet --list-sdks
dotnet ef --version
```

Install EF Core CLI if it is not installed:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

## 1. Clone the Repository

```powershell
git clone https://github.com/Samir201514/ResQNet.git
```

Move into the project directory:

```powershell
cd ResQNet
cd ResQNet.API
```

## 2. Restore Dependencies

Restore all NuGet packages:

```powershell
dotnet restore
```

## 3. Build the Project

```powershell
dotnet build
```

## 4. Database and Migration Commands

All migration commands should be executed from the `ResQNet.API` directory.

### Check Existing Migrations

```powershell
dotnet ef migrations list --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

### Apply Existing Migrations

```powershell
dotnet ef database update --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

This creates or updates the database schema using pending migrations.

### Create a New Migration

After changing or adding entity models:

```powershell
dotnet ef migrations add MigrationName --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

Replace `MigrationName` with a meaningful name.

### Generate SQL Migration Script

```powershell
dotnet ef migrations script --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

### Remove the Last Migration

Only remove a migration if it has not already been applied to the database:

```powershell
dotnet ef migrations remove --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

**Note:** Do not create a new migration every time you run the project. Create one only when the entity model changes.

## 5. Run the API

Start the API:

```powershell
dotnet run
```

Run with automatic restart during development:

```powershell
dotnet watch
```

Stop the application:

```text
Ctrl + C
```

## 7. Test the Project

### Check the Build

```powershell
dotnet build
```

### Check Database Connectivity

```powershell
dotnet ef database update --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

If the database is already up to date, EF Core will report that no migrations were applied.

### Check Migration Status

```powershell
dotnet ef migrations list --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

### Test API Endpoints

1. Run the API.
2. Open the Swagger UI URL configured by the project.
3. Test available endpoints.
4. Alternatively, use Postman to send HTTP requests.
5. Verify the response status, response body, and database changes.

### Run Automated Tests

If a test project is added to the solution:

```powershell
dotnet test
```

## 8. Typical Development Workflow

Whenever you pull new changes or start working:

```powershell
git pull
dotnet restore
dotnet build
```

Set your database environment variable if it is not already set in the current terminal.

Apply any pending migrations:

```powershell
dotnet ef database update --project ResQNet.DAL --startup-project ResQNet.API.csproj
```

Run the API:

```powershell
dotnet run
```

## 9. Git Workflow

Check current changes:

```powershell
git status
```

Create a feature branch:

```powershell
git checkout -b feature/your-feature-name
```

Stage changes:

```powershell
git add .
```

Commit changes:

```powershell
git commit -m "Add your feature description"
```

Push the branch:

```powershell
git push -u origin feature/your-feature-name
```

Create a Pull Request to merge your changes into the appropriate integration branch.

---

## Notes

- Keep the 3-tier architecture consistent.
- Controllers should handle HTTP requests and responses.
- Business logic belongs in the BLL layer.
- Database operations belong in the DAL layer.
- Use DTOs for request and response data.
- Use dependency injection to connect the layers.
- Never expose database credentials in source code or GitHub.
- Coordinate database migrations with the team before applying schema changes.
