# AcademicAttendanceApi

An ASP.NET Core Web API for academic attendance, packaged with Docker and Docker Compose.

> **Lab:** Build and Release API Project with Docker

---

## Project Overview

`AcademicAttendanceApi` is a .NET 8 Web API that stores its data in SQL Server through Entity Framework Core. It uses ASP.NET Core Identity for users and roles and issues JWT bearer tokens for authentication. Interactive API documentation is provided through Swagger / OpenAPI.

The API host (`Program.cs`) wires together the database context, Identity, JWT authentication, and Swagger. The controllers, services, and extension methods it relies on come from a prebuilt shared assembly, `Shared/AcademicAttendance.Shared.dll`, which is referenced in `AcademicAttendanceApi.csproj`.

This repository also contains the Docker setup used to build the API as an image and run it in two isolated configurations: a main API and a test API.

## Key Features

Only features that are present in the repository are listed.

- **Authentication endpoints** – an `AuthController` (route `api/[controller]`) with register, login, refresh, logout, and current-user (`me`) actions. It is implemented in the shared assembly.
- **Role management** – an authorization-protected `RolesController` (route `api/[controller]`), backed by `RoleService`, with actions to list, create, assign, and remove roles and to look up a user's roles. It is implemented in the shared assembly.
- **JWT bearer authentication** – configurable issuer, audience, access-token lifetime, and refresh-token lifetime.
- **ASP.NET Core Identity** – user and role storage in SQL Server through `AppDbContext`.
- **Identity seeding** – `SeedIdentityAsync()` runs at startup.
- **Global exception handling** – problem details services are registered, and a custom `GlobalExceptionHandler` (an `IExceptionHandler` implemented in the shared assembly) is registered as the exception handler.
- **Lowercase URLs** – `LowercaseUrls` is enabled in the routing options.
- **Swagger / OpenAPI** – interactive documentation, configured in the shared assembly.
- **Dockerized build and run** – multi-stage `Dockerfile`, a main Compose file, and a separate isolated test Compose file.

## Technologies Used

| Technology | Details |
| --- | --- |
| C# | Nullable reference types and implicit usings enabled |
| .NET 8 | `net8.0` target framework |
| ASP.NET Core Web API | `Microsoft.NET.Sdk.Web` |
| SQL Server | Accessed through `Microsoft.EntityFrameworkCore.SqlServer` 8.0.13 |
| Entity Framework Core | 8.0.13, with `AppDbContext` |
| ASP.NET Core Identity | `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 8.0.13 |
| JWT Authentication | `Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.13 |
| Swagger / OpenAPI | `Swashbuckle.AspNetCore` 6.6.2 |
| Docker and Docker Compose | Multi-stage build on the official .NET 8 SDK and ASP.NET runtime images |

## Project Structure

```text
AcademicAttendanceApi/
├── .docker/
│   ├── .env.example                # Template for the local .docker/.env
│   ├── Dockerfile                  # Multi-stage build (SDK -> ASP.NET runtime)
│   ├── Dockerfile.dockerignore     # Keeps settings and secrets out of the build context
│   ├── build.cmd                   # Build and start the main API (Windows)
│   ├── build.sh                    # Build and start the main API (Linux / macOS / Git Bash)
│   ├── docker-compose.yml          # Main API  -> http://localhost:7001
│   └── docker-compose.test.yml     # Test API  -> http://localhost:7002
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext (extends the shared base context)
├── Migrations/                     # EF Core migration (InitialCreate is empty, creates no tables)
├── Properties/
│   └── launchSettings.json         # Local (non-Docker) launch profiles
├── Shared/
│   └── AcademicAttendance.Shared.dll  # Shared controllers, services, and extensions
├── .gitignore
├── AcademicAttendanceApi.csproj
├── AcademicAttendanceApi.http
├── Program.cs                      # Application startup and service registration
├── appsettings.example.json        # Template for the local appsettings.json
└── README.md
```

Local-only files such as `appsettings.json`, `appsettings.Development.json`, and `.docker/.env` are listed in `.gitignore` and are not part of the repository.

## Prerequisites

