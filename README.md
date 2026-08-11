# NexusBridge Enterprise Integration Hub

A polyglot API Gateway and integration middleware engine on **.NET 10** — SOAP&lt;-&gt;REST protocol
transformation, OAuth2/JWT security with scope-based authorization, event-driven reconciliation over
RabbitMQ, and OpenTelemetry observability, fronted by a Scalar-documented REST + SOAP API.

## Stack

| Concern | Technology |
| :--- | :--- |
| API host | ASP.NET Core (.NET 10), Scalar (OpenAPI UI), SoapCore |
| Architecture | CQRS + MediatR |
| Security | OAuth 2.0 / JWT bearer, scope-based authorization policies, per-client rate limiting |
| Messaging | RabbitMQ (fanout exchange, dead-lettering, Quartz.NET reconciliation) |
| Persistence | SQL Server (relational) + MongoDB (integration/audit logs) |
| Resilience | Polly (retry, circuit breaker, timeout) |
| Observability | Serilog (per-project logs + Gateway request logs), OpenTelemetry → Jaeger |
| Containers | Docker, Kubernetes (Helm) |

## Solution Layout

```text
NexusBridge/
├── src/
│   ├── NexusBridge.Gateway          # API host: controllers, SOAP endpoint, middleware, DI composition
│   ├── NexusBridge.Core             # Domain entities, CQRS commands/queries + handlers, domain events
│   ├── NexusBridge.Infrastructure   # EF Core (SQL Server), MongoDB, RabbitMQ, Quartz.NET, Polly, SOAP client
│   ├── NexusBridge.Services         # SOAP<->JSON transformation engine and protocol adapters
│   └── NexusBridge.Security         # OAuth2/JWT options, scope authorization, rate limit policies, audit log
├── tests/
│   ├── NexusBridge.IntegrationTests # WebApplicationFactory API tests (EF InMemory + test doubles, no live infra needed)
│   └── NexusBridge.PerformanceTests # NBomber load test + k6 scripts
├── docker/                          # Dockerfile, docker-compose.yml, Helm chart (k8s/)
└── docs/                            # ARCHITECTURE.md, DEPLOYMENT.md
```

See `docs/ARCHITECTURE.md` for the component diagram and request flow, `docs/DEPLOYMENT.md` for
local setup (SQL Server LocalDB or Docker Compose) and the EF Core migration steps.

## Quick Start

```powershell
dotnet restore
dotnet build

# Point ConnectionStrings:SqlServer at a real SQL Server (see docs/DEPLOYMENT.md for LocalDB setup),
# then apply the schema:
dotnet ef database update --project src/NexusBridge.Infrastructure --startup-project src/NexusBridge.Gateway

dotnet run --project src/NexusBridge.Gateway
```

Scalar API reference: **https://localhost:7110/scalar** (or http://localhost:5257/scalar) when run
via `dotnet run` — these ports come from `src/NexusBridge.Gateway/Properties/launchSettings.json`
("https" / "http" profiles) and only apply in Development. Outside Development, set `EnableApiDocs:
true` in config, and the port is whatever `ASPNETCORE_URLS`/Kestrel is bound to in that environment.

The Gateway also uses MongoDB and RabbitMQ (`ConnectionStrings:Mongo`, `RabbitMq:*` in
`appsettings.json`). MongoDB should be reachable for the reconciliation job to do anything useful;
RabbitMQ is not required for the app to start — an unreachable broker is retried in the background
with capped exponential backoff instead of taking the host down, so every non-messaging endpoint
keeps working regardless. `docker/docker-compose.yml` brings up all three dependencies (SQL Server,
MongoDB, RabbitMQ) plus Jaeger in one command if you'd rather not install them locally.

## Calling the API

There's no register/login — the Gateway validates JWTs from an external OAuth 2.0 authority; it
isn't an identity provider itself. To get a token for local testing without running one, use the
Development-only token endpoint:

```powershell
$token = (Invoke-RestMethod http://localhost:5257/dev/token -Method Post -ContentType application/json -Body '{}').access_token
Invoke-RestMethod http://localhost:5257/api/integrations/protocols -Headers @{ Authorization = "Bearer $token" }
```

See `docs/DEPLOYMENT.md` for scope testing and how `DevToken:SigningKey` fits alongside the SQL
connection string as a value to swap before committing.

## Tests

```powershell
dotnet test
```

`NexusBridge.IntegrationTests` needs no live infrastructure — it boots the real Gateway through
`WebApplicationFactory<Program>` with SQL Server swapped for EF Core InMemory, RabbitMQ publishing
swapped for an in-memory recorder, and JWT auth swapped for a scope-controllable test handler.
`NexusBridge.PerformanceTests` runs a real NBomber load scenario against an in-process TestServer.

## Known Gaps

- **RabbitMQ hasn't been exercised end-to-end locally.** MongoDB has — verified both directions
  against a real local instance. RabbitMQ couldn't be brought up in this particular environment due
  to an Erlang/OTP version incompatibility with RabbitMQ 4.3.4's Khepri store (an environment issue,
  not an application one — see `docs/ARCHITECTURE.md` for the full story). What *is* verified: the
  Gateway survives a completely unreachable broker without crashing, backing off and retrying instead.
  `docker/docker-compose.yml` remains the fastest way to get a working broker.
- **CI exists but has never run.** `.github/workflows/ci.yml` builds and tests on every push/PR, but
  this repository isn't under git version control yet, so nothing has triggered it — see
  `docs/DEPLOYMENT.md` for the `git init` steps to activate it.

`docs/ARCHITECTURE.md` has the fuller version of this list, plus what's been verified against real
infrastructure (SQL Server migration, MongoDB read/write, the RabbitMQ-down resilience path).

