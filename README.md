# Kora PC

A PC build configurator built with ASP.NET Core MVC: a parts catalog, per-category component selection, build progress, a running total, and an admin panel for managing products.

## Tech stack

- **ASP.NET Core MVC** (.NET 10) + Razor
- **Entity Framework Core 10** + **PostgreSQL** (Npgsql provider)
- **Bootstrap 5.3** — UI foundation
- Product photos are stored as `bytea` in PostgreSQL

## Features

- Landing page describing the service
- Configurator at `/builder`: 10 categories, one product per category, replace/remove selection, "N of 10" progress, total price, summary of selected parts, clear build
- Admin panel at `/Admin`:
  - product list grouped by category
  - search by name, brand and description
  - create, edit and delete products
  - product photo upload (JPEG/PNG up to 2 MB)
- The catalog of 10 categories and 50 products is seeded automatically on first start
- Cart at `/Cart`: add products from cards, quantity, order total, remove items and clear

## Screenshots

### Landing page

![Kora PC landing page](docs/screenshots/home.png)

### Configurator

Selected products are highlighted; progress and total price update live; the category list with selection status is on the left.

![Kora PC configurator](docs/screenshots/builder.png)

### Cart

A list of added products, quantity, final total and item removal.

![Kora PC cart](docs/screenshots/cart.png)

### Admin panel

Product list grouped by category, search, and edit/delete actions.

![Kora PC admin panel](docs/screenshots/admin.png)

### Product editing

A form with product fields, specs and a preview of the current photo.

![Kora PC product editing](docs/screenshots/admin-edit.png)

## Running the project

Requirements: `.NET SDK 10` and a running PostgreSQL instance.

1. Create the database and user (example):

```sql
CREATE ROLE kora LOGIN PASSWORD 'your_password';
CREATE DATABASE kora_pc OWNER kora;
```

2. The connection string lives in `src/KoraPc.Web/appsettings.Development.json` (key `KoraDb`). Put your real password locally: create `appsettings.Development.local.json` next to it (this file is in `.gitignore`) and override `ConnectionStrings:KoraDb` there. The example below sets the same connection as the template.

```json
{
  "ConnectionStrings": {
    "KoraDb": "Host=localhost;Port=5432;Database=kora_pc;Username=kora;Password=your_password"
  }
}
```

3. Apply the migration:

```bash
dotnet ef database update --project src/KoraPc.Web
```

4. Run the application:

```bash
dotnet run --project src/KoraPc.Web
```

By default the app listens on the address from `Properties/launchSettings.json`. The catalog is seeded from `Data/Seed/Catalog.json` on first start.

## Routes

| URL | Purpose |
|---|---|
| `/` | Landing page |
| `/builder` | Build configurator |
| `/Cart` | Customer cart |
| `/Admin` | Catalog management panel |

## Project structure

- `src/KoraPc.Web/Models` — domain models and form models
- `src/KoraPc.Web/Data` — `DbContext`, repository, JSON seed
- `src/KoraPc.Web/Controllers` — MVC controllers
- `src/KoraPc.Web/Views` — Razor views and View Components
- `docs/MIGRATION-PLAN.md` — migration plan and change log

> The project does not use API or OpenAPI: the interface is fully server-side on MVC + Razor.
