
<#
.SYNOPSIS
    Initializes the AeroPlan development environment.

.DESCRIPTION
    Configures the .NET SDK, development tools, and NuGet
    storage locations for the current PowerShell session.

.EXAMPLE
    . .\scripts\Initialize-Environment.ps1

.NOTES
    This script does not modify system-wide environment variables.
#>

param (
    [string]$DevelopmentRoot = "D:\Development"
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " AeroPlan Development Environment" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Define development paths
$dotnetPath = Join-Path $DevelopmentRoot "dotnet"
$toolsPath = Join-Path $DevelopmentRoot "Tools"
$nugetPath = Join-Path $DevelopmentRoot "NuGet"

# Verify .NET installation
if (-not (Test-Path (Join-Path $dotnetPath "dotnet.exe"))) {
    throw ".NET SDK was not found at $dotnetPath"
}

# Configure .NET environment
$env:DOTNET_ROOT = $dotnetPath
$env:DOTNET_ROOT_X64 = $dotnetPath

# Configure PATH without duplicating entries
$existingPaths = $env:Path -split ";" | Where-Object {
    $_ -and $_ -ne $dotnetPath -and $_ -ne $toolsPath
}

$env:Path = (@($dotnetPath, $toolsPath) + $existingPaths) -join ";"

# Configure NuGet storage
$env:NUGET_PACKAGES = Join-Path $nugetPath "Packages"
$env:NUGET_HTTP_CACHE_PATH = Join-Path $nugetPath "HttpCache"
$env:NUGET_SCRATCH = Join-Path $nugetPath "Temp"
$env:NUGET_PLUGINS_CACHE_PATH = Join-Path $nugetPath "PluginsCache"

# Ensure NuGet directories exist
$directories = @(
    $env:NUGET_PACKAGES
    $env:NUGET_HTTP_CACHE_PATH
    $env:NUGET_SCRATCH
    $env:NUGET_PLUGINS_CACHE_PATH
)

foreach ($directory in $directories) {
    if (-not (Test-Path $directory)) {
        New-Item -ItemType Directory -Path $directory -Force |
            Out-Null
    }
}

# Verify development tools
$sdkVersion = dotnet --version

if ($LASTEXITCODE -ne 0 -or $sdkVersion -notmatch '^10\.') {
    throw "AeroPlan requires the .NET 10 SDK."
}

Write-Host ""
Write-Host ".NET SDK:       $sdkVersion" -ForegroundColor Green
Write-Host ".NET Location:  $env:DOTNET_ROOT"
Write-Host "NuGet Packages: $env:NUGET_PACKAGES"
Write-Host "Tools Location: $toolsPath"

if (Get-Command git -ErrorAction SilentlyContinue) {
    Write-Host "Git:            $(git --version)" -ForegroundColor Green
} else {
    Write-Warning "Git was not found."
}

if (Get-Command dotnet-ef -ErrorAction SilentlyContinue) {
    Write-Host "EF Core:        Available" -ForegroundColor Green
} else {
    Write-Warning "Entity Framework Core tools were not found."
}

Write-Host ""
Write-Host "AeroPlan development environment initialized." -ForegroundColor Green
Write-Host ""
