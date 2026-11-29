# RutInventory

A warehouse inventory tracker: keep a catalogue of items and storage locations,
and track how much of each item is stored where. Stock comes in through
**receiving** and moves between locations through **transfers**, with the API
enforcing the rules (no negative stock, no duplicate SKUs, no deleting a
location that still holds stock).

**Live demo:** https://rutinventory.vercel.app

> Hosted on free tiers. The API sleeps after 15 minutes without traffic,
> so the first load can take up to a minute.

<img width="683" alt="Transfer stock form" src="https://github.com/user-attachments/assets/95b1fbd7-7cbe-4fc6-b8e1-7ca0e9be6710" />

## Tech stack

| Layer    | Tech                                                        |
| -------- | ----------------------------------------------------------- |
| Frontend | React 19, React Router, Tailwind CSS v4, Vite               |
| Backend  | ASP.NET Core minimal API (.NET 10), Entity Framework Core   |
| Database | PostgreSQL                                                  |
| Hosting  | Vercel (frontend), Render via Docker (API), Neon (database) |

## Screenshots

| Items | Item details | Transfer |
| ----- | ------------ | -------- |
| <img width="300" alt="Items list" src="https://github.com/user-attachments/assets/6a1285c9-b50d-4ae0-8c52-f5b6d32d0f6b" /> | <img width="300" alt="Item details with stock per location" src="https://github.com/user-attachments/assets/36eb6d5d-07ad-4790-a63f-4dccde2abd47" /> | <img width="300" alt="Transfer stock with validation" src="https://github.com/user-attachments/assets/ad052fa5-6dcc-41c0-808a-3930497389b7" /> |

## Features

- **Items:** list, add, view, edit and delete items (name, SKU, description)
- **Locations:** list, add, view, edit and delete locations (name, code)
- **Receive stock:** book incoming stock of an item into a location
- **Transfer stock:** move stock between locations. Only locations that hold the item can be the source, and you can't move more than is there.
- **Stock levels:** an overview of every item's quantity per location
- Item pages show which locations hold the item, and location pages show which items they hold.
- Loading placeholders, inline error messages with retry, and a 404 page

### Business rules

Enforced by the API:

- SKUs and location codes are unique.
- There is one stock level per item per location.
- Quantities must be positive.
- Items and locations that still have stock can't be deleted.

## Project structure

```
Inventory-API/
├── Dockerfile              builds the API image
├── Inventory.Api/          ASP.NET Core API
│   ├── Program.cs          app setup, CORS, endpoint registration
│   ├── Data/               DbContext, seeding, auto-migration
│   ├── DataMigrations/     EF Core migrations
│   ├── models/             Item, Location, StockLevel entities
│   ├── dtos/               request / response records
│   ├── endpoints/          Items, Locations and StockLevels endpoints
│   └── inventory.http      example requests
└── inventory-web/          React frontend
    └── src/
        ├── Pages/          one component per route (main.jsx holds the router)
        ├── components/     reusable UI (EntityList, EntityDetails, PageHeader, …)
        ├── hooks/          shared data-loading hooks
        ├── api/            fetch wrappers for each API resource
        ├── styles.js       shared Tailwind class strings
        └── index.css       Tailwind import + theme colors
```

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 20 or newer
- A running PostgreSQL server

### 1. Run the API

```bash
cd Inventory.Api
cp .env.example .env
```

Edit `.env` and set your Postgres connection string:

```
ConnectionStrings__DbConnection='Host=localhost;Database=inventory;Username=postgres;Password=your_password'
```

Then start it:

```bash
dotnet run
```

The API runs at **http://localhost:5123**. On startup it applies any pending migrations and seeds a few example items, locations and stock levels if the tables are empty. You don't need to run `dotnet ef database update` yourself.

### 2. Run the frontend

```bash
cd inventory-web
cp .env.example .env
npm install
npm run dev
```

Open **http://localhost:5173**.

`.env` holds a single setting, the API's base URL (without `/api`):

```
VITE_API_URL=http://localhost:5123
```

### Frontend scripts

| Command           | What it does                  |
| ----------------- | ----------------------------- |
| `npm run dev`     | Start the dev server          |
| `npm run build`   | Production build into `dist/` |
| `npm run preview` | Serve the production build    |
| `npm run lint`    | Run ESLint                    |

## API

All routes are under `/api`. Request and response bodies are JSON.

### Items: `/api/items`

| Method | Route   | Description                                         |
| ------ | ------- | --------------------------------------------------- |
| GET    | `/`     | List items                                          |
| GET    | `/{id}` | Get one item                                        |
| POST   | `/`     | Create `{ name, sku, description }`                 |
| PUT    | `/{id}` | Update an item                                      |
| DELETE | `/{id}` | Delete (`409 Conflict` if the item still has stock) |

### Locations: `/api/locations`

| Method | Route   | Description                                             |
| ------ | ------- | ------------------------------------------------------- |
| GET    | `/`     | List locations                                          |
| GET    | `/{id}` | Get one location                                        |
| POST   | `/`     | Create `{ name, code }`                                 |
| PUT    | `/{id}` | Update a location                                       |
| DELETE | `/{id}` | Delete (`409 Conflict` if the location still has stock) |

### Stock levels: `/api/stocklevels`

| Method | Route                    | Description                                                     |
| ------ | ------------------------ | --------------------------------------------------------------- |
| GET    | `/`                      | List all stock levels                                           |
| GET    | `/{id}`                  | Get one stock level                                             |
| GET    | `/item/{itemId}`         | Stock of one item across locations                              |
| GET    | `/location/{locationId}` | Stock held at one location                                      |
| POST   | `/receive`               | Add stock `{ itemId, locationId, quantity }`                    |
| POST   | `/transfer`              | Move stock `{ itemId, fromLocationId, toLocationId, quantity }` |
| PUT    | `/{id}`                  | Set the quantity `{ quantity }`                                 |
| DELETE | `/{id}`                  | Delete a stock level                                            |

The stock level `GET` routes return:

```json
{ "id": 4, "itemId": 1, "locationId": 1, "itemName": "Item 1", "locationName": "Location 1", "quantity": 100 }
```

[`Inventory.Api/inventory.http`](Inventory.Api/inventory.http) has ready-made requests you can run from VS Code or Rider. In development, the OpenAPI document is served at `/openapi/v1.json`.

## Deployment

| Part     | Host   | How                                                            |
| -------- | ------ | -------------------------------------------------------------- |
| Frontend | Vercel | Builds `inventory-web/` on every push to `main`                |
| API      | Render | Docker image from the root `Dockerfile`, auto-deploys on push  |
| Database | Neon   | Managed Postgres; migrations run automatically on API startup  |

Environment variables:

| Where  | Variable                          | Purpose                                                      |
| ------ | --------------------------------- | ------------------------------------------------------------ |
| Render | `ConnectionStrings__DbConnection` | Postgres connection string                                   |
| Render | `FrontendOrigins`                 | Allowed CORS origins, comma-separated, no trailing slash     |
| Vercel | `VITE_API_URL`                    | API base URL, without `/api`                                 |

- The API listens on `$PORT` (set by Render), falling back to `8080`.
- In development, `FrontendOrigins` comes from `appsettings.Development.json` (`http://localhost:5173`).
- [`inventory-web/vercel.json`](inventory-web/vercel.json) rewrites every path to `index.html`, so direct links like `/items/3` work.

## Planned

- Authentication (ASP.NET Core Identity + JWT)
- Dashboard: totals, stock per location, low-stock alerts
- Movement history for every receive and transfer
- Search and filtering on lists
- TypeScript
