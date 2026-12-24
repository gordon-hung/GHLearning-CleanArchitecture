# ghlearning-cleanarchitecture-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-cleanarchitecture-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-cleanarchitecture-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-cleanarchitecture-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-cleanarchitecture-sample/graph/badge.svg?token=C8QLMXHVIO)](https://codecov.io/gh/gordon-hung/ghlearning-cleanarchitecture-sample)

**English** | [繁體中文](README.zh-TW.md)

A learning project that implements **Clean Architecture** in C#. Clean Architecture is a design approach that improves maintainability, testability and extensibility by separating business logic from infrastructure, so the layers stay loosely coupled and are easy to unit test.

The sample domain contains **Users** (register, login with JWT, query) and **Todo items** (create, complete, delete, query), implemented with CQRS-style MediatR requests.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- MediatR 12 (pipeline behaviors for validation, logging and tracing) and FluentValidation
- Entity Framework Core with MySQL (`Microting.EntityFrameworkCore.MySql`) and snake_case naming conventions
- JWT bearer authentication, permission-based authorization, BCrypt password hashing
- OpenTelemetry (OTLP, Prometheus) and health checks
- xUnit + NSubstitute for tests

## Clean Architecture at a glance

### Core
- **Entities**: the core business objects.
- **Use cases**: the application's business rules that handle user requests.
- **Interfaces**: contracts for services and data stores, used to apply the Dependency Inversion Principle (DIP).

### Application
- **Services**: execute concrete business logic and interact with core entities through interfaces.
- **DTOs**: objects that carry data between layers, typically between the API and the business layer.

### Infrastructure
- Implements interaction with external systems such as databases, web services and the file system.
- Usually contains the database implementation, API clients and third-party integrations.

### Presentation
- The UI or API endpoints that receive requests from users or clients and forward them to the application layer.

### Benefits
- **Decoupling**: core business logic does not depend on frameworks or infrastructure.
- **Testability**: core logic can be unit tested in isolation from external resources.
- **Extensibility**: new services and features can be added without affecting core business rules.

## Project structure

| Project | Layer | Responsibility |
|---|---|---|
| `GHLearning.CleanArchitectureSample.Core` | Core | Entities, domain errors and repository interfaces (`IUserRepository`, `ITodoItemRepository`). No framework dependencies. |
| `GHLearning.CleanArchitectureSample.Application` | Application | Use cases as MediatR commands/queries (`Users/*`, `TodoItems/*`), validators, and pipeline behaviors. Defines abstractions such as `IPasswordHasher`, `ITokenProvider`, `IUserContext`. |
| `GHLearning.CleanArchitectureSample.Infrastructure` | Infrastructure | EF Core persistence, repositories, JWT token provider, password hashing, permission authorization, correlation IDs. |
| `GHLearning.CleanArchitectureSample.SharedKernel` | Shared kernel | Code shared across layers: `Result`, `Error`, `ValidationError`, trace headers, `ISequentialGuidGenerator`. |
| `GHLearning.CleanArchitectureSample.Migrations` | Infrastructure | EF Core `SampleContext`, entity models and configurations, migrations and the design-time `DbContext` factory. |
| `GHLearning.CleanArchitectureSample.WebApi` | Presentation | Controllers (`Users`, `TodoItems`, `Info`), result filters, middleware (correlation, tracing), authentication setup and `Program.cs`. |
| `test/*` | Tests | Isolated tests for the application, infrastructure and Web API layers. No MySQL server is needed. |

Summary:
- **Core** holds the most important and purest business logic.
- **Application** runs the business flows in cooperation with **Core**.
- **Infrastructure** handles every interaction with external systems and implements the interfaces required by **Core** or **Application**.
- **WebApi** handles user input and hands it to the application layer.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a MySQL instance (see `ConnectionStrings:MySql` in `src/GHLearning.CleanArchitectureSample.WebApi/appsettings.json`).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.CleanArchitectureSample.WebApi
```

Swagger UI is available once the Web API is running.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
