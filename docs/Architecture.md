# AeroPlan — Software Architecture

**Version:** 1.0  
**Status:** Initial Design

## 1. Overview

AeroPlan is a full-stack software application designed to manage and validate simulated civilian aircraft flight planning information.

The application utilizes a modular monolithic architecture based on Clean Architecture principles to promote maintainability, extensibility, testability, and separation of concerns.

## 2. Architecture Objectives

- Separate business logic from infrastructure implementations.
- Minimize coupling between software components.
- Promote reusable and independently testable components.
- Maintain consistent communication between application layers.
- Support future application enhancements.
- Simplify local development and deployment.

## 3. Technology Stack

| Component | Technology |
|---|---|
| Programming Language | C# |
| Framework | .NET 10 LTS |
| Backend | ASP.NET Core Web API |
| Frontend | HTML5, CSS3, JavaScript |
| Visualization | HTML Canvas |
| Database | SQL Server Express |
| ORM | Entity Framework Core |
| Unit Testing | xUnit |
| Mocking | Moq |
| Integration Testing | ASP.NET Core Testing |
| API Documentation | OpenAPI |
| Data Exchange | JSON |
| Version Control | Git |
| Source Hosting | GitHub |
| Continuous Integration | GitHub Actions |

## 4. Solution Structure

```text
AeroPlan/
├── src/
│   ├── AeroPlan.API/
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Middleware/
│   │   ├── wwwroot/
│   │   │   ├── css/
│   │   │   ├── js/
│   │   │   └── index.html
│   │   └── Program.cs
│   ├── AeroPlan.Core/
│   │   ├── Models/
│   │   ├── Enums/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── Exceptions/
│   └── AeroPlan.Infrastructure/
│       ├── Data/
│       ├── Configurations/
│       ├── Repositories/
│       └── Migrations/
├── tests/
│   ├── AeroPlan.UnitTests/
│   └── AeroPlan.IntegrationTests/
├── docs/
│   ├── Requirements.md
│   ├── Architecture.md
│   ├── DatabaseDesign.md
│   └── TestPlan.md
├── .github/
│   └── workflows/
│       └── ci.yml
├── README.md
└── AeroPlan.sln
```

## 5. Component Responsibilities

### 5.1 AeroPlan.API

The API project serves as the application entry point and composition root.

Responsibilities:

- REST API controllers
- HTTP request and response handling
- Data transfer objects
- Input validation
- Dependency injection configuration
- Global exception handling
- Application configuration
- OpenAPI documentation
- Static frontend hosting

### 5.2 AeroPlan.Core

The Core project contains domain models, application services, abstractions, and business rules.

Responsibilities:

- Domain entities
- Enumerations
- Repository interfaces
- Service interfaces
- Business logic
- Validation rules
- Domain exceptions
- Flight plan status management

The Core project shall not depend on Entity Framework Core, SQL Server, or ASP.NET Core.

### 5.3 AeroPlan.Infrastructure

The Infrastructure project implements persistence and database-related abstractions defined by the Core project.

Responsibilities:

- Entity Framework Core database context
- Entity configurations
- Repository implementations
- Database migrations
- Database seeding
- Transaction management
- Audit record persistence

### 5.4 Presentation Layer

The presentation layer consists of HTML, CSS, and JavaScript files hosted by the API application.

Responsibilities:

- User interface rendering
- Form input handling
- REST API communication
- Application state management
- Validation result presentation
- Simulated flight path visualization
- Dashboard presentation

### 5.5 Testing Projects

AeroPlan.UnitTests verifies individual business rules and application services independently.

AeroPlan.IntegrationTests verifies API endpoints, component communication, and relational database behavior.

## 6. Project Dependencies

```mermaid
flowchart TD
    Web[HTML CSS JavaScript] --> API[AeroPlan.API]
    API --> Core[AeroPlan.Core]
    API --> Infrastructure[AeroPlan.Infrastructure]
    Infrastructure --> Core
    Infrastructure --> Database[(SQL Server)]
    UnitTests[AeroPlan.UnitTests] --> Core
    IntegrationTests[AeroPlan.IntegrationTests] --> API
```

The Core project shall remain independent of other AeroPlan application projects.

Infrastructure shall implement interfaces defined by Core.

The API project shall configure dependency injection to connect interfaces to their concrete implementations.

## 7. Design Patterns

### 7.1 Repository Pattern

Repository interfaces abstract persistence operations from application services.

