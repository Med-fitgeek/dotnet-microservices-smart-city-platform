#!/usr/bin/env bash
#
# init_repo_and_commit.sh
#
# Initialise un dépôt Git local sur le projet "Smart City Platform (.NET)" et reconstruit
# un historique de 75 commits logiques et successifs, étalés sur les jours ouvrés
# du 1er juin 2026 au 21 juillet 2026, comme si le projet avait été développé
# progressivement (scaffolding -> shared kernel -> service par service, fichier par
# fichier -> gateway -> orchestration Docker -> documentation).
#
# Le script NE CRÉE PAS le contenu des fichiers : il suppose que l'arborescence du projet
# livré (smart-city-platform-dotnet.zip) est déjà présente sur disque, et se contente de
# git add / git commit les fichiers dans le bon ordre, avec des messages et des dates
# de commit cohérents avec une progression réelle de développement.
#
# Usage:
#   ./init_repo_and_commit.sh [chemin-du-projet] [branche]
#
#   chemin-du-projet   défaut: répertoire courant (.)
#   branche            défaut: main
#
# Variables d'environnement optionnelles:
#   GIT_AUTHOR_NAME, GIT_AUTHOR_EMAIL   identité utilisée pour les commits
#   START_DATE                          défaut: 2026-06-01
#   END_DATE                            défaut: 2026-07-21
#
set -euo pipefail

# ---------------------------------------------------------------------------
# Configuration
# ---------------------------------------------------------------------------

PROJECT_DIR="${1:-.}"
BRANCH_NAME="${2:-main}"

AUTHOR_NAME="${GIT_AUTHOR_NAME:-Smart City Dev}"
AUTHOR_EMAIL="${GIT_AUTHOR_EMAIL:-dev@smartcity.local}"

START_DATE="${START_DATE:-2026-06-01}"
END_DATE="${END_DATE:-2026-07-21}"

TOTAL_COMMITS=75
COMMIT_INDEX=0
SCHEDULE=()

cd "${PROJECT_DIR}"
PROJECT_DIR="$(pwd)"

echo "==> Répertoire du projet : ${PROJECT_DIR}"
echo "==> Branche cible        : ${BRANCH_NAME}"
echo "==> Auteur des commits   : ${AUTHOR_NAME} <${AUTHOR_EMAIL}>"
echo "==> Période simulée      : ${START_DATE} -> ${END_DATE} (${TOTAL_COMMITS} commits)"
echo

# ---------------------------------------------------------------------------
# Génération du calendrier de commits
#
# Répartit TOTAL_COMMITS commits sur les jours ouvrés (lundi-vendredi) entre
# START_DATE et END_DATE. Le reste de la division est concentré sur les
# derniers jours, pour simuler une accélération naturelle vers la livraison.
# ---------------------------------------------------------------------------

generate_schedule() {
    local start_epoch end_epoch cur_epoch dow
    start_epoch=$(date -d "${START_DATE}" '+%s')
    end_epoch=$(date -d "${END_DATE}" '+%s')

    local weekdays=()
    cur_epoch="${start_epoch}"
    while [ "${cur_epoch}" -le "${end_epoch}" ]; do
        dow=$(date -d "@${cur_epoch}" '+%u')  # 1=lundi ... 7=dimanche
        if [ "${dow}" -le 5 ]; then
            weekdays+=("${cur_epoch}")
        fi
        cur_epoch=$(( cur_epoch + 86400 ))
    done

    local w=${#weekdays[@]}
    if [ "${w}" -eq 0 ]; then
        echo "Erreur : aucun jour ouvré entre ${START_DATE} et ${END_DATE}." >&2
        exit 1
    fi

    local base=$(( TOTAL_COMMITS / w ))
    local rem=$(( TOTAL_COMMITS % w ))
    local threshold=$(( w - rem ))  # les derniers `rem` jours reçoivent un commit de plus

    local idx=0
    for day_epoch in "${weekdays[@]}"; do
        local count=${base}
        if [ ${idx} -ge ${threshold} ]; then
            count=$(( count + 1 ))
        fi

        local times=()
        case ${count} in
            0) : ;;
            1) times=("11:00:00") ;;
            2) times=("10:00:00" "15:30:00") ;;
            3) times=("09:30:00" "13:00:00" "17:00:00") ;;
            4) times=("09:15:00" "11:45:00" "14:30:00" "17:15:00") ;;
            *) times=("09:00:00" "11:00:00" "13:00:00" "15:00:00" "17:00:00" "18:30:00") ;;
        esac

        local day_str
        day_str=$(date -d "@${day_epoch}" '+%Y-%m-%d')
        for t in "${times[@]}"; do
            SCHEDULE+=("${day_str}T${t}")
        done

        idx=$(( idx + 1 ))
    done

    if [ "${#SCHEDULE[@]}" -ne "${TOTAL_COMMITS}" ]; then
        echo "Erreur interne : calendrier généré (${#SCHEDULE[@]}) != attendu (${TOTAL_COMMITS})." >&2
        exit 1
    fi
}

