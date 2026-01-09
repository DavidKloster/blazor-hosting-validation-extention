@echo off
echo ======================================
echo Starting Blazor WASM + API (Local Dev)
echo ======================================
echo.
echo This will start both projects with HTTP profiles to avoid CORS issues.
echo.
echo Press Ctrl+C in either window to stop that service.
echo.
pause

REM Start API in new window
start "API Server - http://localhost:5079" cmd /k "cd ErrorProducingResourceServer && dotnet run --launch-profile http"

REM Wait a moment for API to start
timeout /t 3 /nobreak >nul

REM Start WASM Client in new window
start "Blazor WASM - http://localhost:5000" cmd /k "cd WAMSMSM && dotnet run --launch-profile http"

echo.
echo ======================================
echo [?] Both services are starting...
echo ======================================
echo.
echo [??] API Server:         http://localhost:5079
echo [??] Blazor WASM Client: http://localhost:5000
echo.
echo Two command windows will open. Close them to stop the services.
echo.
pause
