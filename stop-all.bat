@echo off
echo ========================================
echo Stopping Smart Grocery Backend System
echo ========================================
echo.

:: Останавливаем Docker Compose
echo Stopping Docker services...
docker-compose down

:: Закрываем процессы .NET API
echo.
echo Stopping .NET API processes...
taskkill /f /im SmartGrocery.API.exe >nul 2>&1

:: Закрываем процессы Node.js (Frontend)
echo Stopping Frontend processes...
taskkill /f /im node.exe >nul 2>&1

echo.
echo ========================================
echo All services stopped successfully!
echo ========================================
echo.
pause
