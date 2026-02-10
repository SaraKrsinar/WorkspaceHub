# ──────────────────────────────────────────────────────────────────────────────
# Multi-stage Dockerfile for WorkspaceHub API
# Optimized for production: small image, non-root user, health check
# ──────────────────────────────────────────────────────────────────────────────

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for layer caching
COPY WorkspaceHub.sln .
COPY src/WorkspaceHub.Domain/WorkspaceHub.Domain.csproj src/WorkspaceHub.Domain/
COPY src/WorkspaceHub.Application/WorkspaceHub.Application.csproj src/WorkspaceHub.Application/
COPY src/WorkspaceHub.Infrastructure/WorkspaceHub.Infrastructure.csproj src/WorkspaceHub.Infrastructure/
COPY src/WorkspaceHub.Api/WorkspaceHub.Api.csproj src/WorkspaceHub.Api/

RUN dotnet restore

# Copy all source code and build
COPY src/ src/
RUN dotnet publish src/WorkspaceHub.Api/WorkspaceHub.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Security: run as non-root user
RUN adduser --disabled-password --gecos "" appuser
USER appuser

COPY --from=build /app/publish .

# Health check for container orchestration
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:8080/api/health || exit 1

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "WorkspaceHub.Api.dll"]
