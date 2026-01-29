param(
    [switch]$NoDocker
param(
    [switch]$NoDocker
)

$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Set-Location $root

Write-Host "Restoring and building project..."
dotnet restore "src/SentimentApi"
dotnet build "src/SentimentApi" -c Release

Write-Host "Running tests..."
dotnet test "tests/SentimentApi.Tests" -c Release

if (-not $NoDocker) {
    Write-Host "Starting Docker (docker-compose or docker compose)..."
    if (Get-Command docker-compose -ErrorAction SilentlyContinue) {
        docker-compose up --build
    } elseif (Get-Command docker -ErrorAction SilentlyContinue) {
        docker compose up --build
    } else {
        Write-Host "Neither 'docker-compose' nor 'docker' found in PATH. Skipping Docker step."
    }
} else {
    Write-Host "Skipping Docker as requested."
}