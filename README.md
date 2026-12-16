# Pantry

> [!WARNING]
> **AI notice:** This repository was developed entirely with AI assistance.
> Code, tests, documentation and configuration were produced in a dialogue
> with an AI agent.

Self-hosted food inventory with a .NET MAUI app and an ASP.NET Core API.

> **Status:** Minimal, working skeleton. It contains no business logic yet, no
> database and no authentication. The next step is described in
> [docs/implementation-plan.md](docs/implementation-plan.md).

## Prerequisites

| Tool | Version / note |
| --- | --- |
| .NET SDK | 10.0.1xx (pinned to 10.0.116 via `global.json`, `rollForward: latestFeature`) |
| MAUI workload Android | `dotnet workload install maui-android` |
| MAUI workload iOS | Only on macOS with Xcode: `dotnet workload install maui-ios` |
| Android SDK / emulator | Provided by the MAUI workload or Android Studio |
| Git | For version control and Beads sync |

On Linux the workload installation may require elevated privileges, because it
writes into the .NET installation directory.

## API quick start

```bash
dotnet restore src/Pantry.Api/Pantry.Api.csproj
dotnet run --project src/Pantry.Api
```

The API then listens on `http://localhost:5080`.

| Endpoint | Purpose |
| --- | --- |
| `GET /` | Service information |
| `GET /health` | Health check |
| `GET /api/v1/ping` | Minimal API v1 endpoint |
| `GET /openapi/v1.json` | OpenAPI document (development only) |

Example:

```bash
curl http://localhost:5080/health
curl http://localhost:5080/api/v1/ping
```

The file `src/Pantry.Api/Pantry.Api.http` contains the requests for Rider/VS Code.

## Building the mobile app

```bash
dotnet workload restore src/Pantry.Mobile/Pantry.Mobile.csproj

# Android (Linux, macOS, Windows)
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-android

# iOS (macOS only)
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-ios
```

Run in the Android emulator (the emulator must be running):

```bash
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj \
  -t:Run -f net10.0-android
```

### API address used by the app

The base address lives in `src/Pantry.Mobile/Configuration/ApiEndpoints.cs`:

- Android emulator: `http://10.0.2.2:5080/` (the host machine)
- iOS simulator: `http://localhost:5080/`
- Physical phone: enter the LAN address of the server, for example
  `http://192.168.1.20:5080/`, and start the API with
  `--urls http://0.0.0.0:5080`.

For local development, unencrypted HTTP is allowed only for `10.0.2.2` and
`localhost` (Android network security config and iOS ATS
`NSAllowsLocalNetworking` respectively). Production traffic must use HTTPS
exclusively.

## Architecture

Three projects, dependencies point in one direction:

```
Pantry.Mobile ──┐
                ├──► Pantry.Domain
Pantry.Api    ──┘
```

| Project | Role |
| --- | --- |
| `Pantry.Domain` | Domain core (domain-driven design): entities, value objects, aggregates, invariants. Holds all business logic, with no dependency on API, UI or database. |
| `Pantry.Api` | Application and delivery layer: use cases, orchestration, persistence, endpoints. Most of the work happens here. |
| `Pantry.Mobile` | Pure view layer: pages, view models, navigation, local storage and sync. Contains no business logic. |

The app follows an **offline-first approach**: without a reachable API it stays
fully usable. Local data is the primary source for display, writes go local
first (outbox) and are synchronised later. A missing connection is the normal
case, not an error state. Because rules must hold offline as well as online,
they live in `Pantry.Domain` and not in the API.

The binding rules for this layering are in
[.claude/CLAUDE.md](.claude/CLAUDE.md) (section "Architecture Overview"), which
is where the AI agents read them.

## Docker

The API ships as a multi-stage image: the SDK stage restores and publishes, the
ASP.NET Core runtime stage runs as the non-root `app` user on port `8080`.

```bash
docker build -t pantry-api .

docker run --rm -p 5080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  pantry-api
```

The API is then reachable at `http://localhost:5080`, the same address the app
expects. The image contains only `Pantry.Api` and `Pantry.Domain`; the MAUI
project is excluded because it needs the `maui-android` workload and never runs
server-side. Local artefacts (`bin/`, `obj/`, `.beads/`, `global.json`) are kept
out of the build context by [.dockerignore](.dockerignore) — the image uses the
SDK that ships with the `sdk:10.0` tag.

## Project structure

```
Pantry/
├── Pantry.slnx
├── src/
│   ├── Pantry.Api/           ASP.NET Core Minimal API (net10.0)
│   ├── Pantry.Domain/        Domain core, no dependencies
│   └── Pantry.Mobile/        .NET MAUI app (Android, iOS)
├── docs/
│   └── implementation-plan.md
├── global.json
└── README.md
```

The projects `Pantry.Infrastructure`, `Pantry.Shared` and `tests/` are still
planned and will be added in phase 1 and 2, once the business logic begins.
Deliberately minimal for now.

### Mobile structure

```
src/Pantry.Mobile/
├── Views/               XAML pages
├── ViewModels/          MVVM view models (CommunityToolkit.Mvvm)
├── Services/            API access
├── Configuration/       Central endpoint configuration
├── Platforms/           Android- and iOS-specific files
└── Resources/           App icon and splash screen
```

`Shell` and dependency injection are set up; the main view model is injected
through its constructor. The start page checks whether the API is reachable.

## Packages in use

| Project | Package | Version |
| --- | --- | --- |
| Pantry.Api | Microsoft.AspNetCore.OpenApi | 10.0.16 |
| Pantry.Mobile | Microsoft.Maui.Controls | 10.0.130 |
| Pantry.Mobile | CommunityToolkit.Mvvm | 8.4.2 |
| Pantry.Mobile | Microsoft.Extensions.Logging.Debug | 10.0.16 |

Target frameworks: `net10.0` (API), `net10.0-android` and `net10.0-ios` (mobile).

## Build verification

- `dotnet build src/Pantry.Api/Pantry.Api.csproj` → succeeds, 0 warnings.
- `dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-android` →
  requires the `maui-android` MAUI workload. That workload is not installed in
  the current development environment, so the mobile build was not run here.
- iOS builds are only possible on macOS with Xcode in principle.

## Beads (issue tracking)

The repository uses [Beads](https://github.com/gastownhall/beads) for task
planning. The data lives locally in `.beads/` (Dolt).

```bash
bd ready          # available tasks
bd list           # all tasks
bd show <id>      # details
```

## Security

- No credentials or secrets in the source code.
- `.env` files and local configuration are excluded via `.gitignore`.
- The current API has no user management yet; it is intended for local
  development only and must not be exposed publicly.

## License

[MIT](LICENSE) © 2026 Matthias Rohrmoser
