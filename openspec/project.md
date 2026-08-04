# Project Context

## Purpose
Example/demo repo showing a full CI flow, unit testing, and integration testing for a .NET Framework Web API.

## Tech Stack
- .NET Framework 4.8, SDK-style `.csproj` (`PackageReference`, built via the `dotnet` CLI)
- ASP.NET Web API 2 (`System.Web.Http`), IIS/IIS Express hosted (not OWIN self-host)
- xUnit for unit tests, Moq for mocking, coverlet.collector for code coverage
- Pester (PowerShell) for HTTP-level integration tests; Bruno collection for manual/exploratory API testing
- Swashbuckle.Core for Swagger/OpenAPI docs
- Azure DevOps YAML pipelines (`azure-pipelines.yml`)

## Project Conventions

### Code Style
Standard C# conventions. No comments unless explaining non-obvious "why". Small, focused classes (e.g. conversion logic lives in a service class separate from the HTTP controller).

### Architecture Patterns
SDK-style `net48` projects throughout, even for the classic IIS-hosted Web API project — output is flattened straight into `bin\` (via `OutputPath`) so the project directory doubles as the IIS/IIS Express site root next to `Web.config`/`Global.asax`. Because NuGet install-time PowerShell scripts don't run under `PackageReference`, config/wiring files that packages would normally scaffold (`Web.config`, `Global.asax`, `App_Start/*`) are hand-written.

### Testing Strategy
- Unit tests (xUnit) test pure logic and controllers in isolation (mocked dependencies, no live HTTP).
- Integration tests (Pester) start the real API under IIS Express and assert over real HTTP, covering success and error paths.
- A Bruno collection mirrors the integration cases for manual/exploratory use but is not part of the automated CI gate.

### Git Workflow
Trunk-based on `main`. Non-trivial/new-capability work goes through an OpenSpec change proposal (see `openspec/AGENTS.md`) before implementation.

## Domain Context
This repo currently hosts one example capability: a Fahrenheit<->Celsius temperature conversion endpoint, used purely to demonstrate the CI/testing/docs setup end-to-end.

## Important Constraints
- CI only, intentionally — no deployment/CD stage is included in `azure-pipelines.yml`.
- Requires a Windows agent/machine with the .NET Framework 4.8 targeting pack and IIS Express (bundled with Visual Studio's ASP.NET/web workload).

## External Dependencies
- Azure DevOps (pipeline execution)
- NuGet.org (package restore: Microsoft.AspNet.WebApi.WebHost, Swashbuckle.Core, xunit, coverlet.collector, Moq)
- PowerShell Gallery (Pester module)
