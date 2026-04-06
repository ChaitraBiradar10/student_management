# ── Stage 1: Build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files and restore dependencies first (layer caching)
COPY StudentManagement.Core/StudentManagement.Core.csproj           StudentManagement.Core/
COPY StudentManagement.Repository/StudentManagement.Repository.csproj StudentManagement.Repository/
COPY StudentManagement.Service/StudentManagement.Service.csproj     StudentManagement.Service/
COPY StudentManagement.API/StudentManagement.API.csproj             StudentManagement.API/

RUN dotnet restore StudentManagement.API/StudentManagement.API.csproj

# Copy full source and build
COPY . .
RUN dotnet publish StudentManagement.API/StudentManagement.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Stage 2: Runtime ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create logs directory
RUN mkdir -p /app/logs

# Copy published output
COPY --from=build /app/publish .

# Run as non-root for security
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "StudentManagement.API.dll"]