# ---------------------------------------------------------------------------
# Fonctions utilitaires
# ---------------------------------------------------------------------------

# commit_step "message de commit" "chemin1" "chemin2" ...
commit_step() {
    local message="$1"
    shift
    local paths=("$@")
    local staged_something=0

    for p in "${paths[@]}"; do
        if [ -e "${p}" ]; then
            git add -- "${p}"
            staged_something=1
        else
            echo "    ! chemin introuvable, ignoré : ${p}" >&2
        fi
    done

    if [ "${staged_something}" -eq 0 ]; then
        echo "    ! aucun fichier trouvé pour ce commit, étape ignorée : ${message}" >&2
        return 0
    fi

    if git diff --cached --quiet; then
        echo "    ! rien à committer (fichiers déjà identiques), étape ignorée : ${message}" >&2
        return 0
    fi

    local commit_dt="${SCHEDULE[${COMMIT_INDEX}]}"
    COMMIT_INDEX=$(( COMMIT_INDEX + 1 ))

    GIT_AUTHOR_NAME="${AUTHOR_NAME}" \
    GIT_AUTHOR_EMAIL="${AUTHOR_EMAIL}" \
    GIT_AUTHOR_DATE="${commit_dt}" \
    GIT_COMMITTER_NAME="${AUTHOR_NAME}" \
    GIT_COMMITTER_EMAIL="${AUTHOR_EMAIL}" \
    GIT_COMMITTER_DATE="${commit_dt}" \
    git commit --quiet -m "${message}"

    printf "==> [%02d/%d] %s  (%s)\n" "${COMMIT_INDEX}" "${TOTAL_COMMITS}" "${message}" "${commit_dt}"
}

# ---------------------------------------------------------------------------
# Initialisation du dépôt
# ---------------------------------------------------------------------------

generate_schedule

if [ -d ".git" ]; then
    echo "==> Dépôt Git déjà initialisé, réutilisation de l'existant."
else
    if git init -b "${BRANCH_NAME}" --quiet 2>/dev/null; then
        :
    else
        git init --quiet
        git checkout -b "${BRANCH_NAME}" --quiet
    fi
    echo "==> Dépôt Git initialisé sur la branche ${BRANCH_NAME}."
fi

if [ ! -f ".gitignore" ]; then
    cat > .gitignore << 'EOF'
bin/
obj/
*.user
.vs/
.env
EOF
fi

echo

# ===========================================================================
# 1. Bootstrap de la solution (4 commits)
# ===========================================================================

commit_step "chore: add .gitignore" \
    ".gitignore"

commit_step "chore: configure central build properties (TFM, nullable, analyzers)" \
    "Directory.Build.props"

commit_step "chore: enable central package management" \
    "Directory.Packages.props"

commit_step "chore: add solution file (.slnx)" \
    "SmartCity.slnx"

# ===========================================================================
# 2. Shared kernel (12 commits)
# ===========================================================================

commit_step "feat(shared): scaffold SmartCity.Shared project" \
    "src/Shared/SmartCity.Shared/SmartCity.Shared.csproj"

commit_step "feat(shared): add DeviceCreatedEvent contract" \
    "src/Shared/SmartCity.Shared/Events/DeviceCreatedEvent.cs"

commit_step "feat(shared): add SensorReadingEvent contract" \
    "src/Shared/SmartCity.Shared/Events/SensorReadingEvent.cs"

commit_step "feat(shared): add AlertCreatedEvent contract" \
    "src/Shared/SmartCity.Shared/Events/AlertCreatedEvent.cs"

