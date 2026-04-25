# ─────────────────────────────────────────────────────────────────────────────
# TaskFlow Backend — Multi-stage Dockerfile
# ─────────────────────────────────────────────────────────────────────────────

# ── Stage 1: Restore dependencies ────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS restore
WORKDIR /src

COPY TaskFlow.sln ./
COPY Directory.Build.props ./
COPY Directory.Packages.props ./
COPY global.json ./

# Copy only the .csproj first to leverage Docker layer cache for restore
COPY src/TaskFlow/TaskFlow.csproj src/TaskFlow/

RUN dotnet restore TaskFlow.sln

# ── Stage 2: Build ────────────────────────────────────────────────────────────
FROM restore AS build
COPY src/ src/
RUN dotnet build src/TaskFlow/TaskFlow.csproj -c Release --no-restore

# ── Stage 3: Publish ──────────────────────────────────────────────────────────
FROM build AS publish
RUN dotnet publish src/TaskFlow/TaskFlow.csproj -c Release -o /app --no-build

# ── Stage 4: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app ./

ENTRYPOINT ["dotnet", "TaskFlow.dll"]
