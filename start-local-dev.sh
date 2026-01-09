#!/bin/bash

echo "======================================"
echo "Starting Blazor WASM + API (Local Dev)"
echo "======================================"
echo ""
echo "This will start both projects with HTTP profiles to avoid CORS issues."
echo ""
echo "Press Ctrl+C to stop all services."
echo ""

# Function to cleanup on exit
cleanup() {
    echo ""
    echo "Stopping services..."
    kill $API_PID 2>/dev/null
    kill $WASM_PID 2>/dev/null
    exit 0
}

trap cleanup EXIT INT TERM

# Start API Server
echo "Starting API Server..."
cd ErrorProducingResourceServer
dotnet run --launch-profile http &
API_PID=$!
cd ..

# Wait for API to start
sleep 3

# Start WASM Client
echo "Starting Blazor WASM Client..."
cd WAMSMSM
dotnet run --launch-profile http &
WASM_PID=$!
cd ..

# Wait a bit for services to start
sleep 2

echo ""
echo "======================================"
echo "? Both services are running!"
echo "======================================"
echo ""
echo "?? API Server:         http://localhost:5079"
echo "?? Blazor WASM Client: http://localhost:5000"
echo ""
echo "Press Ctrl+C to stop all services"
echo ""

# Wait for user interrupt
wait