commit_step "feat(shared): centralize Kafka topic names" \
    "src/Shared/SmartCity.Shared/Messaging/KafkaTopics.cs"

commit_step "feat(shared): define IEventProducer abstraction" \
    "src/Shared/SmartCity.Shared/Messaging/IEventProducer.cs"

commit_step "feat(shared): implement Kafka producer (Confluent.Kafka)" \
    "src/Shared/SmartCity.Shared/Messaging/KafkaEventProducer.cs"

commit_step "feat(shared): add Kafka consumer options" \
    "src/Shared/SmartCity.Shared/Messaging/KafkaConsumerOptions.cs"

commit_step "feat(shared): add generic Kafka consumer background service base class" \
    "src/Shared/SmartCity.Shared/Messaging/KafkaConsumerBackgroundService.cs"

commit_step "feat(shared): define application role constants" \
    "src/Shared/SmartCity.Shared/Security/AppRoles.cs"

commit_step "feat(shared): map Keycloak realm_access roles to claims" \
    "src/Shared/SmartCity.Shared/Security/KeycloakRoleClaimsTransformation.cs"

commit_step "feat(shared): add centralized Keycloak JWT authentication setup" \
    "src/Shared/SmartCity.Shared/Security/AuthenticationExtensions.cs"

# ===========================================================================
# 3. Device Service (14 commits)
# ===========================================================================

commit_step "feat(device-service): scaffold project" \
    "src/DeviceService/SmartCity.DeviceService/SmartCity.DeviceService.csproj"

commit_step "feat(device-service): add Device domain entity" \
    "src/DeviceService/SmartCity.DeviceService/Domain/Device.cs"

commit_step "feat(device-service): add DeviceStatus and DeviceType enums" \
    "src/DeviceService/SmartCity.DeviceService/Domain/Enums/DeviceStatus.cs" \
    "src/DeviceService/SmartCity.DeviceService/Domain/Enums/DeviceType.cs"

commit_step "feat(device-service): add CreateDeviceRequest DTO with validation" \
    "src/DeviceService/SmartCity.DeviceService/Dtos/CreateDeviceRequest.cs"

commit_step "feat(device-service): add DeviceResponse DTO" \
    "src/DeviceService/SmartCity.DeviceService/Dtos/DeviceResponse.cs"

commit_step "feat(device-service): add EF Core DbContext" \
    "src/DeviceService/SmartCity.DeviceService/Data/DeviceDbContext.cs"

commit_step "feat(device-service): add DbUp schema migration for devices table" \
    "src/DeviceService/SmartCity.DeviceService/Data/DatabaseMigrator.cs" \
    "src/DeviceService/SmartCity.DeviceService/Data/Scripts/001_create_device_table.sql"

commit_step "feat(device-service): add DeviceNotFoundException" \
    "src/DeviceService/SmartCity.DeviceService/Exceptions/DeviceNotFoundException.cs"

commit_step "feat(device-service): implement device registration/lookup/deactivation logic" \
    "src/DeviceService/SmartCity.DeviceService/Services/IDeviceService.cs" \
    "src/DeviceService/SmartCity.DeviceService/Services/DeviceService.cs"

commit_step "feat(device-service): expose device REST endpoints (minimal API)" \
    "src/DeviceService/SmartCity.DeviceService/Endpoints/DeviceEndpoints.cs"

commit_step "feat(device-service): add global exception handler (ProblemDetails)" \
    "src/DeviceService/SmartCity.DeviceService/GlobalExceptionHandler.cs"

commit_step "feat(device-service): wire up application entry point" \
    "src/DeviceService/SmartCity.DeviceService/Program.cs"

commit_step "chore(device-service): add appsettings configuration" \
    "src/DeviceService/SmartCity.DeviceService/appsettings.json" \
    "src/DeviceService/SmartCity.DeviceService/appsettings.Docker.json"

commit_step "chore(device-service): add multi-stage Dockerfile" \
    "src/DeviceService/SmartCity.DeviceService/Dockerfile"

# ===========================================================================
# 4. Monitoring Service (20 commits)
# ===========================================================================

commit_step "feat(monitoring-service): scaffold project" \
    "src/MonitoringService/SmartCity.MonitoringService/SmartCity.MonitoringService.csproj"

