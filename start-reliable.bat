@echo off
echo ========================================
echo Starting Smart Grocery Backend System
echo ========================================
echo.

:: Check Docker
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: Docker is not running!
    pause
    exit /b 1
)

echo Starting Docker services (PostgreSQL + pgAdmin)...
docker-compose up -d postgres_db pgadmin

echo Waiting for database services to start...
timeout /t 10 /nobreak >nul

echo Starting AI Service locally...
start "Smart Grocery AI Service" cmd /k "cd /d ai-service && venv\Scripts\activate && uvicorn main:app --host 0.0.0.0 --port 8000"

echo Waiting for AI Service to start...
timeout /t 5 /nobreak >nul

echo Starting .NET API...
start "Smart Grocery API" cmd /k "cd /d SmartGrocery.API\SmartGrocery.API && dotnet run"

echo Waiting for API to start...
timeout /t 5 /nobreak >nul

echo Starting Frontend...
start "Smart Grocery Frontend" cmd /k "cd /d frontend && npm run dev"

echo.
echo ========================================
echo All services started successfully!
echo ========================================
echo.
echo Frontend: http://localhost:5174
echo API: http://localhost:5023
echo AI Service: http://localhost:8000
echo.
pause
