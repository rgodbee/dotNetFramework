## Context
This repo is an example/demo used to showcase a CI/CD flow, unit testing, and integration testing for a .NET Framework Web API. There is no existing code — this is a green-field scaffold, but it still needs a real architectural decision because ".NET Framework Web API" can mean IIS-hosted `System.Web.Http` or OWIN self-hosted, and that choice drives how CI can realistically start the API to run integration tests.

## Goals / Non-Goals
- Goals: runnable API with a temperature conversion endpoint; xUnit unit tests; HTTP-level integration tests; Swagger docs; an Azure DevOps YAML pipeline that builds, tests, measures coverage, and publishes results — all without requiring IIS on the build agent.
- Non-Goals: authentication, persistence, multiple environments/deployment stages, containerization.

## Decisions

- **Decision: IIS-hosted classic ASP.NET Web API 2 (`System.Web.Http` + `Microsoft.AspNet.WebApi.WebHost`), hosted via IIS Express.**
  Per explicit direction: the site is IIS-hosted, not OWIN self-host. `Global.asax` boots `GlobalConfiguration.Configure(WebApiConfig.Register)`. Locally and in CI, the project directory doubles as the IIS site physical path (it contains `Web.config`, `Global.asax`, and a bin-deploy `bin\` output folder), so it can be hosted ad hoc with `iisexpress.exe /path:<projectDir> /port:<port>` — no `applicationhost.config` or full IIS install needed, which keeps CI simple while still being true IIS hosting (IIS Express uses the same `System.Web` pipeline as full IIS).

- **Decision: SDK-style `.csproj` (`<Project Sdk="Microsoft.NET.Sdk">`) targeting `net48` for every project, using `PackageReference`, not the legacy `packages.config`/non-SDK format.**
  Alternatives considered: classic MSBuild project format (more "traditional" .NET Framework, and what Visual Studio's "ASP.NET Web Application" template generates). Rejected because SDK-style projects let the whole solution restore/build through the plain `dotnet` CLI, and let `dotnet test` + `coverlet.collector` produce Cobertura coverage directly. Trade-off: NuGet packages that rely on install-time PowerShell (`install.ps1`) to drop `App_Start` files or transform `Web.config` (e.g. classic `Swashbuckle`, `Microsoft.AspNet.WebApi.WebHost`'s scaffolding) do **not** run under `PackageReference`/`dotnet restore` — so `Web.config`, `Global.asax`, `WebApiConfig.cs`, and the Swagger wiring are hand-written in this repo instead of NuGet-scaffolded. The csproj sets `BaseOutputPath` to a plain `bin\` (no `Debug\net48\` subfolder, no target-framework/RID suffix) so the build output lands where IIS/IIS Express expects it, next to `Web.config`/`Global.asax`.

- **Decision: xUnit (`xunit`, `xunit.runner.visualstudio`) for unit tests, run via `dotnet test`.**
  Matches the user's explicit requirement. Unit tests cover the pure conversion logic (`ITemperatureConversionService`) and the controller in isolation (mocked service, no live HTTP).

- **Decision: Coverage via `coverlet.collector` + `dotnet test --collect:"XPlat Code Coverage"`, merged/reported with the `reportgenerator` global tool, published with `PublishCodeCoverageResults@2`.**
  Alternatives considered: OpenCover (legacy, needed for non-SDK-style projects — not needed here since projects are SDK-style).

- **Decision: Integration tests as Pester (PowerShell) tests, run against the API hosted by IIS Express; a small Bruno collection is included as a companion for manual/exploratory testing.**
  Reasoning: the user allowed either Bruno or PowerShell. Pester is chosen as the CI-enforced gate because it runs natively on windows hosted agents with no extra tool installs and produces NUnit-format results `PublishTestResults@2` can render in the Azure DevOps Tests tab. Bruno is included for humans exploring the API but is not part of the automated pipeline gate.

- **Decision: Swagger via `Swashbuckle.Core` (host-agnostic), wired manually via `httpConfig.EnableSwagger().EnableSwaggerUi()` called from `Global.asax.Application_Start`.**
  Alternatives considered: the classic `Swashbuckle` package — its value-add over `Swashbuckle.Core` is purely the `install.ps1`-generated `App_Start/SwaggerConfig.cs` scaffolding, which (per the PackageReference decision above) doesn't run anyway. `Swashbuckle.Core` + a hand-written config call gives the same runtime behavior (`GET /swagger`, `GET /swagger/docs/v1`) against `GlobalConfiguration.Configuration`.

- **Decision: CI only — no CD/deployment stage.**
  Per explicit direction, `azure-pipelines.yml` covers restore/build/unit-test/coverage/integration-test only. No App Service deploy, no release stage, no artifact publish beyond what's needed for the Tests/coverage tabs. This is called out in the pipeline comments and the README so it reads as an intentional scope boundary, not a missing piece.

- **API surface**: `GET /api/temperature/convert?value={decimal}&from={F|C}` returns the value converted to the other scale as JSON (`{ inputValue, fromScale, outputValue, toScale }`). Invalid `from` or non-numeric `value` returns `400` with an error body.

## Risks / Trade-offs
- Hand-writing `Web.config`/`Global.asax`/binding redirects (instead of relying on NuGet scaffolding) is more manual, but is more transparent for an example/teaching repo and avoids a `PackageReference` vs. `packages.config` mismatch.
- IIS Express ad hoc hosting (`/path:`/`/port:`) requires IIS Express to be present on the build/dev machine. It ships with the ASP.NET/web workload on `windows-latest` hosted agents and any dev box with Visual Studio; it is not installed by the `dotnet` SDK alone.
- SDK-style `net48` projects require the .NET Framework 4.8 targeting pack on the build/dev machine (present on `windows-latest` hosted agents and any dev box with VS Build Tools).

## Migration Plan
N/A — green-field addition, nothing to migrate.

## Open Questions
None — proceeding with the decisions above; flagged to the user for approval before implementation.
