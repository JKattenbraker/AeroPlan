# AeroPlan

AeroPlan is an educational software engineering project designed to demonstrate simulated civilian aircraft flight plan management, validation, relational database integration, and automated software testing.

The application is intended for demonstration purposes only and must not be used for real-world flight planning or navigation.

## Technology Stack

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- HTML, CSS, and JavaScript
- xUnit and Moq
- Git and GitHub
- GitHub Actions

## Architecture

AeroPlan follows a layered, Clean Architecture-inspired design with separation between business logic, infrastructure, and application presentation.

| Project | Responsibility |
|---|---|
| AeroPlan.API | REST API and frontend hosting |
| AeroPlan.Core | Domain models and business logic |
| AeroPlan.Infrastructure | Database access and persistence |
| AeroPlan.UnitTests | Business logic testing |
| AeroPlan.IntegrationTests | Application integration testing |

## Planned Features

- Aircraft management
- Flight plan management
- Waypoint management
- Flight plan validation
- Validation history
- Flight path visualization
- Audit history
- Application dashboard

## Getting Started

### Prerequisites

- .NET 10 SDK, version 10.0.404 or a compatible newer feature band
- Git
- SQL Server Express LocalDB for local database development
- Visual Studio or another compatible code editor

### Clone the Repository

```bash
git clone https://github.com/JKattenbraker/AeroPlan.git
cd AeroPlan
```

### Restore Development Tools

```bash
dotnet tool restore
dotnet restore AeroPlan.sln
```

### Optional Custom Development Environment

Developers using a custom Windows SDK installation directory may initialize their PowerShell environment with:

```powershell
. .\scripts\Initialize-Environment.ps1
```

A different development directory can be supplied using the DevelopmentRoot parameter.

### Build the Application

```bash
dotnet build AeroPlan.sln
```

### Run the Application

```bash
dotnet run --project src/AeroPlan.API
```

Navigate to `/api/health` using the application URL displayed in the console to verify application availability.

### Execute Automated Tests

```bash
dotnet test AeroPlan.sln
```

## Database Configuration

The application is configured to use separate local development and testing databases.

| Environment | SQL Server Instance | Database |
|---|---|---|
| Development | (localdb)\AeroPlan | AeroPlan |
| Testing | (localdb)\AeroPlan | AeroPlan_Test |

Database schema creation and migration instructions will be added when persistence is implemented.

The initial health endpoint and integration tests do not require an active database connection.

## Project Documentation

- [Software Requirements](docs/Requirements.md)
- [Software Architecture](docs/Architecture.md)
- [Database Design](docs/DatabaseDesign.md)

## Development Workflow

The project follows an iterative, Agile-inspired development process using:

- GitHub Issues
- User stories and acceptance criteria
- Sprint planning and story point estimation
- Feature branches
- Pull requests and code review
- Automated testing

## Project Status

Initial application infrastructure is implemented.
Core functional features are under development.

## License

This project is licensed under the MIT License. See the LICENSE file for additional information.