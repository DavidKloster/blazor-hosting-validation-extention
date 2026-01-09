#!/bin/bash

echo "======================================"
echo "Starting Blazor WASM + API with Docker"
echo "======================================"
echo ""

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "? Docker is not running. Please start Docker Desktop."
    exit 1
fi

echo "? Docker is running"
echo ""

# Build and start services
echo "Building and starting services..."
docker-compose up -d --build

# Wait for services to be ready
echo ""
echo "Waiting for services to start..."
sleep 5

# Check if services are running
if docker-compose ps | grep -q "Up"; then
    echo ""
    echo "======================================"
    echo "? Services are running!"
    echo "======================================"
    echo ""
    echo "?? Blazor WASM Client: http://localhost:5000"
    echo "?? API Server:         http://localhost:5079"
    echo ""
    echo "To view logs:          docker-compose logs -f"
    echo "To stop services:      docker-compose down"
    echo ""
else
    echo ""
    echo "? Failed to start services. Check logs with:"
    echo "   docker-compose logs"
fi
