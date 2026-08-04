# DotNetFramework — Temperature Conversion API

Example repo demonstrating a CI flow, unit testing, and integration testing
for a .NET Framework Web API: build, xUnit unit tests with code coverage, and
HTTP-level integration tests, wired up in an Azure DevOps YAML pipeline.

## What it does

A single endpoint converts a temperature value between Fahrenheit and
Celsius:

```
GET /api/temperature/convert?value={decimal}&from={F|C}
```

- `value` — the numeric temperature to convert
- `from` — `F` (Fahrenheit) or `C` (Celsius), case-insensitive; the API
  converts to the other scale

```json
// GET /api/temperature/convert?value=212&from=F
{ "inputValue": 212.0, "fromScale": "F", "outputValue": 100.0, "toScale": "C" }
```

Invalid `from` values or non-numeric `value` return `400 Bad Request` with a
JSON error body.

## Project layout

```
src/TemperatureConversion.Api/       IIS-hosted ASP.NET Web API 2 (.NET Framework 4.8)
tests/TemperatureConversion.UnitTests/       xUnit unit tests (service + controller)
tests/TemperatureConversion.IntegrationTests/  Pester integration tests (run over real HTTP)
bruno/TemperatureConversion/         Bruno collection for manual/exploratory API testing
azure-pipelines.yml                  Azure DevOps CI pipeline (build, test, coverage)
```

### Architecture notes

- The API is a **classic IIS-hosted** ASP.NET Web API 2 project
  (`System.Web.Http`, `Global.asax`) — not OWIN self-host. It uses an
  SDK-style `.csproj` with `PackageReference` (not `packages.config`), with
  build output flattened directly into `bin\` next to `Web.config` and
  `Global.asax` so the project directory itself is a valid IIS/IIS Express
  site root.
- Because `PackageReference` restore doesn't run NuGet packages'
  install-time PowerShell scripts, `Web.config`, `Global.asax`, route
  configuration, and Swagger wiring are hand-written rather than
  NuGet-scaffolded (see `src/TemperatureConversion.Api/App_Start`).
- Swagger/OpenAPI docs are provided by `Swashbuckle.Core`, wired manually
  from `Application_Start`.
- This repo is **CI only** — the pipeline builds, tests, and reports
  coverage; there is no deployment/CD stage.

See `openspec/changes/add-temperature-conversion-api/` (or, once archived,
`openspec/specs/`) for the full set of design decisions and requirements
behind this setup.

## Running the API locally

Requires the .NET SDK and IIS Express (installed with Visual Studio's
ASP.NET/web workload).

```powershell
dotnet build src/TemperatureConversion.Api/TemperatureConversion.Api.csproj -c Release

& "C:\Program Files\IIS Express\iisexpress.exe" /path:"src\TemperatureConversion.Api" /port:8081
```

Then browse:
- `http://localhost:8081/api/temperature/convert?value=212&from=F`
- `http://localhost:8081/swagger` — interactive Swagger UI
- `http://localhost:8081/swagger/docs/v1` — raw OpenAPI/Swagger JSON

## Running the tests

**Unit tests (xUnit):**

```powershell
dotnet test tests/TemperatureConversion.UnitTests/TemperatureConversion.UnitTests.csproj --collect:"XPlat Code Coverage"
```

**Integration tests (Pester, against a live IIS Express instance):**

```powershell
dotnet build src/TemperatureConversion.Api/TemperatureConversion.Api.csproj -c Release
Install-Module Pester -RequiredVersion 5.6.1 -Scope CurrentUser -Force -SkipPublisherCheck  # if not already installed
Invoke-Pester -Path tests/TemperatureConversion.IntegrationTests
```

The suite starts IIS Express against the built API, runs HTTP assertions
against the conversion endpoint (success and error cases) and the Swagger
endpoints, then stops IIS Express — no manual setup or teardown needed.

**Manual/exploratory testing (Bruno):** open `bruno/TemperatureConversion`
in [Bruno](https://www.usebruno.com/) with the API running locally on port
8081. This collection mirrors the same cases as the Pester suite but is not
part of the automated CI gate.

## CI pipeline

`azure-pipelines.yml` runs on pushes/PRs to `main` on a `windows-latest`
hosted agent, in three stages:

1. **Build** — `dotnet restore` + `dotnet build` for the whole solution.
2. **Unit Tests & Coverage** — runs the xUnit suite via `dotnet test` with
   `coverlet.collector`, merges/report-generates the Cobertura coverage into
   an HTML report (published as the `CoverageReport` build artifact) and
   publishes a coverage summary to the build via `PublishCodeCoverageResults@2`.
3. **Integration Tests** — builds the API, starts it under IIS Express, runs
   the Pester suite, and publishes NUnit-format results to the Tests tab.

Both test stages run in parallel once the build succeeds. There is no
deployment stage — this pipeline is scoped to CI only.
