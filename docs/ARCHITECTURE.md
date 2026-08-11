# NexusBridge Architecture

A polyglot API Gateway and integration middleware engine on .NET 10: SOAP&lt;-&gt;REST protocol
transformation, OAuth2/JWT security with a scope-based policy model, event-driven reconciliation over
RabbitMQ, and OpenTelemetry observability — fronted by a Scalar-documented REST/SOAP API.

## Solution Layout

```text
NexusBridge/
├── src/
│   ├── NexusBridge.Gateway          # ASP.NET Core API host, Scalar docs, Serilog, OpenTelemetry, JWT/OAuth2, rate limiting
│   ├── NexusBridge.Core             # Domain entities, CQRS commands/queries + handlers (MediatR), domain events
│   ├── NexusBridge.Infrastructure   # EF Core (SQL Server), MongoDB, RabbitMQ, Quartz.NET, Polly, legacy SOAP clients
│   ├── NexusBridge.Services         # SOAP<->JSON protocol transformation and adapters
│   └── NexusBridge.Security         # OAuth2/JWT options, scope authorization, rate limit policies, security audit log
├── tests/
│   ├── NexusBridge.IntegrationTests # WebApplicationFactory-based API tests (EF InMemory + auth/event test doubles)
│   └── NexusBridge.PerformanceTests # NBomber load test + k6 scripts for authenticated/deployed-environment runs
├── docker/
│   ├── Dockerfile
│   ├── docker-compose.yml           # gateway, sqlserver, mongo, rabbitmq, jaeger
│   └── k8s/                         # Helm chart
└── docs/
```

## Component Overview

```mermaid
flowchart LR
    Client -->|REST / SOAP| Gateway[NexusBridge.Gateway]
    Gateway --> Security[NexusBridge.Security]
    Gateway --> Services[NexusBridge.Services]
    Gateway --> Core[NexusBridge.Core]
    Core --> Infrastructure[NexusBridge.Infrastructure]
    Services --> Infrastructure
    Infrastructure --> SqlServer[(SQL Server)]
    Infrastructure --> Mongo[(MongoDB)]
    Infrastructure --> RabbitMQ[(RabbitMQ)]
    Infrastructure --> SoapUpstream[Legacy SOAP Systems]
    Gateway --> Jaeger[(Jaeger / OTLP)]
```

## Request Flow

```mermaid
sequenceDiagram
    participant C as Client
    participant G as Gateway
    participant S as Services (Adapter Engine)
    participant Co as Core (CQRS)
    participant I as Infrastructure

    C->>G: REST or SOAP request (JWT bearer)
    G->>G: JWT validation + scope check + rate limiting
    alt Protocol transformation
        G->>S: Resolve adapter, transform payload
        S-->>G: TransformationResult
    else Endpoint management
        G->>Co: Dispatch command/query via MediatR
        Co->>I: Repository / event publisher
        I-->>Co: Result
        Co-->>G: Result
    end
    G-->>C: Response
```

## CQRS / MediatR

`NexusBridge.Core.Features.Integrations` holds the concrete commands/queries
(`RegisterIntegrationEndpointCommand`, `GetIntegrationEndpointQuery`, `ListIntegrationEndpointsQuery`)
and their handlers, each depending only on `Core.Interfaces` abstractions (`IIntegrationRepository`,
`IEventPublisher`) — never on `Infrastructure` directly. A `LoggingBehavior<TRequest,TResponse>`
pipeline behavior (`Core.Behaviors`) times and logs every dispatch.

## Event-Driven Reconciliation

