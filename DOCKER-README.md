# Docker Compose Setup

## Overview

This Docker Compose configuration runs both the ErrorProducingResourceServer API and the WAMSMSM Blazor WebAssembly client in containers.

## Services

### 1. **errorproducingresourceserver** (API)
- **Image**: ASP.NET Core 10.0
- **Ports**: 
  - HTTP: 5079 (host) ? 8080 (container)
  - HTTPS: 5080 (host) ? 8081 (container)
- **Environment**: Development
- **Purpose**: Backend API with FluentValidation and RFC 7807 Problem Details

### 2. **wamsmsm** (Blazor WASM)
- **Image**: nginx:alpine with Blazor WASM static files
- **Ports**: 
  - HTTP: 5000 (host) ? 80 (container)
- **Purpose**: Blazor WebAssembly client application
- **Dependencies**: Requires `errorproducingresourceserver` to be running

## Configuration Files

### docker-compose.yml
Main compose file defining both services and their build contexts.

### docker-compose.override.yml
Development-specific overrides including:
- Port mappings
- Environment variables
- Volume mounts for user secrets and HTTPS certificates

### Dockerfiles

#### ErrorProducingResourceServer/Dockerfile
- Multi-stage build (base, build, publish, final)
- Based on `mcr.microsoft.com/dotnet/aspnet:10.0`
- Exposes ports 8080 (HTTP) and 8081 (HTTPS)

#### WAMSMSM/Dockerfile
- Multi-stage build (build, publish, final)
- Build stage: `mcr.microsoft.com/dotnet/sdk:10.0`
- Runtime stage: `nginx:alpine`
- Serves static Blazor WASM files via nginx
- Uses Docker-specific appsettings for API base address

### WAMSMSM/nginx.conf
Nginx configuration for serving Blazor WASM:
- Serves files from `/usr/share/nginx/html`
- Enables WASM MIME type support
- Enables gzip compression
- Adds CORS headers
- Fallback routing to `index.html` for SPA

## Network Configuration

### API Base Address
The WASM client uses different API addresses based on environment:

| Environment | Configuration File | API Base Address |
|-------------|-------------------|------------------|
| Local Development | `appsettings.Development.json` | `http://localhost:5079` |
| Docker | `appsettings.Docker.json` | `http://errorproducingresourceserver:8080` |

### CORS Configuration
The API is configured to accept requests from:
- `http://localhost:5000` (local WASM dev)
- `http://wamsmsm` (Docker internal)
- `http://wamsmsm:80` (Docker internal with port)

## Running the Application

### Prerequisites
- Docker Desktop installed
- .NET 10 SDK (for local development)

### Start All Services

```bash
# From the solution root directory
docker-compose up -d
```

This will:
1. Build the API container
2. Build the Blazor WASM container
3. Start both services
4. Create a Docker network for inter-service communication

### Access the Applications

- **Blazor WASM Client**: http://localhost:5000
- **API**: http://localhost:5079
- **API Swagger/OpenAPI** (Dev only): http://localhost:5079/openapi/v1.json

### View Logs

```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f wamsmsm
docker-compose logs -f errorproducingresourceserver
```

### Stop Services

```bash
docker-compose down
```

### Rebuild After Code Changes

```bash
# Rebuild and restart
docker-compose up -d --build

# Rebuild specific service
docker-compose up -d --build wamsmsm
```

## Development Workflow

### Local Development (Without Docker)

1. **Start API**:
   ```bash
   cd ErrorProducingResourceServer
   dotnet run
   ```

2. **Start Blazor WASM**:
   ```bash
   cd WAMSMSM
   dotnet run
   ```

The WASM app will use `appsettings.Development.json` which points to `http://localhost:5079`.

### Docker Development

1. **Start with Docker Compose**:
   ```bash
   docker-compose up -d
   ```

The WASM app will use `appsettings.Docker.json` which points to `http://errorproducingresourceserver:8080`.

## Troubleshooting

### WASM App Cannot Reach API

**Issue**: Network errors when submitting form

**Solutions**:
1. Check that both containers are running:
   ```bash
   docker-compose ps
   ```

2. Verify CORS is enabled in API `Program.cs`

3. Check API logs:
   ```bash
   docker-compose logs errorproducingresourceserver
   ```

4. Verify API base address in WASM container:
   ```bash
   docker-compose exec wamsmsm cat /usr/share/nginx/html/appsettings.json
   ```

### WASM Files Not Loading

**Issue**: 404 errors or blank page

**Solutions**:
1. Verify nginx is serving files:
   ```bash
   docker-compose exec wamsmsm ls -la /usr/share/nginx/html
   ```

2. Check nginx logs:
   ```bash
   docker-compose logs wamsmsm
   ```

3. Verify MIME types for `.wasm` files in nginx.conf

### Port Conflicts

**Issue**: Port already in use

**Solutions**:
1. Change port mappings in `docker-compose.override.yml`
2. Stop conflicting services on host machine
3. Check what's using the port:
   ```bash
   netstat -ano | findstr :5000
   ```

## Production Considerations

### Security
- [ ] Use HTTPS for both services
- [ ] Configure proper CORS origins (not wildcard)
- [ ] Use secrets management for sensitive data
- [ ] Disable development features (OpenAPI, detailed errors)

### Performance
- [ ] Enable nginx caching
- [ ] Use CDN for static assets
- [ ] Configure health checks
- [ ] Set resource limits in docker-compose

### Example Production Override

Create `docker-compose.prod.yml`:

```yaml
services:
  errorproducingresourceserver:
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=https://+:443
    ports:
      - "443:443"

  wamsmsm:
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
    ports:
      - "80:80"
```

Run with:
```bash
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

## Architecture Diagram

```
???????????????????
?   Browser       ?
?  localhost:5000 ?
???????????????????
         ? HTTP
         ?
???????????????????????????
?   WAMSMSM (nginx)       ?
?   Container: wamsmsm    ?
?   Port: 80              ?
???????????????????????????
         ? HTTP (Docker Network)
         ? http://errorproducingresourceserver:8080
         ?
????????????????????????????????????
?   ErrorProducingResourceServer   ?
?   Container: errorproducingres...?
?   Port: 8080 (internal)          ?
?   Port: 5079 (host mapped)       ?
????????????????????????????????????
```

## Files Modified for Docker Support

- ? `docker-compose.yml` - Added `wamsmsm` service
- ? `docker-compose.override.yml` - Added WASM port mappings
- ? `WAMSMSM/Dockerfile` - Created multi-stage build
- ? `WAMSMSM/nginx.conf` - Created nginx configuration
- ? `WAMSMSM/wwwroot/appsettings.Docker.json` - Docker-specific API address
- ? `ErrorProducingResourceServer/Program.cs` - Added CORS configuration
