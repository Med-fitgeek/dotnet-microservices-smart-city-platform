# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/Shared/SmartCity.Shared/SmartCity.Shared.csproj src/Shared/SmartCity.Shared/
COPY src/AlertService/SmartCity.AlertService/SmartCity.AlertService.csproj src/AlertService/SmartCity.AlertService/
RUN dotnet restore src/AlertService/SmartCity.AlertService/SmartCity.AlertService.csproj

COPY src/Shared/SmartCity.Shared/ src/Shared/SmartCity.Shared/
COPY src/AlertService/SmartCity.AlertService/ src/AlertService/SmartCity.AlertService/

RUN dotnet publish src/AlertService/SmartCity.AlertService/SmartCity.AlertService.csproj \
    -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

RUN addgroup -S smartcity && adduser -S smartcity -G smartcity
COPY --from=build /app .
USER smartcity

ENV ASPNETCORE_URLS=http://+:8084
ENV ASPNETCORE_ENVIRONMENT=Docker
EXPOSE 8084

HEALTHCHECK --interval=10s --timeout=5s --retries=10 --start-period=30s \
    CMD wget -qO- http://localhost:8084/health | grep -q '"status":"UP"' || exit 1

ENTRYPOINT ["dotnet", "SmartCity.AlertService.dll"]
