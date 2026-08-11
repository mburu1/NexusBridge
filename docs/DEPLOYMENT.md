# NexusBridge Deployment Guide

## Local Development

### Option A — SQL Server LocalDB (Windows, no Docker required)

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE NexusBridge"
```

Set `ConnectionStrings:SqlServer` in `src/NexusBridge.Gateway/appsettings.json` (or via user secrets /
environment variable, so it never gets committed):

```json
"ConnectionStrings": {
  "SqlServer": "Server=(localdb)\\MSSQLLocalDB;Database=NexusBridge;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Option B — Docker Compose (SQL Server, MongoDB, RabbitMQ, Jaeger)

```powershell
docker compose -f docker/docker-compose.yml up --build
```

| Service | URL |
| :--- | :--- |
| Gateway | http://localhost:8080 |
| RabbitMQ Management | http://localhost:15672 |
| Jaeger UI | http://localhost:16686 |

### Apply the database schema

```powershell
dotnet tool install --global dotnet-ef   # first time only
dotnet ef database update --project src/NexusBridge.Infrastructure --startup-project src/NexusBridge.Gateway
```

`NexusBridgeDbContextFactory` (design-time only) points at LocalDB by default — pass
`--connection "<your-connection-string>"` to target Docker's SQL Server instance instead.

### Run it

```powershell
dotnet restore
dotnet build
dotnet run --project src/NexusBridge.Gateway
```

Scalar API reference: **https://localhost:7110/scalar** (or http://localhost:5257/scalar) — these
ports come from `src/NexusBridge.Gateway/Properties/launchSettings.json` and only apply in
Development. Outside Development, set `EnableApiDocs: true` in config, and the port is whatever
`ASPNETCORE_URLS`/Kestrel is bound to in that environment.

### Getting a token to call protected endpoints

The API has no register/login for end users — it's a resource server that validates JWTs from an
external OAuth 2.0 authority (`OAuth:Authority`/`Audience`), not an identity provider itself. In
Development only, `POST /dev/token` mints a self-signed JWT instead, so you can test without a real
authority running:

```powershell
$token = (Invoke-RestMethod http://localhost:5257/dev/token -Method Post -ContentType application/json -Body '{}').access_token
Invoke-RestMethod http://localhost:5257/api/integrations/protocols -Headers @{ Authorization = "Bearer $token" }
```

Omit `scopes` in the request body for every scope the API defines, or pass e.g.
`{"scopes":["integrations:read"]}` to test scope enforcement (a token missing `integrations:write`
correctly gets `403` from `POST /api/integrations`). This path is validated against
`DevToken:SigningKey` in `appsettings.Development.json`, is registered only when
`IHostEnvironment.IsDevelopment()` is true, and never affects how other environments validate tokens
against the real Authority.

## Kubernetes (Helm)

```powershell
helm install nexusbridge docker/k8s --values docker/k8s/values.yaml
```

## CI/CD

`.github/workflows/ci.yml` builds and runs the full test suite (`dotnet restore` / `build` / `test`)
on every push and PR to `main`, publishing test results (`.trx`) as a workflow artifact. It runs on
`ubuntu-latest` — nothing in the solution or test suite is Windows-specific.

This repository isn't under git version control yet, so the workflow exists but has never actually
run. To activate it:

```powershell
git init
git add .
git commit -m "Initial commit"
git remote add origin <your-github-repo-url>
git push -u origin main
```

**Not yet wired up** (natural next steps, not started):
- Container image build & push
- Helm chart deploy per environment
- OpenTelemetry traces exported to a real collector endpoint (Jaeger works locally via docker-compose)

## Configuration

Connection strings, OAuth authority/audience, RabbitMQ settings, and rate limits are bound from
`appsettings.json` / environment variables — see `src/NexusBridge.Gateway/appsettings.json` for the
keys. `ConnectionStrings:SqlServer` and `ConnectionStrings:Mongo` are the two that vary per
environment; keep local-only values (e.g. a LocalDB connection string) out of source control —
prefer `dotnet user-secrets` or an environment variable override for local work.

`DevToken:SigningKey` in `appsettings.Development.json` is in the same category — it's a real secret
(whoever holds it can mint a valid `integrations:write` token), just a low-stakes one since it only
ever validates tokens in Development. The checked-in value is a placeholder for local testing; swap
it for your own before committing, same as the LocalDB connection string above. It's never read
outside `IHostEnvironment.IsDevelopment()`, so rotating or removing it has no effect on how other
environments authenticate.
