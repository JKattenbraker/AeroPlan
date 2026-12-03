# AeroPlan — Database Design

**Version:** 1.0  
**Status:** Initial Design  
**Database Engine:** Microsoft SQL Server Express  
**ORM:** Entity Framework Core  
**Database Name:** AeroPlan

## 1. Overview

The AeroPlan database provides relational persistence for simulated aircraft records, flight plans, waypoints, validation executions, validation results, and audit history.

The database shall utilize relational integrity constraints, appropriate indexing, normalized data structures, and transactional operations.

Database schema changes shall be managed using Entity Framework Core Code First migrations.

## 2. Design Objectives

- Maintain relational data integrity.
- Minimize unnecessary data duplication.
- Support efficient data retrieval.
- Preserve historical validation records.
- Preserve application audit history.
- Support transactional operations.
- Maintain consistent naming conventions.
- Support future application enhancements.

## 3. Entity Relationship Diagram

```mermaid
erDiagram
    AIRCRAFT |o--o{ FLIGHT_PLANS : assigned_to
    FLIGHT_PLANS ||--o{ WAYPOINTS : contains
    FLIGHT_PLANS ||--o{ VALIDATION_EXECUTIONS : validated_by
    VALIDATION_EXECUTIONS ||--|{ VALIDATION_RESULTS : contains

    AIRCRAFT {
        int AircraftId PK
        string Name
        string Model
        int Status
        datetime CreatedAt
        datetime UpdatedAt
    }

    FLIGHT_PLANS {
        int FlightPlanId PK
        int AircraftId FK
        string Name
        int Status
        int Revision
        datetime CreatedAt
        datetime UpdatedAt
    }

    WAYPOINTS {
        int WaypointId PK
        int FlightPlanId FK
        string Name
        decimal Latitude
        decimal Longitude
        int Sequence
    }

    VALIDATION_EXECUTIONS {
        int ExecutionId PK
        int FlightPlanId FK
        int PlanRevision
        datetime ExecutedAt
        boolean IsValid
    }

    VALIDATION_RESULTS {
        int ResultId PK
        int ExecutionId FK
        string RuleName
        boolean IsValid
        string Message
    }

    AUDIT_LOGS {
        bigint AuditLogId PK
        string EntityType
        int EntityId
        int FlightPlanId
        string Action
        string Description
        string PreviousValues
        string UpdatedValues
        datetime CreatedAt
    }
```

AuditLogs maintains logical entity references rather than enforced foreign keys to preserve historical records after entity deletion.

## 4. Database Tables

### 4.1 Aircraft

Stores aircraft inventory and availability information.

| Column | SQL Data Type | Nullable | Constraints |
|---|---|---|---|
| AircraftId | INT | No | Primary Key, Identity |
| Name | NVARCHAR(100) | No | Required |
| Model | NVARCHAR(100) | No | Required |
| Status | INT | No | Default 0 |
| CreatedAt | DATETIME2 | No | UTC |
| UpdatedAt | DATETIME2 | No | UTC |

Aircraft status enumeration:

- 0 — Available
- 1 — Unavailable

Business rules:

- Aircraft name and model cannot be empty.
- Aircraft status must contain a supported enumeration value.
- Aircraft assigned to flight plans cannot be deleted.
- Availability changes shall invalidate affected flight plan validation statuses.

### 4.2 FlightPlans

Stores central flight plan information.

| Column | SQL Data Type | Nullable | Constraints |
|---|---|---|---|
| FlightPlanId | INT | No | Primary Key, Identity |
| AircraftId | INT | Yes | Foreign Key |
| Name | NVARCHAR(150) | No | Required |
| Status | INT | No | Default 0 |
| Revision | INT | No | Default 1 |
| CreatedAt | DATETIME2 | No | UTC |
| UpdatedAt | DATETIME2 | No | UTC |

Flight plan status enumeration:

- 0 — Draft
- 1 — Validated
- 2 — Invalid

Business rules:

