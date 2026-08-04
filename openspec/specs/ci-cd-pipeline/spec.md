# ci-cd-pipeline Specification

## Purpose
TBD - created by archiving change add-temperature-conversion-api. Update Purpose after archive.
## Requirements
### Requirement: Azure DevOps Build and Test Pipeline
The repo SHALL include an `azure-pipelines.yml` that restores and builds the solution, runs the xUnit unit tests, and runs the integration test suite against a running instance of the API, on a Windows hosted agent.

#### Scenario: Pipeline builds the solution
- **WHEN** the pipeline runs on a commit
- **THEN** it restores NuGet packages and builds `TemperatureConversion.sln` in `Release` configuration, failing the run if the build fails

#### Scenario: Pipeline runs unit and integration tests
- **WHEN** the build stage succeeds
- **THEN** the pipeline runs the xUnit unit tests and the Pester integration tests, publishing results for both to the Azure DevOps Tests tab, and fails the run on any test failure

### Requirement: Published Code Coverage
The pipeline SHALL collect code coverage from the unit test run and publish a Cobertura coverage report visible in the Azure DevOps build summary.

#### Scenario: Coverage report is attached to the build
- **WHEN** the unit test stage completes
- **THEN** the pipeline generates a Cobertura coverage report and publishes it with `PublishCodeCoverageResults@2`, making a coverage summary visible on the build summary page

