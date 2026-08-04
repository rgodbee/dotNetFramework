# api-integration-testing Specification

## Purpose
TBD - created by archiving change add-temperature-conversion-api. Update Purpose after archive.
## Requirements
### Requirement: HTTP-level Integration Test Suite
The repo SHALL include an automated integration test suite that starts the API under IIS Express and exercises it over real HTTP, verifying end-to-end behavior of the conversion endpoint (success and error cases) and the Swagger endpoint's availability.

#### Scenario: Integration suite runs against a live IIS Express instance
- **WHEN** the integration test suite is executed
- **THEN** it starts `iisexpress.exe` hosting the API project, waits for it to become healthy, runs HTTP requests against it with Pester assertions, and stops the IIS Express process afterward regardless of test outcome

#### Scenario: Integration suite produces CI-consumable results
- **WHEN** the integration test suite finishes
- **THEN** it emits results in NUnit XML format suitable for publishing via Azure DevOps `PublishTestResults@2`

### Requirement: Manual API Exploration Collection
The repo SHALL include a Bruno collection covering the conversion endpoint's success and error cases, for manual/exploratory use outside of CI.

#### Scenario: Developer explores the API manually
- **WHEN** a developer opens the Bruno collection against a locally running instance of the API
- **THEN** they can execute pre-built requests covering Fahrenheit-to-Celsius, Celsius-to-Fahrenheit, and invalid-input cases

