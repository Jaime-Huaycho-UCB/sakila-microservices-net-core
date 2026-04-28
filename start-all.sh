#!/bin/bash
# Inicia todos los microservicios .NET en paralelo con salida coloreada.
# Uso:  bash start-all.sh   (o ./start-all.sh con chmod +x)
# Para: Ctrl+C  — mata todos los procesos y libera los puertos automáticamente.

RED='\033[0;31m'; GREEN='\033[0;32m'; YELLOW='\033[1;33m'
BLUE='\033[0;34m'; MAGENTA='\033[0;35m'; CYAN='\033[0;36m'; NC='\033[0m'

BASE="$(cd "$(dirname "$0")" && pwd)"
PORTS=(5010 5002 5003 5004 5001)
PIDS=()

# ── Cleanup: mata por PID registrado y por puerto ─────────────────────────────
cleanup() {
    echo -e "\n${CYAN}[start-all]${NC} Deteniendo todos los servicios..."

    # 1) SIGTERM a todos los procesos hijos registrados
    for pid in "${PIDS[@]}"; do
        kill -TERM "$pid" 2>/dev/null
    done

    # 2) Dar 3 s y luego matar por puerto lo que quede
    sleep 3
    for port in "${PORTS[@]}"; do
        local_pids=$(lsof -ti tcp:"$port" 2>/dev/null)
        [ -n "$local_pids" ] && echo "$local_pids" | xargs kill -KILL 2>/dev/null
    done

    wait 2>/dev/null
    echo -e "${CYAN}[start-all]${NC} Todos los servicios detenidos. Puertos liberados."
    exit 0
}
trap cleanup SIGINT SIGTERM

# ── Detecta dotnet automáticamente ───────────────────────────────────────────
DOTNET=$(command -v dotnet 2>/dev/null || echo "/usr/local/share/dotnet/dotnet")

# ── Función de prefijo coloreado ──────────────────────────────────────────────
prefix() {
    local color=$1 name=$2
    while IFS= read -r line; do
        printf "${color}[%-22s]${NC} %s\n" "$name" "$line"
    done
}

# ── Lanza cada servicio y registra los PIDs ───────────────────────────────────
(cd "$BASE/ms-customer-rest"     && "$DOTNET" run) 2>&1 | prefix "$GREEN"   "ms-customer-rest    " &
PIDS+=($!)

(cd "$BASE/ms-inventory-soap"    && "$DOTNET" run) 2>&1 | prefix "$YELLOW"  "ms-inventory-soap   " &
PIDS+=($!)

(cd "$BASE/ms-business-graphql"  && "$DOTNET" run) 2>&1 | prefix "$BLUE"    "ms-business-graphql " &
PIDS+=($!)

(cd "$BASE/ms-reports-websocket" && "$DOTNET" run) 2>&1 | prefix "$MAGENTA" "ms-reports-websocket" &
PIDS+=($!)

echo -e "${CYAN}[start-all]${NC} Esperando 5 s antes de arrancar el gateway..."
sleep 5

(cd "$BASE/gateway-sakila"       && "$DOTNET" run) 2>&1 | prefix "$RED"     "gateway-sakila      " &
PIDS+=($!)

echo -e "${CYAN}[start-all]${NC} Todos los servicios iniciados. Presiona Ctrl+C para detenerlos todos."
wait
