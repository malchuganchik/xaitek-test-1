@echo off
setlocal
cd /d "%~dp0"
echo Starting Pochti-darom API on http://127.0.0.1:5080/
echo PostgreSQL: localhost:5433, database pochti_darom
echo.
dotnet run --project ElectronicsStore.API\ElectronicsStore.API.csproj --urls http://127.0.0.1:5080
echo.
echo Backend server stopped. Press any key to close this window.
pause >nul
