# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-cleanarchitecture**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-cleanarchitecture`
- Solution: `GHLearning.CleanArchitecture.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `GHLearning.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/GHLearning.CleanArchitecture.Application/GHLearning.CleanArchitecture.Application.csproj` (library/app)
  - `src/GHLearning.CleanArchitecture.Core/GHLearning.CleanArchitecture.Core.csproj` (library/app)
  - `src/GHLearning.CleanArchitecture.Infrastructure/GHLearning.CleanArchitecture.Infrastructure.csproj` (library/app)
  - `src/GHLearning.CleanArchitecture.Migrations/GHLearning.CleanArchitecture.Migrations.csproj` (library/app)
  - `src/GHLearning.CleanArchitecture.SharedKernel/GHLearning.CleanArchitecture.SharedKernel.csproj` (library/app)
  - `src/GHLearning.CleanArchitecture.WebApi/GHLearning.CleanArchitecture.WebApi.csproj` (web)
  - `test/GHLearning.CleanArchitecture.ApplicationTests/GHLearning.CleanArchitecture.ApplicationTests.csproj` (tests)
  - `test/GHLearning.CleanArchitecture.InfrastructureTests/GHLearning.CleanArchitecture.InfrastructureTests.csproj` (tests)
  - `test/GHLearning.CleanArchitecture.WebApiTests/GHLearning.CleanArchitecture.WebApiTests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real MySQL database, OpenTelemetry collector or any other external service. Replace clients with substitutes or in-memory implementations, and start the app through `IsolatedAppFactory`. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes.
- **MediatR is pinned to 12.x**, the last Apache-2.0 release. Do not upgrade to 13+ (commercial licence).
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
