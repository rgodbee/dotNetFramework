# temperature-conversion-api Specification

## Purpose
TBD - created by archiving change add-temperature-conversion-api. Update Purpose after archive.
## Requirements
### Requirement: Temperature Conversion Endpoint
The API SHALL expose an HTTP GET endpoint at `/api/temperature/convert` that converts a numeric temperature value between Fahrenheit and Celsius based on request parameters `value` (decimal) and `from` (`F` or `C`, case-insensitive).

#### Scenario: Convert Fahrenheit to Celsius
- **WHEN** a client sends `GET /api/temperature/convert?value=212&from=F`
- **THEN** the API returns `200 OK` with a JSON body whose `outputValue` is `100` and `toScale` is `C`

#### Scenario: Convert Celsius to Fahrenheit
- **WHEN** a client sends `GET /api/temperature/convert?value=0&from=C`
- **THEN** the API returns `200 OK` with a JSON body whose `outputValue` is `32` and `toScale` is `F`

#### Scenario: Invalid scale is rejected
- **WHEN** a client sends `GET /api/temperature/convert?value=100&from=K`
- **THEN** the API returns `400 Bad Request` with an error message indicating `from` must be `F` or `C`

#### Scenario: Non-numeric value is rejected
- **WHEN** a client sends `GET /api/temperature/convert?value=abc&from=F`
- **THEN** the API returns `400 Bad Request` with an error message indicating `value` must be numeric

### Requirement: Conversion Logic Isolation
The conversion math SHALL live in a service class independent of the HTTP controller, so it can be unit tested without an HTTP host.

#### Scenario: Service converts without an HTTP context
- **WHEN** `ITemperatureConversionService.Convert(value, fromScale)` is called directly in a unit test
- **THEN** it returns the correctly converted value and target scale with no dependency on `System.Web` or OWIN