- New flight plans shall begin in Draft status.
- Aircraft assignment is optional while in Draft status.
- Relevant data changes shall increment the revision number.
- Relevant data changes shall reset validation status to Draft.
- Validation operations shall determine Validated or Invalid status.
- Status shall be controlled through application business logic.

### 4.3 Waypoints

Stores an ordered collection of simulated waypoint records associated with a flight plan.

| Column | SQL Data Type | Nullable | Constraints |
|---|---|---|---|
| WaypointId | INT | No | Primary Key, Identity |
| FlightPlanId | INT | No | Foreign Key |
| Name | NVARCHAR(100) | No | Required |
| Latitude | DECIMAL(9,6) | No | -90 through 90 |
| Longitude | DECIMAL(9,6) | No | -180 through 180 |
| Sequence | INT | No | Greater than zero |

Unique constraint:

- FlightPlanId + Sequence

Business rules:

- Each waypoint shall belong to exactly one flight plan.
- Waypoint sequence numbers shall be unique within a flight plan.
- Waypoint sequences shall be consecutive.
- Waypoint modifications shall invalidate the associated flight plan validation status.
- Waypoint coordinates are intended for simulated visualization only.

### 4.4 ValidationExecutions

Stores individual flight plan validation attempts.

| Column | SQL Data Type | Nullable | Constraints |
|---|---|---|---|
| ExecutionId | INT | No | Primary Key, Identity |
| FlightPlanId | INT | No | Foreign Key |
| PlanRevision | INT | No | Greater than zero |
| ExecutedAt | DATETIME2 | No | UTC |
| IsValid | BIT | No | Required |

Business rules:

- Each execution shall reference an existing flight plan.
- The flight plan revision shall be recorded when validation occurs.
- Historical validation executions shall not be overwritten.
- Validation executions shall be immutable through the public API.
- The latest execution is considered current when its PlanRevision matches the current flight plan Revision.

### 4.5 ValidationResults

Stores individual validation rule results.

| Column | SQL Data Type | Nullable | Constraints |
|---|---|---|---|
| ResultId | INT | No | Primary Key, Identity |
| ExecutionId | INT | No | Foreign Key |
| RuleName | NVARCHAR(100) | No | Required |
| IsValid | BIT | No | Required |
| Message | NVARCHAR(500) | No | Required |

Unique constraint:

- ExecutionId + RuleName

Business rules:

- Each validation result shall belong to one validation execution.
- Each rule shall produce one result per execution.
- Individual results shall contain descriptive messages.
- Validation results shall be immutable through the public API.

### 4.6 AuditLogs

Stores historical application activity.

| Column | SQL Data Type | Nullable | Constraints |
|---|---|---|---|
| AuditLogId | BIGINT | No | Primary Key, Identity |
| EntityType | NVARCHAR(50) | No | Required |
| EntityId | INT | No | Required |
| FlightPlanId | INT | Yes | Logical Reference |
| Action | NVARCHAR(50) | No | Required |
| Description | NVARCHAR(500) | No | Required |
| PreviousValues | NVARCHAR(MAX) | Yes | JSON |
| UpdatedValues | NVARCHAR(MAX) | Yes | JSON |
| CreatedAt | DATETIME2 | No | UTC |

Supported audit actions may include:

- Created
- Updated
- Deleted
- AircraftAssigned
- WaypointAdded
- WaypointUpdated
- WaypointRemoved
- WaypointsReordered
- ValidationExecuted
- StatusChanged

Business rules:

- Audit records shall not be modified or deleted through the application API.
- Audit records shall remain available after associated domain entities are deleted.
- Relevant previous and updated values shall be serialized as JSON.
- Successful-operation audit records shall only be committed when associated database operations succeed.
- Audit records shall not contain credentials or sensitive configuration information.

## 5. Foreign Key Relationships

| Parent | Child | Delete Behavior |
|---|---|---|
| Aircraft | FlightPlans | Restrict |
| FlightPlans | Waypoints | Cascade |
| FlightPlans | ValidationExecutions | Cascade |
| ValidationExecutions | ValidationResults | Cascade |