commit_step "feat(monitoring-service): add MonitoredDevice domain entity" \
    "src/MonitoringService/SmartCity.MonitoringService/Domain/MonitoredDevice.cs"

commit_step "feat(monitoring-service): add SensorReading domain entity" \
    "src/MonitoringService/SmartCity.MonitoringService/Domain/SensorReading.cs"

commit_step "feat(monitoring-service): add ProcessedEvent entity for consumer idempotency" \
    "src/MonitoringService/SmartCity.MonitoringService/Domain/ProcessedEvent.cs"

commit_step "feat(monitoring-service): add MonitoredDeviceResponse DTO" \
    "src/MonitoringService/SmartCity.MonitoringService/Dtos/MonitoredDeviceResponse.cs"

commit_step "feat(monitoring-service): add SensorReadingResponse DTO" \
    "src/MonitoringService/SmartCity.MonitoringService/Dtos/SensorReadingResponse.cs"

commit_step "feat(monitoring-service): add lightweight PagedResult DTO" \
    "src/MonitoringService/SmartCity.MonitoringService/Dtos/PagedResult.cs"

commit_step "feat(monitoring-service): add EF Core DbContext" \
    "src/MonitoringService/SmartCity.MonitoringService/Data/MonitoringDbContext.cs"

commit_step "feat(monitoring-service): add DbUp schema migrations (monitoring + processed_events)" \
    "src/MonitoringService/SmartCity.MonitoringService/Data/DatabaseMigrator.cs" \
    "src/MonitoringService/SmartCity.MonitoringService/Data/Scripts/001_create_monitoring_tables.sql" \
    "src/MonitoringService/SmartCity.MonitoringService/Data/Scripts/002_create_processed_events.sql"

commit_step "feat(monitoring-service): add DeviceNotFoundException" \
    "src/MonitoringService/SmartCity.MonitoringService/Exceptions/DeviceNotFoundException.cs"

commit_step "feat(monitoring-service): implement monitored device projection service" \
    "src/MonitoringService/SmartCity.MonitoringService/Services/IMonitoredDeviceService.cs" \
    "src/MonitoringService/SmartCity.MonitoringService/Services/MonitoredDeviceService.cs"

commit_step "feat(monitoring-service): implement sensor reading service" \
    "src/MonitoringService/SmartCity.MonitoringService/Services/ISensorReadingService.cs" \
    "src/MonitoringService/SmartCity.MonitoringService/Services/SensorReadingService.cs"

commit_step "feat(monitoring-service): consume DeviceCreatedEvent (idempotent)" \
    "src/MonitoringService/SmartCity.MonitoringService/Messaging/Consumers/DeviceCreatedConsumer.cs"

commit_step "feat(monitoring-service): consume SensorReadingEvent (idempotent)" \
    "src/MonitoringService/SmartCity.MonitoringService/Messaging/Consumers/SensorReadingConsumer.cs"

commit_step "feat(monitoring-service): expose monitored device REST endpoints" \
    "src/MonitoringService/SmartCity.MonitoringService/Endpoints/MonitoredDeviceEndpoints.cs"

commit_step "feat(monitoring-service): expose sensor reading REST endpoints" \
    "src/MonitoringService/SmartCity.MonitoringService/Endpoints/SensorReadingEndpoints.cs"

commit_step "feat(monitoring-service): add global exception handler (ProblemDetails)" \
    "src/MonitoringService/SmartCity.MonitoringService/GlobalExceptionHandler.cs"

commit_step "feat(monitoring-service): wire up application entry point" \
    "src/MonitoringService/SmartCity.MonitoringService/Program.cs"

commit_step "chore(monitoring-service): add appsettings configuration" \
    "src/MonitoringService/SmartCity.MonitoringService/appsettings.json" \
    "src/MonitoringService/SmartCity.MonitoringService/appsettings.Docker.json"

commit_step "chore(monitoring-service): add multi-stage Dockerfile" \
    "src/MonitoringService/SmartCity.MonitoringService/Dockerfile"

# ===========================================================================
# 5. Alert Service (17 commits)
# ===========================================================================

commit_step "feat(alert-service): scaffold project" \
    "src/AlertService/SmartCity.AlertService/SmartCity.AlertService.csproj"

commit_step "feat(alert-service): add Alert domain entity" \
    "src/AlertService/SmartCity.AlertService/Domain/Alert.cs"

