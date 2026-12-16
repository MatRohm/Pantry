# Implementierungsplan – Pantry MVP

Dieser Plan beschreibt die nächsten Ausbaustufen nach dem aktuellen
Grundgerüst (Phase 0). Jede Phase soll für sich buildbar und testbar bleiben.
Die Aufgaben werden in Beads gepflegt (`bd ready`, `bd list`).

## Phase 0 – Grundgerüst (abgeschlossen)

- Solution `Pantry.sln`, API- und MAUI-Projekt
- Minimal API mit Health Check, Ping, OpenAPI und ProblemDetails
- MAUI-App mit Shell, DI, MVVM und API-Erreichbarkeitsprüfung
- README, Paketversionen, Beads-Initialisierung

## Phase 1 – Domain und Persistenz

**Ziel:** Fachliches Fundament ohne UI-Abhängigkeiten.

1. Projekte `Pantry.Core`, `Pantry.Infrastructure`, `Pantry.Shared` sowie
   `tests/Pantry.UnitTests` und `tests/Pantry.IntegrationTests` anlegen und
   referenzieren.
2. Domain Entities: `Household`, `HouseholdMember`, `Product`, `InventoryItem`,
   `Category`, `Location`, `ShoppingListItem`, `StockMovement`.
3. Invarianten und Validierungen: eindeutiger Barcode je Haushalt, positive
   Mengen, gültige Einheiten, keine Lagerbewegung ohne Inventareintrag.
4. EF-Core-`DbContext` mit PostgreSQL-Provider, Snake-Case-Namen, Indizes und
   Constraints (u. a. Unique-Index auf `(HouseholdId, Barcode)`).
5. Erste Migration und lokale Entwicklung via Docker Compose (PostgreSQL).
6. Unit Tests für die wichtigsten Invarianten.

**Definition of Done:** `dotnet build` und Unit Tests laufen; Migration erzeugt
ein vollständiges Schema.

## Phase 2 – API, Identity und Autorisierung

1. ASP.NET Core Identity mit Passwort-Hashing und Token-Endpunkten
   (Access-/Refresh-Token, sichere Claims).
2. Haushaltsbasierte Autorisierung: jeder Zugriff wird gegen die
   `HouseholdId` des angemeldeten Benutzers geprüft.
3. Versionierte Minimal-API-Endpunkte:
   - Produkte: Liste (Suche, Filter, Pagination), Detail, Anlegen, Ändern,
     Löschen nur ohne Bestandsreferenzen
   - Inventar: Liste, Anlegen, Detail, Mengenänderung als `StockMovement`
   - Kategorien und Lagerorte
   - Einkaufsliste inkl. Abschließen und Übernahme ins Inventar
4. DTOs in `Pantry.Shared`, Validierung, konsistente ProblemDetails-Fehler.
5. OpenAPI-Annotationen und Integrationstests inkl. Haushalts-Trennung.

**Definition of Done:** Swagger/OpenAPI vollständig; Integrationstests für
Berechtigungen und CRUD grün.

## Phase 3 – Mobile App: Navigation und Inventar

1. Shell-Navigation mit Tabs: Dashboard, Inventar, Scannen, Einkaufsliste,
   Produkte.
2. SQLite-Datenbank (sqlite-net-pcl) mit Tabellen für Produkte, Inventar,
   Kategorien, Lagerorte, Einkaufsliste, Outbox und Sync-Metadaten.
3. MVVM-Seiten für Inventar (Suche, Kategorie-/Lagerortfilter, Mengen ändern)
   und Produktdetails/-bearbeitung.
4. Dashboard mit Kennzahlen, bald ablaufenden Produkten und Einkaufsliste.
5. Anbindung an die REST API inkl. Token-Speicherung im `SecureStorage`.

**Definition of Done:** App lässt sich auf Android/iOS installieren und zeigt
lokale Daten auch ohne Server.

## Phase 4 – Barcode und Open Food Facts

1. ZXing.Net.Maui einbinden, Kamera-Berechtigungen für Android/iOS konfigurieren
   und Fehlerfälle (verweigerte Berechtigung, kein Kamera-Zugriff) behandeln.
2. Barcode-Scan → lokale Suche → API-Suche → Open-Food-Facts-Fallback.
3. Open-Food-Facts-Client in `Pantry.Infrastructure` mit Timeout,
   Fehlerbehandlung und lokalem Cache (Produktdaten werden beim Übernehmen
   lokal gespeichert).
4. Manuelles Anlegen bei unbekanntem Barcode.

**Definition of Done:** EAN-13/UPC-Scan legt ein Produkt an, auch wenn Open
Food Facts nicht erreichbar ist.

## Phase 5 – Offline-First und Synchronisation

1. Änderungen immer lokal schreiben und in einer Outbox protokollieren.
2. `GET /api/v1/sync?since=...` und `POST /api/v1/sync` implementieren.
3. Idempotente Verarbeitung über Client-Operation-IDs; Bestandsänderungen
   werden als einzelne `StockMovement`-Operationen übertragen (kein
   Last-Write-Wins auf Mengen).
4. Konfliktbehandlung: serverseitige Versionsprüfung, Konflikte als
   nachvollziehbare Antwort, erneutes Anwenden der Outbox ohne Duplikate.
5. Automatischer Sync bei Verbindungsrückkehr (Connectivity-API) und manuell.
6. Tests für Idempotenz, doppelte Requests und parallele Entnahmen.

**Definition of Done:** Zwei Geräte können offline arbeiten und synchronisieren,
ohne Bestandsänderungen zu verlieren oder doppelt zu verbuchen.

## Phase 6 – Deployment und Betrieb

1. Dockerfile für die API (Multi-Stage, Non-Root-User, Health Check).
2. Docker Compose mit PostgreSQL (persistentes Volume, internes Netz) und
   optionalem Caddy-Proxy.
3. Migrationsstrategie beim Start/Deployment, Secrets ausschließlich über
   Umgebungsvariablen.
4. Backup-/Restore-Dokumentation (`pg_dump`/`pg_restore`), Restart-Policies.
5. Raspberry-Pi-Tauglichkeit prüfen (ARM64-Images).

**Definition of Done:** `docker compose up` startet ein funktionsfähiges
Backend; Backup und Restore sind dokumentiert und getestet.

## Teststrategie

| Ebene | Inhalt |
| --- | --- |
| Unit Tests | Domain-Invarianten, Mengenberechnung, Konfliktlogik |
| Integrationstests | API-CRUD, Authentifizierung, Haushalts-Autorisierung, Sync |
| Mobile-Tests | ViewModel-Logik, lokale Outbox, Sync-Ablauf |

## Risiken und Entscheidungen

- **Konflikte:** Mengen werden nie als absoluter Wert synchronisiert, sondern
  als Bewegungen; dadurch bleiben parallele Entnahmen erhalten.
- **Externe API:** Open Food Facts ist optional; Ausfälle blockieren weder Scan
  noch manuelles Anlegen.
- **Secrets:** keine Default-Passwörter; Docker Compose liest `.env`.
- **MAUI-Builds:** Android ist unter Linux baubar, iOS erfordert macOS.
