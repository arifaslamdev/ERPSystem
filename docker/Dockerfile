# ============================================================================
# ERP System - Multi-stage Dockerfile
# Build stage: Restores dependencies and publishes the application
# Runtime stage: Minimal image for production deployment
# ============================================================================

# --- Build Stage ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for layer caching
COPY ["ERPSystem.sln", "."]
COPY ["src/ERP.API/ERP.API.csproj", "src/ERP.API/"]
COPY ["src/ERP.Application/ERP.Application.csproj", "src/ERP.Application/"]
COPY ["src/ERP.Domain/ERP.Domain.csproj", "src/ERP.Domain/"]
COPY ["src/ERP.Infrastructure/ERP.Infrastructure.csproj", "src/ERP.Infrastructure/"]
COPY ["modules/Finance/Domain/Finance.Domain.csproj", "modules/Finance/Domain/"]
COPY ["modules/Finance/Application/Finance.Application.csproj", "modules/Finance/Application/"]
COPY ["modules/Finance/Infrastructure/Finance.Infrastructure.csproj", "modules/Finance/Infrastructure/"]
COPY ["modules/Finance/API/Finance.API.csproj", "modules/Finance/API/"]
COPY ["modules/Inventory/Domain/Inventory.Domain.csproj", "modules/Inventory/Domain/"]
COPY ["modules/Inventory/Application/Inventory.Application.csproj", "modules/Inventory/Application/"]
COPY ["modules/Inventory/Infrastructure/Inventory.Infrastructure.csproj", "modules/Inventory/Infrastructure/"]
COPY ["modules/Inventory/API/Inventory.API.csproj", "modules/Inventory/API/"]
COPY ["modules/HR/Domain/HR.Domain.csproj", "modules/HR/Domain/"]
COPY ["modules/HR/Application/HR.Application.csproj", "modules/HR/Application/"]
COPY ["modules/HR/Infrastructure/HR.Infrastructure.csproj", "modules/HR/Infrastructure/"]
COPY ["modules/HR/API/HR.API.csproj", "modules/HR/API/"]

# Restore dependencies (layer cached unless project files change)
RUN dotnet restore "src/ERP.API/ERP.API.csproj"

# Copy all source code
COPY . .

# Build and publish the application
RUN dotnet publish "src/ERP.API/ERP.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:PublishTrimmed=false \
    /p:IncludeSymbols=false \
    /p:DebugType=none

# --- Runtime Stage ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0

# Create logs directory
RUN mkdir -p /app/logs

# Copy published application from build stage
COPY --from=build /app/publish .

# Expose HTTP and HTTPS ports
EXPOSE 5001 7001

ENTRYPOINT ["dotnet", "ERP.API.dll"]