commit_step "feat(alert-service): add AlertType enum" \
    "src/AlertService/SmartCity.AlertService/Domain/AlertType.cs"

commit_step "feat(alert-service): add AlertSeverity enum" \
    "src/AlertService/SmartCity.AlertService/Domain/AlertSeverity.cs"

commit_step "feat(alert-service): add ProcessedEvent entity for consumer idempotency" \
    "src/AlertService/SmartCity.AlertService/Domain/ProcessedEvent.cs"

commit_step "feat(alert-service): add AlertResponse DTO" \
    "src/AlertService/SmartCity.AlertService/Dtos/AlertResponse.cs"

commit_step "feat(alert-service): add EF Core DbContext" \
    "src/AlertService/SmartCity.AlertService/Data/AlertDbContext.cs"

commit_step "feat(alert-service): add DbUp schema migrations (alerts + processed_events)" \
    "src/AlertService/SmartCity.AlertService/Data/DatabaseMigrator.cs" \
    "src/AlertService/SmartCity.AlertService/Data/Scripts/001_create_alert_table.sql" \
    "src/AlertService/SmartCity.AlertService/Data/Scripts/002_create_processed_events.sql"

commit_step "feat(alert-service): add AlertNotFoundException" \
    "src/AlertService/SmartCity.AlertService/Exceptions/AlertNotFoundException.cs"

commit_step "feat(alert-service): externalize alert thresholds to configuration" \
    "src/AlertService/SmartCity.AlertService/Services/AlertThresholds.cs"

commit_step "feat(alert-service): implement threshold-based alerting logic" \
    "src/AlertService/SmartCity.AlertService/Services/IAlertService.cs" \
    "src/AlertService/SmartCity.AlertService/Services/AlertService.cs"

commit_step "feat(alert-service): consume SensorReadingEvent to trigger alerts (idempotent)" \
    "src/AlertService/SmartCity.AlertService/Messaging/Consumers/SensorReadingConsumer.cs"

commit_step "feat(alert-service): expose alert REST endpoints" \
    "src/AlertService/SmartCity.AlertService/Endpoints/AlertEndpoints.cs"

commit_step "feat(alert-service): add global exception handler (ProblemDetails)" \
    "src/AlertService/SmartCity.AlertService/GlobalExceptionHandler.cs"

commit_step "feat(alert-service): wire up application entry point" \
    "src/AlertService/SmartCity.AlertService/Program.cs"

commit_step "chore(alert-service): add appsettings configuration" \
    "src/AlertService/SmartCity.AlertService/appsettings.json" \
    "src/AlertService/SmartCity.AlertService/appsettings.Docker.json"

commit_step "chore(alert-service): add multi-stage Dockerfile" \
    "src/AlertService/SmartCity.AlertService/Dockerfile"

# ===========================================================================
# 6. API Gateway (5 commits)
# ===========================================================================

commit_step "feat(gateway): scaffold YARP-based API Gateway project" \
    "src/ApiGateway/SmartCity.ApiGateway/SmartCity.ApiGateway.csproj"

commit_step "feat(gateway): wire up reverse proxy, JWT auth and rate limiting" \
    "src/ApiGateway/SmartCity.ApiGateway/Program.cs"

commit_step "chore(gateway): add base appsettings configuration" \
    "src/ApiGateway/SmartCity.ApiGateway/appsettings.json"

commit_step "feat(gateway): configure YARP routes and clusters for all services" \
    "src/ApiGateway/SmartCity.ApiGateway/appsettings.Docker.json"

commit_step "chore(gateway): add multi-stage Dockerfile" \
    "src/ApiGateway/SmartCity.ApiGateway/Dockerfile"

# ===========================================================================
# 7. Orchestration & documentation (3 commits)
# ===========================================================================

commit_step "chore(infra): add Docker Compose orchestration for all services" \
    "docker-compose.yml"

commit_step "chore(infra): add environment variables template" \
    ".env.example"

commit_step "docs: write project README" \
    "README.md"

# ---------------------------------------------------------------------------
# Résumé
# ---------------------------------------------------------------------------

echo
echo "==> Historique généré (${COMMIT_INDEX} commits, du ${START_DATE} au ${END_DATE}) :"
echo
git --no-pager log --oneline --reverse
