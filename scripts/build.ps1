Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Invoke-Checked {
    param(
        [Parameter(Mandatory = $true)]
        [string] $Command,
        [Parameter(ValueFromRemainingArguments = $true)]
        [string[]] $Arguments
    )

    & $Command @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Command failed with exit code $LASTEXITCODE."
    }
}

Push-Location $PSScriptRoot\..
try {
    Get-ChildItem .\openspec\changes -Directory | Where-Object { $_.Name -ne "archive" } | ForEach-Object {
        Invoke-Checked openspec validate $_.Name --strict --no-interactive
    }
    Invoke-Checked dotnet build .\KefkaSays.slnx
}
finally {
    Pop-Location
}
