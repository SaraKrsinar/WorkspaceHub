# WorkspaceHub

**Cloud-native, multi-tenant SaaS backend built with .NET 8, Clean Architecture, and Azure-ready infrastructure.**

WorkspaceHub simulates the core backend service of a large enterprise SaaS platform used by multiple companies (tenants). It emphasizes scalability, maintainability, production readiness, and demonstrates strong .NET engineering practices suitable for senior technical interviews and consulting engagements.

---

## Table of Contents

- [System Overview](#system-overview)
- [Architecture & Design Decisions](#architecture--design-decisions)
- [Solution Structure](#solution-structure)
- [Multi-Tenancy Strategy](#multi-tenancy-strategy)
- [Services](#services)
- [Azure Service Usage](#azure-service-usage)
- [Observability & Monitoring](#observability--monitoring)
- [Security](#security)
- [CI/CD Pipeline](#cicd-pipeline)
- [Local Development](#local-development)
- [Testing](#testing)
- [Kubernetes Deployment](#kubernetes-deployment)

---

## System Overview

WorkspaceHub provides:

- **Multi-tenant workspace management** — Companies (tenants) are logically isolated within a shared database
- **Task/resource management** — CRUD APIs with pagination, caching, and tenant scoping
- **JWT authentication** — External IdP integration pattern (Auth0-style)
- **Asynchronous messaging** — Event-driven architecture with Azure Service Bus (simulated)
- **Background processing** — Hosted services for event consumption and scheduled work
- **Prometheus metrics** — `/metrics` endpoint for Grafana dashboards
- **Kubernetes-ready** — Stateless design with health probes, ConfigMaps, and Secrets

---

## Architecture & Design Decisions

### Clean Architecture

The solution follows **Clean Architecture** (Onion Architecture) with strict dependency rules:

```
API → Application → Domain
       ↑
Infrastructure
```

- **Domain** — Entities, Value Objects, Domain Events, business rules. Zero external dependencies.
- **Application** — Use cases (CQRS commands/queries), interfaces, DTOs, validation. References only Domain.
- **Infrastructure** — EF Core, Redis, Service Bus, external integrations. Implements Application interfaces.
- **API** — Controllers, middleware, filters. Composes all layers via DI.

### Key Patterns

| Pattern | Implementation |
|---------|---------------|
| CQRS | MediatR commands and queries with separate read/write models |
| Repository (implicit) | `IApplicationDbContext` abstracts EF Core at the DbContext level |
| Domain Events | Raised by entities, dispatched by infrastructure |
| Pipeline Behaviors | FluentValidation runs automatically before handlers |
| Dependency Inversion | Application defines interfaces; Infrastructure provides implementations |
| Factory Method | Entity creation via static `Create()` methods with validation |

---

## Solution Structure

```
WorkspaceHub/
├── WorkspaceHub.sln
├── docker-compose.yml
├── .github/workflows/ci-cd.yml
├── k8s/
│   ├── deployment.yaml
│   ├── service.yaml
│   └── configmap.yaml
├── src/
│   ├── WorkspaceHub.Domain/
│   │   ├── Common/          # BaseEntity, TenantEntity, DomainEvent
│   │   ├── Entities/         # Tenant, User, WorkspaceTask
│   │   ├── Events/           # TenantCreatedEvent, TenantDeactivatedEvent
│   │   ├── Exceptions/       # DomainException, EntityNotFoundException
│   │   └── ValueObjects/     # Email
│   ├── WorkspaceHub.Application/
│   │   ├── Behaviors/        # ValidationBehavior (MediatR pipeline)
│   │   ├── Common/           # PagedResult<T>
│   │   ├── DTOs/             # WorkspaceTaskDto, TenantDto
│   │   ├── Features/         # CQRS Commands, Queries, Validators
│   │   └── Interfaces/       # ITenantContext, IApplicationDbContext, ICacheService, IMessageBus
│   ├── WorkspaceHub.Infrastructure/
│   │   ├── BackgroundJobs/   # TenantEventProcessorService
│   │   ├── Caching/          # RedisCacheService
│   │   ├── Messaging/        # InMemoryMessageBus
│   │   └── Persistence/      # ApplicationDbContext, Entity Configurations
│   └── WorkspaceHub.Api/
│       ├── Controllers/      # TasksController, TenantsController, HealthController
│       ├── Middleware/        # TenantMiddleware, CorrelationIdMiddleware, GlobalExceptionHandler
│       ├── Dockerfile
│       └── Program.cs
└── tests/
    ├── WorkspaceHub.Domain.Tests/
    ├── WorkspaceHub.Application.Tests/
    ├── WorkspaceHub.Api.Tests/
    └── WorkspaceHub.Infrastructure.Tests/
```

---

## Multi-Tenancy Strategy

### Approach: Shared Database, Logical Isolation

All tenants share a single database. Isolation is enforced at the application level:

1. **TenantId column** — Every tenant-scoped entity inherits from `TenantEntity`, which includes a `TenantId` property.

2. **JWT claim extraction** — `TenantMiddleware` extracts the `tenant_id` claim from the authenticated user's JWT token and sets it in the scoped `TenantContext`.

3. **EF Core global query filters** — The `ApplicationDbContext` applies `HasQueryFilter(e => e.TenantId == _tenantContext.TenantId)` on all tenant-scoped entities. This ensures every query automatically includes a `WHERE TenantId = @currentTenantId` clause.

4. **Automatic TenantId assignment** — New tenant-scoped entities automatically receive the current tenant's ID during `SaveChangesAsync`.

### Trade-offs

| Aspect | Shared DB (chosen) | DB-per-tenant |
|--------|-------------------|---------------|
| Cost | Lower (single DB) | Higher (N databases) |
| Isolation | Logical (query filters) | Physical (separate DBs) |
| Complexity | Lower | Higher (connection management) |
| Compliance | May need additional controls | Stronger isolation guarantees |
| Scalability | Vertical + sharding | Natural horizontal scaling |

---

## Services

### 1. Identity / Auth Service
- JWT-based authentication with configurable issuer/audience
- External IdP integration pattern (Auth0-style)
- Role-based authorization (`Admin`, `User`)
- Tenant context resolved from JWT `tenant_id` claim

### 2. Tenant / Workspace Service
- Tenant CRUD with plan management (Free, Starter, Professional, Enterprise)
- Domain events on creation/deactivation
- Slug generation for URL-friendly tenant identifiers

### 3. Task / Resource Service
- Tenant-scoped CRUD with pagination
- Redis caching (5-minute TTL, read-through pattern)
- Status transitions with business rule enforcement
- Tag management with normalization

---

## Azure Service Usage

| Azure Service | Purpose | Local Alternative |
|--------------|---------|-------------------|
| Azure SQL | Primary database | SQL Server in Docker |
| Azure Cache for Redis | Distributed caching | Redis in Docker |
| Azure Service Bus | Async messaging | In-memory message bus |
| Azure Key Vault | Secrets management | Environment variables |
| Azure Container Registry | Docker image storage | Local Docker registry |
| Azure Kubernetes Service | Container orchestration | Docker Compose |
| Application Insights | Telemetry & tracing | Serilog console sink |

---

## Observability & Monitoring

### Structured Logging
- **Serilog** with structured JSON output
- Enriched with `CorrelationId`, `Application`, `MachineName`
- Application Insights sink for production telemetry

### Correlation IDs
- `CorrelationIdMiddleware` ensures every request has a unique trace ID
- Propagated via `X-Correlation-ID` header (client-provided or auto-generated)
- Included in all log entries via Serilog scope

### Metrics
- **Prometheus-compatible** `/metrics` endpoint via `prometheus-net`
- HTTP request duration, count, and status code metrics
- Ready for Grafana dashboard integration

### Conceptual Grafana Dashboards

**Dashboard 1: API Health**
- Request rate (req/sec) by endpoint
- P50/P95/P99 latency
- Error rate (4xx/5xx)
- Active connections

**Dashboard 2: Business Metrics**
- Tenants created per day
- Tasks created per tenant
- Cache hit/miss ratio
- Message bus throughput

**Dashboard 3: Infrastructure**
- CPU/Memory utilization per pod
- Database connection pool usage
- Redis memory and hit rate
- Pod restart count

### Centralized Exception Handling
- `GlobalExceptionHandlerMiddleware` catches all unhandled exceptions
- Maps domain exceptions to appropriate HTTP status codes
- Returns RFC 7807 Problem Details–style responses
- Logs full exception details internally

---

## Security

- **JWT Authentication** — Bearer token validation with configurable issuer, audience, and signing key
- **Role-Based Access Control** — `[Authorize(Roles = "Admin")]` on sensitive endpoints
- **Tenant Isolation** — EF Core query filters prevent cross-tenant data access
- **Secrets Management** — Connection strings and keys via environment variables (Key Vault–ready)
- **No secrets in source control** — `.gitignore` excludes sensitive files; K8s Secrets for deployment
- **HTTPS enforcement** — `UseHttpsRedirection()` in the middleware pipeline
- **Non-root Docker user** — Container runs as `appuser` for defense in depth

---

## CI/CD Pipeline

The GitHub Actions pipeline (`ci-cd.yml`) implements:

```
Push to main/develop
    ↓
┌─────────────────────┐
│  build-and-test     │
│  • Restore deps     │
│  • Build solution   │
│  • Run unit tests   │
│  • Upload coverage  │
└─────────┬───────────┘
          ↓ (main only)
┌─────────────────────┐
│  docker-build       │
│  • ACR login        │
│  • Build image      │
│  • Push to ACR      │
└─────────┬───────────┘
          ↓
┌─────────────────────┐
│  deploy             │
│  • Azure login      │
│  • Set AKS context  │
│  • Apply K8s YAML   │
│  • Rolling update   │
└─────────────────────┘
```

---

## Local Development

### Prerequisites
- .NET 8 SDK
- Docker Desktop
- Visual Studio 2022 or VS Code

### Quick Start

```bash
# 1. Clone the repository
git clone https://github.com/your-org/WorkspaceHub.git
cd WorkspaceHub

# 2. Start infrastructure (SQL Server + Redis)
docker-compose up -d sqlserver redis

# 3. Run the API
dotnet run --project src/WorkspaceHub.Api

# 4. Open Swagger UI
# Navigate to https://localhost:5001/swagger
```

### Full Docker Compose

```bash
# Start everything (API + SQL Server + Redis)
docker-compose up -d

# API available at http://localhost:5000
# Swagger at http://localhost:5000/swagger
```

### Running Tests

```bash
dotnet test WorkspaceHub.sln --verbosity normal
```

---

## Testing

| Project | Scope | Tools |
|---------|-------|-------|
| `WorkspaceHub.Domain.Tests` | Entity behavior, value objects, domain rules | xUnit, FluentAssertions |
| `WorkspaceHub.Application.Tests` | Command/query handlers, validation | xUnit, Moq, FluentAssertions |
| `WorkspaceHub.Api.Tests` | Controller integration, middleware | xUnit, Moq, WebApplicationFactory |
| `WorkspaceHub.Infrastructure.Tests` | Repository, caching, messaging | xUnit, Moq, FluentAssertions |

### Test Naming Convention
```
MethodUnderTest_Scenario_ExpectedBehavior
```
Example: `Create_WithInvalidName_ShouldThrowArgumentException`

---

## Kubernetes Deployment

### Apply manifests to AKS

```bash
kubectl create namespace workspacehub
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/service.yaml
kubectl apply -f k8s/deployment.yaml
```

### Verify deployment

```bash
kubectl get pods -n workspacehub
kubectl get svc -n workspacehub
```

### Scaling

```bash
kubectl scale deployment workspacehub-api --replicas=5 -n workspacehub
```

---

## License

This project is for demonstration and educational purposes.
