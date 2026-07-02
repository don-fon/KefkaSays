Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
    openspec validate build-kefka-timeline-overlay --strict --no-interactive
    dotnet build .\KefkaSays.slnx
}
finally {
    Pop-Location
}
