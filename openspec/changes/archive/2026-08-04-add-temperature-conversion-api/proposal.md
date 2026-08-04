# Change: Add Temperature Conversion API with full CI/CD demo

## Why
The repo needs a self-contained example that demonstrates a .NET Framework Web API, xUnit unit tests, integration tests, an Azure DevOps YAML pipeline with code coverage, and API documentation — used to showcase a complete CI/CD flow for a .NET Framework project.

## What Changes
- Add an IIS-hosted classic ASP.NET Web API 2 project (`System.Web.Http`, hostable via IIS Express or IIS) on .NET Framework 4.8 with a temperature conversion endpoint (Fahrenheit -> Celsius and Celsius -> Fahrenheit).
- Add an xUnit unit test project covering the conversion logic and controller behavior.
- Add PowerShell/Pester integration tests that exercise the running API over HTTP (via IIS Express), plus a companion Bruno collection for manual/exploratory testing.
- Add Swashbuckle-based Swagger/OpenAPI documentation (Swagger UI) exposed by the API.
- Add an Azure DevOps **CI-only** YAML pipeline (`azure-pipelines.yml`) that restores, builds, runs unit tests with code coverage (Cobertura via coverlet + reportgenerator, published via `PublishCodeCoverageResults@2`), runs the integration test suite against the IIS Express-hosted API, and publishes test results. No deployment/CD stage is included — out of scope for this demo.

## Impact
- Affected specs: `temperature-conversion-api` (new), `api-integration-testing` (new), `api-documentation` (new), `ci-cd-pipeline` (new)
- Affected code: new `src/TemperatureConversion.Api`, `tests/TemperatureConversion.UnitTests`, `tests/TemperatureConversion.IntegrationTests`, `bruno/TemperatureConversion`, `TemperatureConversion.sln`, `azure-pipelines.yml`
- No existing capabilities are modified; this is a green-field addition.
