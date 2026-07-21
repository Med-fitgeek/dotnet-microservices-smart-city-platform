# 🏙️ Smart City Platform — Portage .NET

Portage du projet Java/Spring Boot **Smart City Platform** vers .NET 10 (LTS).
Même architecture fonctionnelle : API Gateway, 3 microservices métier, event-driven via Kafka,
persistance PostgreSQL isolée par service, sécurité OAuth2/JWT via Keycloak.

## Services

| Service | Port | Rôle |
|---|---|---|
| `gateway-service` | 8081 | Point d'entrée unique, YARP, JWT, rate limiting |
| `device-service` | 8082 | Gestion des devices, publication `DeviceCreatedEvent` |
| `monitoring-service` | 8083 | Projection des devices monitorés, lectures capteurs |
| `alert-service` | 8084 | Détection de seuils, gestion du cycle de vie des alertes |

## Stack

.NET 10 · ASP.NET Core Minimal APIs · YARP · Confluent.Kafka · EF Core (Npgsql) · DbUp ·
Keycloak (OAuth2/JWT) · PostgreSQL 17 · OpenTelemetry · Docker Compose

## Démarrer en local

```bash
cp .env.example .env
# éditer .env si besoin
docker compose up -d --build
```

## Structure

```
src/
  Shared/               # events Kafka partagés, sécurité JWT, infra messaging
  ApiGateway/           # YARP
  DeviceService/
  MonitoringService/
  AlertService/
```

---
*Les choix d'architecture et leurs justifications seront détaillés à la demande.*
