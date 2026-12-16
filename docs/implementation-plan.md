# Implementation plan – Pantry MVP

This plan describes the next stages after the current skeleton (phase 0). Every
phase must remain buildable and testable on its own. The tasks are tracked in
Beads (`bd ready`, `bd list`).

Binding for all phases is the architecture from `.claude/CLAUDE.md`: business
logic belongs in `Pantry.Domain`, application logic and endpoints in
`Pantry.Api`, and the app stays a pure view layer that works offline.

## Phase 0 – Skeleton (done)

- Solution `Pantry.slnx`, API and MAUI project
- `Pantry.Domain` project as the domain core, referenced by API and app
- Minimal API with health check, ping, OpenAPI and ProblemDetails
- MAUI app with shell, DI, MVVM and API reachability check
- README, package versions, Beads initialisation

## Phase 1 – Domain and persistence

**Goal:** A business foundation without UI dependencies.

1. Create and reference the projects `Pantry.Infrastructure`, `Pantry.Shared`,
   `tests/Pantry.UnitTests` and `tests/Pantry.IntegrationTests`.
2. Domain entities: `Household`, `HouseholdMember`, `Product`, `InventoryItem`,
   `Category`, `Location`, `ShoppingListItem`, `StockMovement`.
3. Invariants and validation: unique barcode per household, positive
   quantities, valid units, no stock movement without an inventory entry.
4. EF Core `DbContext` with the PostgreSQL provider, snake-case names, indexes
   and constraints (including a unique index on `(HouseholdId, Barcode)`).
5. First migration and local development via Docker Compose (PostgreSQL).
6. Unit tests for the most important invariants.

**Definition of done:** `dotnet build` and the unit tests pass; the migration
produces a complete schema.

## Phase 2 – API, identity and authorisation

1. ASP.NET Core Identity with password hashing and token endpoints
   (access/refresh tokens, secure claims).
2. Household-based authorisation: every access is checked against the
   `HouseholdId` of the signed-in user.
3. Versioned minimal API endpoints:
   - Products: list (search, filter, pagination), detail, create, update,
     delete only without stock references
   - Inventory: list, create, detail, quantity change as a `StockMovement`
   - Categories and locations
   - Shopping list including completion and transfer into inventory
4. DTOs in `Pantry.Shared`, validation, consistent ProblemDetails errors.
5. OpenAPI annotations and integration tests, including household isolation.

**Definition of done:** Swagger/OpenAPI complete; integration tests for
authorisation and CRUD are green.

## Phase 3 – Mobile app: navigation and inventory

1. Shell navigation with tabs: dashboard, inventory, scan, shopping list,
   products.
2. SQLite database (sqlite-net-pcl) with tables for products, inventory,
   categories, locations, shopping list, outbox and sync metadata.
3. MVVM pages for inventory (search, category/location filter, changing
   quantities) and product detail/edit.
4. Dashboard with key figures, soon-expiring products and the shopping list.
5. Connection to the REST API including token storage in `SecureStorage`.

**Definition of done:** The app installs on Android and shows local data even
without a server.

## Phase 4 – Barcode and Open Food Facts

1. Integrate ZXing.Net.Maui, configure camera permissions for Android and
   handle error cases (denied permission, no camera access).
2. Barcode scan → local search → API search → Open Food Facts fallback.
3. Open Food Facts client in `Pantry.Infrastructure` with timeout, error
   handling and a local cache (product data is stored locally when adopted).
4. Manual creation for unknown barcodes.

**Definition of done:** An EAN-13/UPC scan creates a product even when Open Food
Facts is unreachable.

## Phase 5 – Offline-first and synchronisation

1. Always write changes locally and record them in an outbox.
2. Implement `GET /api/v1/sync?since=...` and `POST /api/v1/sync`.
3. Idempotent processing via client operation IDs; stock changes are
   transmitted as individual `StockMovement` operations (no last-write-wins on
   quantities).
4. Conflict handling: server-side version checks, conflicts as a traceable
   response, replaying the outbox without duplicates.
5. Automatic sync when connectivity returns (Connectivity API) and manually.
6. Tests for idempotency, duplicate requests and parallel withdrawals.

**Definition of done:** Two devices can work offline and synchronise without
losing or double-booking stock changes.

## Phase 6 – Deployment and operations

1. Dockerfile for the API (multi-stage, non-root user, health check).
2. Docker Compose with PostgreSQL (persistent volume, internal network) and an
   optional Caddy proxy.
3. Migration strategy on start/deployment, secrets exclusively via environment
   variables.
4. Backup/restore documentation (`pg_dump`/`pg_restore`), restart policies.
5. Verify Raspberry Pi suitability (ARM64 images).

**Definition of done:** `docker compose up` starts a working backend; backup and
restore are documented and tested.

## Test strategy

| Level | Content |
| --- | --- |
| Unit tests | Domain invariants, quantity calculation, conflict logic |
| Integration tests | API CRUD, authentication, household authorisation, sync |
| Mobile tests | View model logic, local outbox, sync flow |

## Risks and decisions

- **Conflicts:** Quantities are never synchronised as an absolute value but as
  movements; this preserves parallel withdrawals.
- **External API:** Open Food Facts is optional; outages block neither scanning
  nor manual creation.
- **Secrets:** no default passwords; Docker Compose reads `.env`.
- **MAUI builds:** the app targets Android only and builds on Linux, macOS and
  Windows; no Apple toolchain is involved.