Concrete repository implementations utilize Entity Framework Core.

### 7.2 Dependency Injection

Application dependencies are supplied through constructor injection wherever appropriate.

Dependencies are registered through the ASP.NET Core dependency injection container.

### 7.3 Strategy Pattern

Individual validation rules implement a common validation interface.

The validation engine executes registered rules without requiring knowledge of their concrete implementations.

### 7.4 Data Transfer Objects

DTOs separate external API contracts from internal domain entities.

Request and response DTOs shall expose only properties required by the associated operation.

## 8. Object-Oriented Design Principles

The application shall demonstrate:

- Encapsulation
- Abstraction
- Polymorphism
- Composition
- Single Responsibility Principle
- Open/Closed Principle
- Interface Segregation Principle
- Dependency Inversion Principle

Inheritance shall be used only when it provides a meaningful design benefit.

## 9. Application Request Lifecycle

```mermaid
sequenceDiagram
    participant UI as JavaScript Frontend
    participant API as API Controller
    participant Service as Application Service
    participant Repo as Repository
    participant DB as SQL Server

    UI->>API: HTTP Request
    API->>Service: Execute Operation
    Service->>Repo: Persistence Operation
    Repo->>DB: Database Query
    DB-->>Repo: Query Result
    Repo-->>Service: Domain Data
    Service-->>API: Operation Result
    API-->>UI: JSON Response
```

## 10. Flight Plan Validation Architecture

The validation engine shall utilize independent rule implementations.

Initial validation rules:

- RequiredFieldsRule
- AircraftAssignedRule
- AircraftAvailabilityRule
- MinimumWaypointsRule
- WaypointCoordinatesRule
- DuplicateWaypointSequenceRule
- ConsecutiveWaypointSequenceRule

All applicable rules shall execute during a validation operation.

Validation results shall be grouped into validation executions and persisted for historical retrieval.

Relevant modifications shall invalidate the current validation status while preserving historical validation records.

## 11. Error Handling

The API shall provide consistent error responses using standardized HTTP status codes and Problem Details where applicable.

| Status Code | Meaning |
|---|---|
| 200 | Successful operation |
| 201 | Resource successfully created |
| 204 | Successful operation without response content |
| 400 | Invalid request |
| 404 | Resource not found |
| 409 | Business rule or resource conflict |
| 500 | Unexpected server error |

Unexpected exceptions shall be logged without exposing sensitive implementation details to API consumers.

## 12. Data Integrity

The application shall utilize:

- Primary keys
- Foreign keys
- Unique constraints
- Appropriate indexes
- Database transactions
- Application-level business rules
- UTC timestamps

Audit records shall remain independent of the lifetime of deleted domain entities.

Related data modifications and applicable audit records shall be persisted atomically.

## 13. Testing Strategy

### Unit Testing

- Individual validation rules
- Application services
- Domain business rules
- Flight plan status transitions
- Waypoint sequence management

### Integration Testing

- API endpoints
- Database persistence
- Relational constraints
- Error responses
- Component interaction
- Transaction behavior

Integration tests shall utilize an isolated test database rather than production or development data.

## 14. Continuous Integration

GitHub Actions shall automatically:

1. Restore project dependencies.
2. Compile the application solution.
3. Execute automated tests.
4. Report build and test results.

Pull requests shall be reviewed and verified before merging into the main branch.

## 15. Security Considerations

- Database credentials shall not be committed to Git.
- Application input shall be validated.
- Database operations shall use parameterized queries through Entity Framework Core.
- Unexpected error responses shall not expose sensitive information.
- Development secrets shall be maintained using appropriate local configuration mechanisms.

Authentication and authorization are outside the initial project scope.

The application is intended for local educational demonstration and shall not be exposed as an unauthenticated public production service.

## 16. Architecture Constraints

- Initial development targets a seven-day development cycle.
- Application components shall use simulated civilian aviation data.
- External aviation service integrations are outside the initial scope.
- Microservices and distributed infrastructure are outside the initial scope.
- Core functionality and automated testing take priority over optional features.

## 17. Future Considerations

- Authentication and authorization
- Additional validation rules
- Improved frontend visualization
- Containerized deployment
- Expanded automated testing
- Performance monitoring
- Additional reporting capabilities

## 18. Disclaimer

AeroPlan is an educational software engineering project. Validation and visualization features are intended for simulated application data only and are not suitable for operational flight planning.
