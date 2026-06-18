# 🖥️ Smart City Platform — Frontend (Angular 21)

Frontend complet pour la Smart City Platform : landing page, authentification
(login/register via le Gateway BFF), et dashboard opérationnel (devices,
monitoring, alertes) protégé par rôle.

## Stack

Angular 21 (standalone, signals, zoneless, control flow `@if`/`@for`) · SCSS ·
RxJS · aucune dépendance UI externe (icônes SVG inline maison).

## Démarrer en local

```bash
npm install
npm start
```

Ouvre `http://localhost:4200`. Le frontend attend le Gateway `.NET` sur
`http://localhost:8081/api` (voir `src/environments/environment.ts`).

Lance d'abord la stack backend :

```bash
cd ../smart-city-platform-dotnet
docker compose up -d --build
```

Deux comptes de démonstration sont pré-provisionnés dans Keycloak
(voir `keycloak/realm-export.json` côté backend) :

| Username     | Password   | Rôle          |
|--------------|-----------|---------------|
| admin.demo   | Admin123! | CITY_ADMIN    |
| tech.demo    | Tech123!  | TECHNICIAN    |

## Build de production

```bash
npm run build
```

## Structure

```
src/app/
  core/           # modèles, services HTTP, intercepteurs, guards
  shared/         # composants réutilisables (icon, badge, toast, dialog…), pipes
  layout/         # PublicShell (landing/auth) et AppShell (dashboard)
  pages/
    landing/
    auth/         # login, register
    dashboard/    # overview, devices, monitoring, alerts
```

## Rôles applicatifs

- **CITY_ADMIN** : accès complet, y compris désactivation de devices
- **TECHNICIAN** : peut enregistrer des devices
- **OPERATOR** : lecture devices/monitoring/alertes
- **VIEWER** : lecture seule (rôle par défaut à l'auto-inscription)

---
*Build vérifié avec `ng build` — 0 erreur, 0 warning.*
