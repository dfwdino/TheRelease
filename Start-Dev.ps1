# Releases — Dev Launch Script
# Starts both the API and Web app in separate terminal windows.
# Double-click this file, or run: powershell -ExecutionPolicy Bypass -File Start-Dev.ps1

$root = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "Starting Releases API..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command",
    "cd '$root\src\Releases.Api'; Write-Host 'API - https://localhost:7087' -ForegroundColor Green; dotnet run --launch-profile https"

Start-Sleep -Seconds 2

Write-Host "Starting Releases Web..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command",
    "cd '$root\src\Releases.Web'; Write-Host 'Web - https://localhost:7254' -ForegroundColor Green; dotnet run --launch-profile https"

Write-Host ""
Write-Host "Both projects launching in separate windows." -ForegroundColor Yellow
Write-Host "Open: https://localhost:7254" -ForegroundColor White
