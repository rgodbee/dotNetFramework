## 1. API Project
- [x] 1.1 Create `TemperatureConversion.sln` and `src/TemperatureConversion.Api` (SDK-style, net48, `Library` output, bin-deploy layout for IIS)
- [x] 1.2 Implement `ITemperatureConversionService`/`TemperatureConversionService` (F<->C conversion logic)
- [x] 1.3 Implement `TemperatureController` with `GET /api/temperature/convert`, including validation and error responses
- [x] 1.4 `Global.asax`/`Global.asax.cs` + `WebApiConfig.cs` (routes, JSON formatter) + `Web.config` (handlers, compilation/httpRuntime targetFramework, binding redirects)
- [x] 1.5 Wire Swashbuckle.Core Swagger + Swagger UI from `Application_Start`

## 2. Unit Tests
- [x] 2.1 Create `tests/TemperatureConversion.UnitTests` (SDK-style net48, xunit + xunit.runner.visualstudio + coverlet.collector)
- [x] 2.2 Unit tests for `TemperatureConversionService` (round-trip, boundary values, rounding)
- [x] 2.3 Unit tests for `TemperatureController` (mocked service, success + validation-error paths)

## 3. Integration Tests
- [x] 3.1 Create `tests/TemperatureConversion.IntegrationTests` Pester test file(s) covering endpoint success/error cases and Swagger availability
- [x] 3.2 Create a small Bruno collection under `bruno/TemperatureConversion` mirroring the same cases for manual use
- [x] 3.3 Local helper script(s) to start/stop `iisexpress.exe` hosting the API for integration test runs

## 4. Pipeline (CI only, no CD)
- [x] 4.1 Write `azure-pipelines.yml`: restore/build stage
- [x] 4.2 Unit test stage with coverage collection (coverlet + reportgenerator) and `PublishCodeCoverageResults@2`
- [x] 4.3 Integration test stage: start `iisexpress.exe`, run Pester, publish NUnit results, stop process
- [x] 4.4 Test result publishing (`PublishTestResults@2`) for both suites; no deployment/release stage

## 5. Docs & Wrap-up
- [x] 5.1 Update `README.md` with project layout, how to run the API locally, how to run unit/integration tests, and how the pipeline works
- [x] 5.2 Build solution and run unit tests locally to confirm everything compiles and passes
- [x] 5.3 Validate this OpenSpec change (`openspec validate add-temperature-conversion-api --strict`) and archive after implementation is confirmed