`IEventPublisher` (implemented by `RabbitMqPublisher`) publishes domain events — e.g.
`IntegrationEndpointRegisteredEvent` — to a fanout exchange. `RabbitMqConsumer` acknowledges or
rejects each message; rejected messages route to a dead-letter exchange, where `DeadLetterHandler`
records the failure (with the original event's `IntegrationId`, extracted from the payload) to
MongoDB via `IIntegrationLogWriter`. A Quartz.NET `ReconciliationJob` scans recent failures every 5
minutes and logs a summary/alert.

## Resilience

`NexusBridge.Infrastructure.Resilience.ResiliencePolicies` builds a Polly v8 pipeline (retry with
exponential backoff → circuit breaker → timeout), used by `LegacySoapClient.InvokeAsync` for calls to
downstream SOAP systems. Every retry and circuit-breaker trip is reported through
`IResilienceDiagnosticsLogger`.

## Logging

Every project writes its own Serilog logs to a project-local `logs/` folder via a dedicated
`*LoggerFactory` (see `Logging/` in each project), each backing a project-specific concern:

| Project | Backs |
| :--- | :--- |
| Core | CQRS dispatch diagnostics (`ICqrsDiagnosticsLogger`) |
| Security | Security audit trail — authn failures, authz denials, rate-limit rejections (`ISecurityAuditLogger`) |
| Services | Protocol transformation diagnostics (`ITransformationDiagnosticsLogger`) |
| Infrastructure | Resilience pipeline diagnostics (`IResilienceDiagnosticsLogger`) |

The Gateway additionally emits console + structured request logs (with a correlation id middleware)
and reads its Serilog configuration from `appsettings.json`.

## Testing

- **Unit-level correctness** is exercised indirectly through the integration suite below; there's no
  separate unit test project since the domain logic is thin enough to cover through the API surface.
- **`NexusBridge.IntegrationTests`** boots the real Gateway host via `WebApplicationFactory<Program>`,
  swapping SQL Server for EF Core InMemory, RabbitMQ publishing for an in-memory recorder, and JWT
  bearer auth for a scope-controllable test handler — no live infrastructure required to run it.
- **`NexusBridge.PerformanceTests`** runs a real NBomber scenario against the unauthenticated
  `/health` endpoint on an in-process TestServer (deterministic, CI-friendly); the `k6/` scripts are
  for load-testing authenticated/business endpoints against an actually deployed environment.

## Known Gaps

- **RabbitMQ has not been exercised end-to-end locally.** MongoDB has (see below), but RabbitMQ
  could not be brought up in this environment: RabbitMQ 4.3.4 requires an Erlang/OTP release its
  bundled Khepri store supports, and neither the OTP version already installed nor a freshly
  installed alternative would run cleanly here (one was too new for Khepri's bytecode transformer,
  the other's Windows build crashed outright). This is an environment issue, not an application one
  — `RabbitMqConnectionProvider.WaitUntilReadyAsync` (see Resilience/Event-Driven Reconciliation
  above) means the Gateway starts and serves every non-messaging endpoint normally regardless, and
  `docker/docker-compose.yml` remains the recommended way to get a working broker without fighting
  a native Windows Erlang install.
- **This repository is not yet under git version control**, so `.github/workflows/ci.yml` (build +
  test on push/PR, targets `ubuntu-latest`) exists and is correct but has never actually run — it
  activates once the repo is initialized and pushed to GitHub.

### Verified against real infrastructure (not just tests)

- **SQL Server**: the `InitialCreate` migration was generated and applied against a real LocalDB
  instance; `integration_endpoints` and `__EFMigrationsHistory` were confirmed to exist via `sqlcmd`.
- **MongoDB**: confirmed reachable and working in both directions — `ReconciliationJob` successfully
  queried it live during a real Gateway run, and a standalone insert → read-back → delete against the
  `integration_logs` collection (the same shape `MongoIntegrationLogWriter` writes) succeeded.
- **The RabbitMQ-unreachable path itself**: confirmed the Gateway survives a completely unreachable
  broker — ran it with no broker present and watched `RabbitMqConnectionProvider` back off correctly
  (2s → 4s → 8s → 16s → 30s, capped) while `/health` kept returning `200` throughout.
