FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NexusBridge.sln .
COPY src/NexusBridge.Gateway/NexusBridge.Gateway.csproj src/NexusBridge.Gateway/
COPY src/NexusBridge.Core/NexusBridge.Core.csproj src/NexusBridge.Core/
COPY src/NexusBridge.Infrastructure/NexusBridge.Infrastructure.csproj src/NexusBridge.Infrastructure/
COPY src/NexusBridge.Services/NexusBridge.Services.csproj src/NexusBridge.Services/
COPY src/NexusBridge.Security/NexusBridge.Security.csproj src/NexusBridge.Security/
RUN dotnet restore src/NexusBridge.Gateway/NexusBridge.Gateway.csproj

COPY src/ src/
RUN dotnet publish src/NexusBridge.Gateway/NexusBridge.Gateway.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /app/logs
EXPOSE 8080
ENTRYPOINT ["dotnet", "NexusBridge.Gateway.dll"]
