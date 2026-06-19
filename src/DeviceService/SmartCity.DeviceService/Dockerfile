# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copie ciblée des fichiers de projet pour maximiser le cache Docker layer-by-layer
COPY Directory.Build.props Directory.Packages.props ./
COPY src/Shared/SmartCity.Shared/SmartCity.Shared.csproj src/Shared/SmartCity.Shared/
COPY src/DeviceService/SmartCity.DeviceService/SmartCity.DeviceService.csproj src/DeviceService/SmartCity.DeviceService/
RUN dotnet restore src/DeviceService/SmartCity.DeviceService/SmartCity.DeviceService.csproj

COPY src/Shared/SmartCity.Shared/ src/Shared/SmartCity.Shared/
COPY src/DeviceService/SmartCity.DeviceService/ src/DeviceService/SmartCity.DeviceService/

RUN dotnet publish src/DeviceService/SmartCity.DeviceService/SmartCity.DeviceService.csproj \
    -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

RUN addgroup -S smartcity && adduser -S smartcity -G smartcity
COPY --from=build /app .
USER smartcity

ENV ASPNETCORE_URLS=http://+:8082
ENV ASPNETCORE_ENVIRONMENT=Docker
EXPOSE 8082

HEALTHCHECK --interval=10s --timeout=5s --retries=10 --start-period=30s \
    CMD wget -qO- http://localhost:8082/health | grep -q '"status":"UP"' || exit 1

ENTRYPOINT ["dotnet", "SmartCity.DeviceService.dll"]
