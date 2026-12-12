#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
if [ ! -f .docker/.env ]; then
  echo "Missing .docker/.env - copy .docker/.env.example to .docker/.env and fill in the values." >&2
  exit 1
fi
docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml up -d --build
