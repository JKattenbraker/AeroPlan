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

## Implemented Features

### Aircraft Management (US-001)

- Create, retrieve, update, and delete aircraft records.
- Manage aircraft availability.
- Search aircraft by ID, name, and model.
- Filter aircraft by availability status.
- View aircraft inventory statistics.
- Prevent deletion of aircraft assigned to flight plans.
- Validate input at both the frontend and backend.
- Persist aircraft records using SQL Server and Entity Framework Core.
- Provide standardized API error responses using ProblemDetails.

### Application Infrastructure (TECH-001)

- Layered architecture separating API, Core, and Infrastructure.
- ASP.NET Core REST API.
- Entity Framework Core database migrations.
- Dependency injection and repository pattern.
- Centralized exception handling and structured logging.
- Dedicated development and integration testing databases.
- Automated unit and integration testing with xUnit and Moq.
- GitHub Actions continuous integration.
- Responsive, framework-free frontend with reusable JavaScript components.

## Aircraft API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/aircraft` | Retrieve all aircraft |
| GET | `/api/aircraft/{id}` | Retrieve a specific aircraft |
| POST | `/api/aircraft` | Create an aircraft |
| PUT | `/api/aircraft/{id}` | Update an aircraft |
| DELETE | `/api/aircraft/{id}` | Delete an unassigned aircraft |

## Automated Testing

AeroPlan uses unit tests to verify isolated business logic and integration tests to verify complete API operations against a dedicated SQL Server test database.

Integration tests automatically verify database isolation, apply pending migrations, and clean up tracked test records.

Run the automated test suite:

`dotnet test AeroPlan.sln`

## Development Roadmap

- [x] TECH-001 — Application Infrastructure
- [x] US-001 — Aircraft Management
- [ ] US-002 — Flight Plan Management
- [ ] US-003 — Waypoint Management
- [ ] US-004 — Flight Plan Validation
- [ ] US-005 — Validation History
- [ ] US-006 — Flight Plan Visualization
- [ ] US-007 — Audit History
- [ ] US-008 — Dashboard

## Disclaimer

### Aircraft Management Interface

![Aircraft Management](docs/screenshots/aircraft-management.png)

## Implemented Features

### Aircraft Management (US-001)

- Create, retrieve, update, and delete aircraft records.
- Manage aircraft availability.
- Search aircraft by ID, name, and model.
- Filter aircraft by availability status.
- View aircraft inventory statistics.
- Prevent deletion of aircraft assigned to flight plans.
- Validate input at both the frontend and backend.
- Persist aircraft records using SQL Server and Entity Framework Core.
- Provide standardized API error responses using ProblemDetails.

### Application Infrastructure (TECH-001)

- Layered architecture separating API, Core, and Infrastructure.
- ASP.NET Core REST API.
- Entity Framework Core database migrations.
- Dependency injection and repository pattern.
- Centralized exception handling and structured logging.
- Dedicated development and integration testing databases.
- Automated unit and integration testing with xUnit and Moq.
- GitHub Actions continuous integration.
- Responsive, framework-free frontend with reusable JavaScript components.

## Aircraft API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/aircraft` | Retrieve all aircraft |
| GET | `/api/aircraft/{id}` | Retrieve a specific aircraft |
| POST | `/api/aircraft` | Create an aircraft |
| PUT | `/api/aircraft/{id}` | Update an aircraft |
| DELETE | `/api/aircraft/{id}` | Delete an unassigned aircraft |

## Automated Testing

AeroPlan uses unit tests to verify isolated business logic and integration tests to verify complete API operations against a dedicated SQL Server test database.

Integration tests automatically verify database isolation, apply pending migrations, and clean up tracked test records.

Run the automated test suite:

`dotnet test AeroPlan.sln`

## Development Roadmap

- [x] TECH-001 — Application Infrastructure
- [x] US-001 — Aircraft Management
- [ ] US-002 — Flight Plan Management
- [ ] US-003 — Waypoint Management
- [ ] US-004 — Flight Plan Validation
- [ ] US-005 — Validation History
- [ ] US-006 — Flight Plan Visualization
- [ ] US-007 — Audit History
- [ ] US-008 — Dashboard

## Disclaimer

AeroPlan is an educational software engineering project designed to demonstrate simulated aircraft planning and validation concepts. It is not intended for real-world aviation operations or navigation.

## License

This project is licensed under the MIT License. See the LICENSE file for additional information.
