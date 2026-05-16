@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo === Восстановление NuGet-пакетов ===
dotnet restore Warehouse.sln
if errorlevel 1 goto error

echo === Сборка решения ===
dotnet build Warehouse.sln -c Release --no-restore
if errorlevel 1 goto error

echo === Запуск unit-тестов ===
dotnet test WarehouseData.Tests\WarehouseData.Tests.csproj -c Release --no-build
if errorlevel 1 goto error

echo === Запуск WPF-приложения ===
dotnet run --project WarehouseApp\WarehouseApp.csproj -c Release
exit /b 0

:error
echo.
echo ОШИБКА: команда завершилась неуспешно.
pause
exit /b 1
