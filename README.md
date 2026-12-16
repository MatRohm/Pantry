# Pantry

> [!WARNING]
> **KI-Hinweis:** Dieses Repository wurde vollständig mit KI-Unterstützung
> entwickelt. Code, Tests, Dokumentation und Konfiguration entstanden im Dialog
> mit einem KI-Agenten und wurden nicht durchgehend manuell geprüft. Übernimm
> Änderungen daher nicht ungeprüft in den Produktivbetrieb.

Self-hosted Lebensmittel-Inventar mit .NET MAUI App und ASP.NET Core API.

> **Status:** Minimales, lauffähiges Grundgerüst. Es enthält noch keine fachliche
> Logik, keine Datenbank und keine Authentifizierung. Der nächste Ausbauschritt
> ist in [docs/implementation-plan.md](docs/implementation-plan.md) beschrieben.

## Voraussetzungen

| Werkzeug | Version / Hinweis |
| --- | --- |
| .NET SDK | 10.0.1xx (via `global.json` auf 10.0.116 gepinnt, `rollForward: latestFeature`) |
| MAUI-Workload Android | `dotnet workload install maui-android` |
| MAUI-Workload iOS | Nur auf macOS mit Xcode: `dotnet workload install maui-ios` |
| Android SDK / Emulator | Wird durch die MAUI-Workload bzw. Android Studio bereitgestellt |
| Git | Für Versionsverwaltung und Beads-Sync |

Unter Linux muss die Workload-Installation ggf. mit erhöhten Rechten erfolgen, da
sie in das .NET-Installationsverzeichnis schreibt.

## Schnellstart API

```bash
dotnet restore src/Pantry.Api/Pantry.Api.csproj
dotnet run --project src/Pantry.Api
```

Die API läuft danach unter `http://localhost:5080`.

| Endpunkt | Zweck |
| --- | --- |
| `GET /` | Service-Informationen |
| `GET /health` | Health Check |
| `GET /api/v1/ping` | Minimaler API-v1-Endpunkt |
| `GET /openapi/v1.json` | OpenAPI-Dokument (nur Development) |

Beispiel:

```bash
curl http://localhost:5080/health
curl http://localhost:5080/api/v1/ping
```

Die Datei `src/Pantry.Api/Pantry.Api.http` enthält die Requests für Rider/VS Code.

## Mobile App bauen

```bash
dotnet workload restore src/Pantry.Mobile/Pantry.Mobile.csproj

# Android (Linux, macOS, Windows)
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-android

# iOS (nur macOS)
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-ios
```

Start im Android-Emulator (Emulator muss laufen):

```bash
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj \
  -t:Run -f net10.0-android
```

### API-Adresse der App

Die Basisadresse steht in `src/Pantry.Mobile/Configuration/ApiEndpoints.cs`:

- Android-Emulator: `http://10.0.2.2:5080/` (Host-Rechner)
- iOS-Simulator: `http://localhost:5080/`
- Echtes Smartphone: LAN-Adresse des Servers eintragen, z. B.
  `http://192.168.1.20:5080/`, und die API mit `--urls http://0.0.0.0:5080`
  starten.

Für lokale Entwicklung ist unverschlüsseltes HTTP gezielt nur für
`10.0.2.2` und `localhost` erlaubt (Android Network Security Config bzw.
iOS ATS `NSAllowsLocalNetworking`). Produktivzugriffe sollen ausschließlich
über HTTPS laufen.

## Projektstruktur

```
Pantry/
├── Pantry.sln
├── src/
│   ├── Pantry.Api/           ASP.NET Core Minimal API (net10.0)
│   └── Pantry.Mobile/        .NET MAUI App (Android, iOS)
├── docs/
│   └── implementation-plan.md
├── global.json
└── README.md
```

Die im Gesamtauftrag vorgesehenen Projekte `Pantry.Core`, `Pantry.Infrastructure`,
`Pantry.Shared` und `tests/` werden in Phase 1 bzw. 2 ergänzt, sobald die
fachliche Logik beginnt. Aktuell bewusst minimal gehalten.

### Mobile-Struktur

```
src/Pantry.Mobile/
├── Views/               XAML-Seiten
├── ViewModels/          MVVM ViewModels (CommunityToolkit.Mvvm)
├── Services/            API-Zugriff
├── Configuration/       Zentrale Endpunkt-Konfiguration
├── Platforms/           Android- und iOS-spezifische Dateien
└── Resources/           App-Icon und Splashscreen
```

`Shell` und Dependency Injection sind eingerichtet; das Haupt-ViewModel wird
per Konstruktor injiziert. Die Startseite prüft die Erreichbarkeit der API.

## Verwendete Pakete

| Projekt | Paket | Version |
| --- | --- | --- |
| Pantry.Api | Microsoft.AspNetCore.OpenApi | 10.0.16 |
| Pantry.Mobile | Microsoft.Maui.Controls | 10.0.130 |
| Pantry.Mobile | CommunityToolkit.Mvvm | 8.4.2 |
| Pantry.Mobile | Microsoft.Extensions.Logging.Debug | 10.0.16 |

Ziel-Frameworks: `net10.0` (API), `net10.0-android` und `net10.0-ios` (Mobile).

## Build-Prüfung

- `dotnet build src/Pantry.Api/Pantry.Api.csproj` → erfolgreich, 0 Warnungen.
- `dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-android` →
  benötigt die MAUI-Workload `maui-android`. In der aktuellen
  Entwicklungs-Umgebung ist diese Workload nicht installiert, daher wurde der
  Mobile-Build hier nicht ausgeführt.
- iOS-Builds sind grundsätzlich nur auf macOS mit Xcode möglich.

## Beads (Issue Tracking)

Das Repository nutzt [Beads](https://github.com/gastownhall/beads) für die
Aufgabenplanung. Die Daten liegen lokal in `.beads/` (Dolt).

```bash
bd ready          # verfügbare Aufgaben
bd list           # alle Aufgaben
bd show <id>      # Details
```

## Sicherheit

- Keine Zugangsdaten oder Secrets im Quellcode.
- `.env`-Dateien und lokale Konfigurationen sind in `.gitignore` ausgeschlossen.
- Die aktuelle API hat noch keine Benutzerverwaltung; sie ist ausschließlich für
  die lokale Entwicklung gedacht und darf nicht öffentlich exponiert werden.

## Lizenz

[MIT](LICENSE) © 2026 Matthias Rohrmoser
