# ERP System - Modular Monolith on .NET 8

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-0A66C2)](#architecture-snapshot)
[![CQRS](https://img.shields.io/badge/Pattern-CQRS-4B5563)](#architecture-snapshot)
[![License](https://img.shields.io/badge/License-MIT-green)](#license)

Enterprise ERP platform built as a modular monolith using .NET 8, Clean Architecture, CQRS, EF Core, JWT authentication, and role-based access control.

This project is designed to demonstrate how a real business system can be structured for long-term maintainability today while still leaving a clear extraction path for tomorrow's microservices.

## Why This Project Exists

Most enterprise ERP systems start as tightly coupled codebases and become expensive to change. This project was built to show a better path:

- keep business rules inside the domain
- isolate modules so teams can work safely in parallel
- keep the API thin and predictable
- separate reads from writes where it adds clarity
- design for growth without forcing microservices too early

The goal is not just to "make it work". The goal is to build something that remains understandable, testable, and evolvable as the product grows.

## Overview

ERP System is organized around three core business domains:

- Finance - chart of accounts, journal entries, posting, and financial reporting
- Inventory - products, warehouses, stock movements, and inventory status
- HR - employees, departments, and payroll workflows

The codebase follows a layered architecture with strict separation of concerns:

- `Domain` owns the business model and invariants
- `Application` contains CQRS use cases and orchestration
- `Infrastructure` implements persistence, security, logging, and external services
- `API` stays thin and delegates work to the application layer
- `modules/*` keeps business capabilities isolated by domain

This README is intentionally the single source of truth for the project. The previous standalone markdown docs have been consolidated here to keep the repository easier to scan and maintain.

## What Makes This Project Strong

- Clean Architecture with dependency direction enforced toward the center
- CQRS with MediatR for predictable write and read flows
- FluentValidation for consistent input validation
- EF Core for persistence with module-aware configurations
- JWT authentication with RBAC for access control
- Correlation ID, structured logging, and global exception handling for observability
- Docker support for local and containerized execution
- Unit and integration test coverage for the most important execution paths
- A documented verification checklist for build, test, and release readiness

## Architecture Snapshot

The system is intentionally built as a modular monolith rather than a single large application.

That means:

- business domains are separated by module
- module code is not mixed casually across boundaries
- shared contracts live in `ERP.Application.Abstractions`
- infrastructure concerns are isolated from use cases
- each module can be evaluated for future service extraction

This approach gives the team the operational simplicity of a monolith and the structural discipline usually expected from a distributed system.

### Compact Architecture View

```text
API
  -> Application
     -> Domain
     -> Application.Abstractions
  -> Infrastructure
     -> EF Core / Auth / Logging / External Services
Modules
  Finance | Inventory | HR
     -> Domain
     -> Application
     -> Infrastructure
```

In practice:

- API receives requests and forwards them to application use cases
- Application coordinates work and enforces request-level rules
- Domain owns invariants and core business behavior
- Infrastructure provides persistence, security, and technical services
- Module boundaries keep finance, inventory, and HR independent enough to evolve cleanly

## Technology Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- MediatR
- FluentValidation
- AutoMapper
- Serilog
- JWT Bearer Authentication
- Swagger / OpenAPI
- Docker and Docker Compose

## Repository Structure

```text
erp-system-dotnet/
- docker/
- database/
- src/
  - ERP.Domain/
  - ERP.Domain.Abstractions/
  - ERP.Application.Abstractions/
  - ERP.Application/
  - ERP.Infrastructure/
  - ERP.API/
- modules/
  - Finance/
  - Inventory/
  - HR/
- tests/
  - unit/
  - integration/
```

## Key Business Modules

### Finance

- Chart of accounts
- Journal entry creation and posting
- Double-entry bookkeeping rules
- Financial summary reporting

### Inventory

- Product catalog
- Stock movement processing
- Warehouse management
- Inventory status and reorder visibility

### HR

- Employee lifecycle management
- Department management
- Payroll processing

## Security and Operational Controls

The system includes the foundations expected in an enterprise API:

- JWT-based authentication
- Role-based authorization
- Global exception handling with consistent error responses
- Structured request logging
- Correlation ID propagation
- Health checks
- Rate limiting

Secrets are not meant to live in source control. Use environment variables, user secrets, or a secret manager in real deployments.

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server 2022 or PostgreSQL 16
- Docker, if you want containerized local execution

### Local Setup

1. Clone the repository.

```bash
git clone https://github.com/your-org/erp-system-dotnet.git
cd erp-system-dotnet
```

2. Configure your connection string and JWT settings.

Set values in `src/ERP.API/appsettings.json` or, preferably, via environment variables.

3. Restore packages.

```bash
dotnet restore
```

4. Build the solution.

```bash
dotnet build
```

5. Run the API.

```bash
dotnet run --project src/ERP.API
```

6. Open Swagger.

```text
https://localhost:7001/swagger
```

## Docker

Run the stack with Docker Compose from the `docker/` directory.

```bash
cd docker
docker compose up -d
```

This starts the API and the backing database services defined in the compose file.

To stop the stack:

```bash
docker compose down
```

## Configuration Notes

Typical configuration values include:

- connection strings
- JWT issuer, audience, and signing key
- database provider selection
- migration startup behavior
- logging sink configuration

If you are deploying this outside development, move all secrets out of JSON and into the environment or a proper secret store.

## Testing

The solution includes both unit and integration test projects.

### Unit Tests

```bash
dotnet test tests/unit
```

### Integration Tests

```bash
dotnet test tests/integration
```

### Verification Checklist

Before treating the repository as release-ready, run the final verification checklist:

- restore
- build
- unit tests
- integration tests
- migration validation
- Docker validation

## Design Principles

- Business rules belong in the domain model, not controllers
- Application handlers should orchestrate use cases, not carry unrelated logic
- Infrastructure should implement contracts, not define business behavior
- Controllers should remain thin
- Modules should be isolated enough to be extracted later if the business demands it
- Shared code should be deliberate, minimal, and contract-driven

## Roadmap

Planned areas of future hardening:

- richer reporting and dashboard views
- more complete module-level isolation
- stronger architecture tests for dependency direction
- expanded integration coverage for transactional behavior
- production deployment automation and CI gates

## Contributing

Contributions are welcome.

Please keep changes aligned with the architecture:

- preserve Clean Architecture boundaries
- place business logic in the correct module
- add validators for incoming requests
- include tests for new behavior
- avoid introducing cross-module coupling without a strong reason

## License

MIT License. See the repository license for full terms.