AuditLogs shall not use enforced foreign key relationships to domain entities.

## 6. Indexing Strategy

| Table | Indexed Columns | Type |
|---|---|---|
| Aircraft | Status | Nonclustered |
| FlightPlans | AircraftId | Nonclustered |
| FlightPlans | Status | Nonclustered |
| FlightPlans | UpdatedAt | Nonclustered |
| Waypoints | FlightPlanId, Sequence | Unique |
| ValidationExecutions | FlightPlanId, ExecutedAt, ExecutionId | Composite |
| ValidationResults | ExecutionId, RuleName | Unique |
| AuditLogs | FlightPlanId, CreatedAt | Composite |
| AuditLogs | EntityType, EntityId | Composite |

Additional indexes shall be introduced only when justified by application query patterns.

## 7. Database Constraints

The database shall enforce:

- Primary key uniqueness.
- Foreign key integrity.
- Supported aircraft and flight plan status values.
- Unique waypoint sequence numbers within each flight plan.
- Valid coordinate ranges.
- Positive waypoint sequence numbers.
- Positive revision numbers.
- Unique validation rule results within each execution.

Application-level business logic shall enforce rules involving multiple records, including consecutive waypoint sequences and validation status management.

## 8. Transaction Management

The following operations shall be atomic where applicable:

- Flight plan creation and audit logging.
- Flight plan modification and revision increment.
- Waypoint reordering and sequence updates.
- Aircraft availability changes and affected flight plan invalidation.
- Validation execution creation and result persistence.
- Validation completion and flight plan status update.
- Flight plan deletion and audit logging.

Waypoint reordering shall account for the unique sequence constraint during intermediate updates.

Database transactions shall be rolled back when an associated operation fails.

## 9. Validation Currency

Each flight plan shall maintain a Revision value.

Relevant changes shall increment the Revision and reset the flight plan status to Draft.

Each validation execution shall store the flight plan revision used during validation.

A validation execution is considered current when:

- It is the latest execution for the flight plan.
- Its PlanRevision matches the current flight plan Revision.

Validation executions shall be ordered using ExecutedAt and ExecutionId as a deterministic tie-breaker.

Historical executions shall be preserved while their associated flight plan exists.

## 10. Database Migration Strategy

Entity Framework Core Code First migrations shall manage database schema changes.

Migration files shall be committed to source control.

Database modifications shall be reviewed before being applied.

Development and integration testing shall utilize separate databases.

## 11. Data Seeding

Initial development data may include:

- Fictional aircraft records.
- Sample flight plans.
- Sample waypoint collections.

Seeded aviation information shall be fictional or simulated.

Seed data shall support development, testing, and application demonstrations.

## 12. Security Considerations

- Database credentials shall not be committed to Git.
- Database queries shall utilize Entity Framework Core parameterization.
- Application input shall be validated.
- Development and integration testing databases shall remain separate.
- The database shall not be publicly exposed.
- Audit logs shall exclude sensitive configuration information.

## 13. Naming Conventions

- Table names shall use plural PascalCase naming.
- Column names shall use PascalCase.
- Primary keys shall use the associated entity name followed by Id.
- Foreign key names shall match their referenced entity identifiers.
- Timestamp fields shall use UTC.
- Enumeration values shall be explicitly defined.

## 14. Requirements Traceability

| Table | Related User Stories |
|---|---|
| Aircraft | US-001, US-002, US-004 |
| FlightPlans | US-002, US-003, US-004, US-005 |
| Waypoints | US-003, US-004, US-006 |
| ValidationExecutions | US-004, US-005 |
| ValidationResults | US-004, US-005 |
| AuditLogs | US-007, US-008 |

## 15. Disclaimer

All aviation-related information stored within AeroPlan is intended for educational demonstration and simulated application behavior. The database is not intended to support operational aviation or real-world flight planning.
