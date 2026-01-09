# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files
COPY ["WAMSMSM/WAMSMSM.csproj", "WAMSMSM/"]
COPY ["SharedKernel/SharedKernel.csproj", "SharedKernel/"]
RUN dotnet restore "./WAMSMSM/WAMSMSM.csproj"

# Copy all source files
COPY . .
WORKDIR "/src/WAMSMSM"
RUN dotnet build "./WAMSMSM.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WAMSMSM.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime stage - using nginx to serve static files
FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html
COPY --from=publish /app/publish/wwwroot .

# Copy nginx configuration
COPY --from=build /src/WAMSMSM/nginx.conf /etc/nginx/nginx.conf

# Override appsettings for Docker environment
COPY --from=build /src/WAMSMSM/wwwroot/appsettings.Docker.json ./appsettings.json

EXPOSE 80
