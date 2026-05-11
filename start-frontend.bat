@echo off
setlocal
cd /d "%~dp0ElectronicsStore.Frontend"
echo Starting Pochti-darom frontend on http://127.0.0.1:5173/
echo.
npm.cmd run dev
echo.
echo Frontend server stopped. Press any key to close this window.
pause >nul
