$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

Write-Host "=== Восстановление NuGet-пакетов ==="
dotnet restore .\Warehouse.sln

Write-Host "=== Сборка решения ==="
dotnet build .\Warehouse.sln -c Release --no-restore

Write-Host "=== Запуск unit-тестов ==="
dotnet test .\WarehouseData.Tests\WarehouseData.Tests.csproj -c Release --no-build

Write-Host "=== Запуск WPF-приложения ==="
dotnet run --project .\WarehouseApp\WarehouseApp.csproj -c Release
