@echo off
echo ======================================
echo Starting Blazor WASM + API with Docker
echo ======================================
echo.

REM Check if Docker is running
docker info >nul 2>&1
if errorlevel 1 (
    echo X Docker is not running. Please start Docker Desktop.
    pause
    exit /b 1
)

echo [?] Docker is running
echo.

REM Build and start services
echo Building and starting services...
docker-compose up -d --build

REM Wait for services to be ready
echo.
echo Waiting for services to start...
timeout /t 5 /nobreak >nul

REM Check if services are running
docker-compose ps | findstr "Up" >nul
if errorlevel 1 (
    echo.
    echo ======================================
    echo X Failed to start services. Check logs with:
    echo    docker-compose logs
    echo ======================================
) else (
    echo.
    echo ======================================
    echo [?] Services are running!
    echo ======================================
    echo.
    echo [??] Blazor WASM Client: http://localhost:5000
    echo [??] API Server:         http://localhost:5079
    echo.
    echo To view logs:          docker-compose logs -f
    echo To stop services:      docker-compose down
    echo.
)

pause