- [Docker](https://docs.docker.com/get-docker/) with the Docker Compose plugin (the `docker compose` command).
- A running **SQL Server** instance whose port is published on the host as **1401**. The API container does not connect by container name. It connects through the host's published port: `Server=host.docker.internal,1401`. The name `ms-sqlserver-1` appears only in a comment in `.docker/.env.example`, which describes the existing SQL Server container whose `sa` password goes in `SQL_SA_PASSWORD`.
- The database **`AcadamicAttendanceDb`** on that SQL Server instance (the original database).
- For the test environment only: a separate database named **`AcadamicAttendanceDb_Test`** on the same SQL Server instance. It must exist and be restored **before** you start the test API. Docker Compose does not create or restore it, and this repository contains no backup or restore script. A comment in `docker-compose.test.yml` describes it as an isolated copy of the original database, restored from a backup.
- Optional, for running without Docker: the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

> The database name is spelled `AcadamicAttendanceDb` throughout the configuration. Keep that spelling exactly.

> The `InitialCreate` migration in `Migrations/` is empty: its `Up` and `Down` methods contain no operations, so it creates no tables. This README does not run EF Core migrations, and the database and its schema must already be set up.

## Configuration and Environment Variables

In Docker, configuration is supplied through environment variables. `Dockerfile.dockerignore` excludes `appsettings*.json` and `.env` files from the build context, so no local settings or secrets are baked into the image.

### 1. Create `.docker/.env`

Run these commands from the repository root.

Windows (PowerShell or Command Prompt):

```powershell
copy .docker\.env.example .docker\.env
```

Linux / macOS / Git Bash:

```bash
cp .docker/.env.example .docker/.env
```

Then open `.docker/.env` and replace the placeholder values with your own.

### 2. Variables

| Variable | Required | Description | Default in Compose |
| --- | --- | --- | --- |
| `SQL_SA_PASSWORD` | Yes | `sa` password of your SQL Server instance | none (Compose stops with an error if it is not set) |
| `JWT_KEY` | Yes | Secret key used to sign JWTs | none (Compose stops with an error if it is not set) |
| `JWT_ISSUER` | No | JWT issuer | `academic-attendance-api` |
| `JWT_AUDIENCE` | No | JWT audience | `academic-attendance-client` |
| `JWT_ACCESS_TOKEN_MINUTES` | No | Access token lifetime in minutes | `15` |
| `JWT_REFRESH_TOKEN_DAYS` | No | Refresh token lifetime in days | `7` |
| `ASPNETCORE_ENVIRONMENT` | No | ASP.NET Core environment | `Development` |

Wrap values in single quotes, as `.env.example` does, so characters such as `$` are kept literally.

> ⚠️ **`.docker/.env` must never be committed to Git.** It holds your SQL Server password and JWT signing key. It is already excluded by `.gitignore` (`.env` and `.env.*`, with `.env.example` as the only exception). Only edit `.docker/.env.example` with placeholder values.

### Running without Docker (optional)

Copy `appsettings.example.json` to `appsettings.json` (also gitignored), fill in the connection string and `Jwt:Key`, and run `dotnet run`. The `http` launch profile listens on `http://localhost:5187` and opens `/swagger`.

## Running with Docker

All commands below are run from the **repository root**.

### Option A: helper script (build and start)

The scripts check that `.docker/.env` exists and then build the image and start the main API.

Windows:

```cmd
.docker\build.cmd
```

Linux / macOS / Git Bash:

```bash
./.docker/build.sh
```

### Option B: Docker Compose commands

Build the image (`webappapi:latest`):

```bash
docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml build
```

Start the main API:

```bash
docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml up -d
```

Both steps together (this is what the helper scripts run):

```bash
docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml up -d --build
```

### Access Swagger

When the container is running, open:

**<http://localhost:7001/swagger>**

The container listens on port `8080` internally, and Compose publishes it on host port `7001`. The main API is the `web-app-api` container, and it connects to the original database, `AcadamicAttendanceDb`.

## Test Environment

`.docker/docker-compose.test.yml` defines a second, isolated API instance so you can try the API without touching the original data.

| | Main API | Test API |
| --- | --- | --- |
| Compose file | `.docker/docker-compose.yml` | `.docker/docker-compose.test.yml` |
| Compose project | `webapp` | `webapp-test` |
| Service / container | `api` / `web-app-api` | `api-test` / `web-app-api-test` |
| Host port | **7001** | **7002** |
| Swagger | <http://localhost:7001/swagger> | <http://localhost:7002/swagger> |
| Database | `AcadamicAttendanceDb` (original) | **`AcadamicAttendanceDb_Test`** (isolated copy) |
| JWT issuer / audience | as configured | same values with a `-test` suffix |
| Image | builds `webappapi:latest` | reuses `webappapi:latest` (`pull_policy: never`) |

Key points:

- The test API connects to **`AcadamicAttendanceDb_Test`**, not to the original `AcadamicAttendanceDb`. Both databases live on the same SQL Server instance.
- `AcadamicAttendanceDb_Test` must already exist on that SQL Server instance and be restored **before** you start the test API. Docker Compose does not create or restore it.
- The JWT issuer and audience get a `-test` suffix, so tokens issued by the test API are rejected by the main API.
- The test Compose file never builds or pulls an image. **Build the image with the main Compose file first** (see [Running with Docker](#running-with-docker)).

Start the test API:

```bash
docker compose -p webapp-test --env-file .docker/.env -f .docker/docker-compose.test.yml up -d
```

Then open <http://localhost:7002/swagger>.

## Useful Docker Commands

Run from the repository root. The Compose commands use the same flags as the helper scripts.

| Action | Command |
| --- | --- |
| Build the image | `docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml build` |
| Start the main API | `docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml up -d` |
| Build and start the main API | `docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml up -d --build` |
| Start the test API | `docker compose -p webapp-test --env-file .docker/.env -f .docker/docker-compose.test.yml up -d` |
| Stop the main API | `docker compose -p webapp --env-file .docker/.env -f .docker/docker-compose.yml stop` |
| Stop the test API | `docker compose -p webapp-test --env-file .docker/.env -f .docker/docker-compose.test.yml stop` |
| View logs (main API) | `docker logs -f web-app-api` |
| View logs (test API) | `docker logs -f web-app-api-test` |
| List running containers | `docker ps` |
| List all containers | `docker ps -a` |

Use `Ctrl+C` to stop following logs. This does not stop the container.

## API Documentation

The API is documented with Swagger / OpenAPI and exposed at `/swagger`:

- Main API: <http://localhost:7001/swagger>
- Test API: <http://localhost:7002/swagger>
- Local `dotnet run` (`http` profile): <http://localhost:5187/swagger>

Swagger is the authoritative reference for the available routes, request and response models, and the bearer-token authorization options. It is generated at runtime from the controllers in the shared assembly (`AuthController` and `RolesController`), because the controller source code is not part of this repository.

To call a protected endpoint from Swagger, log in through the authentication endpoint to obtain an access token, then supply it as a bearer token with the **Authorize** button.

## Security Notes

- **Never commit `.docker/.env`.** It is gitignored, and only `.docker/.env.example` (placeholders only) belongs in the repository.
- `appsettings.json` and `appsettings.Development.json` are gitignored because they may contain credentials. Use `appsettings.example.json` as the template.
- The Docker build context excludes `appsettings*.json` and `.env` files (see `.docker/Dockerfile.dockerignore`), so secrets are not copied into the image. They are passed at run time as environment variables instead.
- `SQL_SA_PASSWORD` and `JWT_KEY` are required. Compose refuses to start if either is missing.
- Use a long, random value for `JWT_KEY`, and keep it different from the example placeholder.
- Tokens issued by the test API use a different issuer and audience, so they are not accepted by the main API.
- The test environment uses a separate database (`AcadamicAttendanceDb_Test`), so experiments there do not touch the original `AcadamicAttendanceDb`.
- This project is set up for local development and lab use. It is not documented or configured as a public production deployment.
- If a secret is ever committed by mistake, treat it as compromised: rotate the password or key, and remove it from the Git history.

## Author

**Pich Chanthorn**
GitHub: [pichchanthorn](https://github.com/pichchanthorn)
Repository: <https://github.com/pichchanthorn/AcademicAttendanceApi>
