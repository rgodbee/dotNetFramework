<#
.SYNOPSIS
    Integration tests for the Temperature Conversion API.

.DESCRIPTION
    Starts the API under IIS Express, exercises it over real HTTP with Pester,
    then stops IIS Express. Run standalone with:

        Invoke-Pester -Path tests/TemperatureConversion.IntegrationTests

    The API project must already be built (bin\ must contain the compiled DLLs)
    before running this suite.
#>

BeforeAll {
    . "$PSScriptRoot/Start-IisExpress.ps1"

    $script:ApiProjectPath = Resolve-Path "$PSScriptRoot/../../src/TemperatureConversion.Api"
    $script:Port = 8081
    $script:BaseUrl = "http://localhost:$script:Port"

    $script:IisExpressProcess = Start-TemperatureApi -ProjectPath $script:ApiProjectPath -Port $script:Port
}

AfterAll {
    if ($script:IisExpressProcess) {
        Stop-TemperatureApi -Process $script:IisExpressProcess
    }
}

Describe "Temperature Conversion API" {

    Context "Converting Fahrenheit to Celsius" {
        It "returns 200 and the correctly converted value" {
            $response = Invoke-RestMethod -Uri "$script:BaseUrl/api/temperature/convert?value=212&from=F" -Method Get

            $response.outputValue | Should -Be 100
            $response.toScale | Should -Be "C"
            $response.fromScale | Should -Be "F"
        }
    }

    Context "Converting Celsius to Fahrenheit" {
        It "returns 200 and the correctly converted value" {
            $response = Invoke-RestMethod -Uri "$script:BaseUrl/api/temperature/convert?value=0&from=C" -Method Get

            $response.outputValue | Should -Be 32
            $response.toScale | Should -Be "F"
            $response.fromScale | Should -Be "C"
        }
    }

    Context "Invalid input" {
        It "returns 400 for an unsupported scale" {
            $statusCode = $null
            try { Invoke-WebRequest -Uri "$script:BaseUrl/api/temperature/convert?value=100&from=K" -Method Get -ErrorAction Stop }
            catch { $statusCode = [int]$_.Exception.Response.StatusCode }

            $statusCode | Should -Be 400
        }

        It "returns 400 for a non-numeric value" {
            $statusCode = $null
            try { Invoke-WebRequest -Uri "$script:BaseUrl/api/temperature/convert?value=abc&from=F" -Method Get -ErrorAction Stop }
            catch { $statusCode = [int]$_.Exception.Response.StatusCode }

            $statusCode | Should -Be 400
        }
    }

    Context "API documentation" {
        It "serves the Swagger UI" {
            $response = Invoke-WebRequest -Uri "$script:BaseUrl/swagger" -Method Get
            $response.StatusCode | Should -Be 200
        }

        It "serves the Swagger JSON document describing the endpoint" {
            $response = Invoke-RestMethod -Uri "$script:BaseUrl/swagger/docs/v1" -Method Get
            $response.paths.'/api/temperature/convert' | Should -Not -BeNullOrEmpty
        }
    }
}
