<#
.SYNOPSIS
    Helper functions to start/stop the Temperature Conversion API under IIS Express
    for integration testing.
#>

function Get-IisExpressPath {
    $candidates = @(
        "${env:ProgramFiles}\IIS Express\iisexpress.exe",
        "${env:ProgramFiles(x86)}\IIS Express\iisexpress.exe"
    )

    foreach ($candidate in $candidates) {
        if (Test-Path $candidate) {
            return $candidate
        }
    }

    throw "iisexpress.exe was not found. Install IIS Express (bundled with Visual Studio's ASP.NET workload) to run integration tests."
}

function Start-TemperatureApi {
    param(
        [Parameter(Mandatory = $true)][string]$ProjectPath,
        [Parameter(Mandatory = $true)][int]$Port,
        [int]$TimeoutSeconds = 30
    )

    if (-not (Test-Path "$ProjectPath\bin\TemperatureConversion.Api.dll")) {
        throw "API is not built. Run 'dotnet build src/TemperatureConversion.Api' before running integration tests."
    }

    $iisExpress = Get-IisExpressPath
    $process = Start-Process -FilePath $iisExpress -ArgumentList "/path:`"$ProjectPath`" /port:$Port" -PassThru -WindowStyle Hidden

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    $healthy = $false
    while ((Get-Date) -lt $deadline) {
        try {
            $response = Invoke-WebRequest -Uri "http://localhost:$Port/api/temperature/convert?value=0&from=C" -Method Get -UseBasicParsing -TimeoutSec 5
            if ($response.StatusCode -eq 200) {
                $healthy = $true
                break
            }
        }
        catch {
            Start-Sleep -Milliseconds 500
        }
    }

    if (-not $healthy) {
        Stop-TemperatureApi -Process $process
        throw "API did not become healthy on port $Port within $TimeoutSeconds seconds."
    }

    return $process
}

function Stop-TemperatureApi {
    param(
        [Parameter(Mandatory = $true)]$Process
    )

    if ($Process -and -not $Process.HasExited) {
        Stop-Process -Id $Process.Id -Force -ErrorAction SilentlyContinue
    }
}
