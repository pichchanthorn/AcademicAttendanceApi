@echo off
cd /d "%~dp0.."
if not exist ".docker\.env" (
  echo Missing .docker\.env - copy .docker\.env.example to .docker\.env and fill in the values.
  exit /b 1
)
docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml up -d --build
