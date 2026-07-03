# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/Shared/SmartCity.Shared/SmartCity.Shared.csproj src/Shared/SmartCity.Shared/
COPY src/MonitoringService/SmartCity.MonitoringService/SmartCity.MonitoringService.csproj src/MonitoringService/SmartCity.MonitoringService/
RUN dotnet restore src/MonitoringService/SmartCity.MonitoringService/SmartCity.MonitoringService.csproj

COPY src/Shared/SmartCity.Shared/ src/Shared/SmartCity.Shared/
COPY src/MonitoringService/SmartCity.MonitoringService/ src/MonitoringService/SmartCity.MonitoringService/

RUN dotnet publish src/MonitoringService/SmartCity.MonitoringService/SmartCity.MonitoringService.csproj \
    -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

RUN addgroup -S smartcity && adduser -S smartcity -G smartcity
COPY --from=build /app .
USER smartcity

ENV ASPNETCORE_URLS=http://+:8083
ENV ASPNETCORE_ENVIRONMENT=Docker
EXPOSE 8083

HEALTHCHECK --interval=10s --timeout=5s --retries=10 --start-period=30s \
    CMD wget -qO- http://localhost:8083/health | grep -q '"status":"UP"' || exit 1

ENTRYPOINT ["dotnet", "SmartCity.MonitoringService.dll"]
