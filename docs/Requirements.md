# AeroPlan — Software Requirements Specification

**Version:** 1.0  
**Status:** Initial Draft

## 1. Purpose

AeroPlan is a full-stack aircraft flight planning and validation application designed to demonstrate modern software engineering practices, object-oriented programming, database integration, automated testing, and continuous integration.

The application uses simulated civilian aviation data and is intended for educational and demonstration purposes only.

## 2. Project Objectives

- Develop a maintainable, modular C# application.
- Implement RESTful communication between software components.
- Integrate a relational SQL database.
- Develop an extensible validation engine.
- Implement automated unit and integration testing.
- Demonstrate the complete software development lifecycle.

## 3. Functional Requirements

### Aircraft Management

| ID | Requirement |
|---|---|
| FR-001 | The system shall allow users to create aircraft records. |
| FR-002 | The system shall allow users to view aircraft records. |
| FR-003 | The system shall allow users to update aircraft records. |
| FR-004 | The system shall allow users to delete unassigned aircraft records. |
| FR-005 | The system shall maintain aircraft availability status. |

### Flight Plan Management

| ID | Requirement |
|---|---|
| FR-006 | The system shall allow users to create flight plans. |
| FR-007 | The system shall allow users to view existing flight plans. |
| FR-008 | The system shall allow users to modify flight plans. |
| FR-009 | The system shall allow users to delete flight plans. |
| FR-010 | The system shall allow users to assign aircraft to flight plans. |
| FR-011 | The system shall maintain flight plan status. |

### Waypoint Management

| ID | Requirement |
|---|---|
| FR-012 | The system shall allow users to add waypoints to flight plans. |
| FR-013 | The system shall allow users to modify waypoints. |
| FR-014 | The system shall allow users to remove waypoints. |
| FR-015 | The system shall maintain waypoint sequence. |
| FR-016 | The system shall display simulated flight paths visually. |

### Flight Plan Validation

| ID | Requirement |
|---|---|
| FR-017 | The system shall validate required flight plan information. |
| FR-018 | The system shall validate aircraft availability. |
| FR-019 | The system shall validate waypoint coordinate ranges. |
| FR-020 | The system shall detect duplicate waypoint sequence numbers. |
| FR-021 | The system shall return descriptive validation results. |
| FR-022 | The system shall invalidate previous validation results when relevant flight plan data changes. |

### Audit Logging

| ID | Requirement |
|---|---|
| FR-023 | The system shall record flight plan creation and modification events. |
| FR-024 | The system shall record validation events. |
| FR-025 | The system shall maintain timestamps for audit events. |

## 4. Non-Functional Requirements

| ID | Requirement |
|---|---|
| NFR-001 | The backend shall be developed using C# and ASP.NET Core. |
| NFR-002 | The frontend shall utilize HTML, CSS, and JavaScript. |
| NFR-003 | The system shall utilize a relational SQL database. |
| NFR-004 | The system shall implement a layered software architecture. |
| NFR-005 | The system shall utilize dependency injection. |
| NFR-006 | Business logic shall be independently testable. |
| NFR-007 | The system shall provide consistent API error responses. |
| NFR-008 | The REST API shall be documented using OpenAPI. |
| NFR-009 | Automated unit tests shall verify core business logic. |
| NFR-010 | Automated integration tests shall verify core API functionality. |
| NFR-011 | Source code shall be maintained using Git. |
| NFR-012 | Continuous integration shall automate software builds and test execution. |
| NFR-013 | Database credentials and other secrets shall not be committed to source control. |
| NFR-014 | The system shall enforce relational data integrity. |
| NFR-015 | The repository shall document application setup and execution procedures. |

## 5. Project Scope

### In Scope

- Aircraft management
- Flight plan management
- Waypoint management
- Flight plan data validation
- Simulated route visualization
- Audit logging
- REST API development
- SQL database integration
- Automated testing
- Continuous integration
- Technical documentation

### Out of Scope

- Real-time aircraft tracking
- Military mission planning
- Weapons systems
- Real-world navigation
- External aviation service integrations
- User authentication and authorization
- Production cloud deployment

## 6. Project Constraints

- Initial development shall target a seven-day development cycle.
- All aviation data shall be fictional or simulated.
- Development shall utilize publicly available development tools.
- Core functionality and software quality shall take priority over optional features.

## 7. Definition of Done

A feature is considered complete when:

- Associated requirements are satisfied.
- Acceptance criteria are met.
- Source code is committed to Git.
- Applicable automated tests pass.
- Relevant documentation is updated.
- The application builds successfully.

## 8. Requirements Traceability

Each functional requirement shall be associated with relevant GitHub issues, acceptance criteria, implementation components, and applicable test cases.
