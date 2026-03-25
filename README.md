# VertigoCaffe QR Menu Platform

Enterprise-style full-stack QR menu solution for cafes and restaurants, built with ASP.NET Core and React.

This platform enables:
- centralized menu management through an admin/back-office interface
- customer-facing QR browsing experience on mobile devices
- role-based user management for staff
- dynamic menu/category/product retrieval through API endpoints

---

## Table of Contents

- [Product Overview](#product-overview)
- [Key Features](#key-features)
- [System Architecture](#system-architecture)
- [Repository Structure](#repository-structure)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Authentication and Roles](#authentication-and-roles)
- [API Reference (QR Frontend)](#api-reference-qr-frontend)
- [Development Workflow](#development-workflow)
- [Troubleshooting](#troubleshooting)
- [Quality Notes and Technical Debt](#quality-notes-and-technical-debt)
- [Roadmap Suggestions](#roadmap-suggestions)

---

## Product Overview

VertigoCaffe is designed as a two-surface application:

1. **Back-office (Admin Surface)**
   - Used by staff to manage categories, products, add-ons, images, and users.
   - Includes authentication and role-based authorization.

2. **QR Menu (Customer Surface)**
   - A React-based UI that customers open by scanning a QR code.
   - Reads live data from backend endpoints and displays menu hierarchy, details, and images.

The solution is intentionally split so business users and customers have independent, optimized interfaces while sharing one data model and one source of truth.

---

## Key Features

- Full CRUD flow for menu items (categories, products, add-ons)
- Hierarchical navigation (`Kategorija` -> `Proizvod` -> appendices/add-ons)
- Product image support and static image serving
- Role-based identity (`ADMIN`, `MODERATOR`)
- Seeded startup behavior (roles, default admin, initial types)
- API-first menu loading for customer-facing React app
- Local dev support with React proxy and environment-based API targeting

---

## System Architecture

High-level data flow:

1. **Admin user** manages menu content via `VertigoCaffe` MVC pages.
2. **EF Core + SQL Server** persist menu and identity data.
3. **Customer React app** (`VertigoCaffeMenu/ClientApp`) calls backend API endpoints.
4. **Backend API** returns JSON payloads and image resources.
5. **React app** renders cards/products/details dynamically.

This architecture keeps business logic centralized in backend services while frontend stays focused on presentation and interaction.

---

## Repository Structure

- `VertigoCaffe/`
  - Primary ASP.NET Core backend application
  - MVC admin pages + public endpoints used by QR client
  - Identity UI and authentication pipeline

- `VertigoCaffeSolution/DataAccess/`
  - EF Core `DbContext`
  - repositories and unit-of-work abstractions
  - migrations and database initializer

- `VertigoCaffeSolution/Models/`
  - domain entities (`Card`, `Type`, `ApplicationUser`, etc.)
  - view models used by MVC views/controllers

- `VertigoCaffeSolution/Utility/`
  - shared constants, static details, common utility classes

- `VertigoCaffeMenu/`
  - ASP.NET host project for React SPA

- `VertigoCaffeMenu/ClientApp/`
  - customer-facing React application
  - API calls, category browsing, product details rendering

---

## Technology Stack

### Backend
- ASP.NET Core MVC + Razor Pages
- ASP.NET Core Identity (custom `ApplicationUser`)
- Entity Framework Core
- SQL Server / LocalDB

### Frontend
- React (Create React App)
- JavaScript (functional components + hooks)
- Proxy middleware (`http-proxy-middleware`)

### Tooling
- .NET SDK
- Node.js / npm
- Visual Studio or VS Code / Cursor

---

## Getting Started

### Prerequisites

- .NET SDK installed
- Node.js (LTS recommended)
- SQL Server LocalDB (or accessible SQL Server instance)
- Trusted local HTTPS certificates (`dotnet dev-certs https --trust`)

### 1) Run backend (`VertigoCaffe`)

```bash
dotnet run --project VertigoCaffe/VertigoCaffe.csproj
```

Expected default URLs:
- `https://localhost:7022`
- `http://localhost:5050`

### 2) Run QR frontend (`VertigoCaffeMenu/ClientApp`)

```bash
cd VertigoCaffeMenu/ClientApp
npm install
npm start
```

Expected default frontend URL:
- `https://localhost:44440`

### 3) Verify end-to-end communication

From browser or HTTP client, verify:
- `https://localhost:7022/customer/home/proizvodi`

If this endpoint responds with JSON, React should be able to render the menu.

---

## Configuration

### Backend connection string

File:
- `VertigoCaffe/appsettings.json`

Key:
- `ConnectionStrings:DefaultConnection`

### Frontend environment variables

Create:
- `VertigoCaffeMenu/ClientApp/.env` or `.env.development`

Template:

```env
REACT_APP_API_BASE_URL=https://localhost:7022
QR_MENU_API_PROXY_TARGET=https://localhost:7022
```

Notes:
- `REACT_APP_API_BASE_URL` is used by React fetch helpers.
- `QR_MENU_API_PROXY_TARGET` is used by `setupProxy.js`.
- Both should point to the backend host, not the frontend host.

---

## Authentication and Roles

Identity is configured around `ApplicationUser` and role-based authorization.

Current default roles:
- `ADMIN`
- `MODERATOR`

Default seeded admin account:
- **Email / Username:** `admin@vertigocaffe.local`
- **Password:** `Admin123!`

Security note:
- rotate/change the default credentials immediately outside local development
- never commit production credentials into source control

---

## API Reference (QR Frontend)

### `GET /customer/home/proizvodi`
Returns top-level menu nodes (root categories/products).

### `GET /customer/home/proizvodi/{id}`
Returns child menu nodes or detailed product data (including appendices when applicable).

### `GET /images/...`
Serves item images for cards/products/add-ons.

---

## Development Workflow

### Build backend

```bash
dotnet build VertigoCaffe/VertigoCaffe.csproj
```

### Run backend in watch mode

```bash
dotnet watch --project VertigoCaffe/VertigoCaffe.csproj
```

### Run frontend

```bash
cd VertigoCaffeMenu/ClientApp
npm start
```

### Optional frontend production build

```bash
cd VertigoCaffeMenu/ClientApp
npm run build
```

---

## Troubleshooting

### Frontend keeps spinning/loading
- confirm backend is running
- confirm `REACT_APP_API_BASE_URL` points to backend URL (`7022` by default)
- check browser network tab for failed `/customer/home/proizvodi` calls

### `404` on `/customer/home/proizvodi`
- proxy is targeting wrong host/port
- verify `setupProxy.js` target resolution and env values

### Identity service resolution errors
- ensure all identity dependencies use `ApplicationUser` consistently
- mixed generic types (`IdentityUser` vs `ApplicationUser`) will break DI activation

### SQL/migration issues
- validate `DefaultConnection`
- ensure LocalDB is available
- verify migrations are applied on startup through initializer

### File lock build errors (`MSB3027` / `MSB3021`)
- stop running backend process before rebuilding
- restart Visual Studio if DLL remains locked

---

## Quality Notes and Technical Debt

- The project currently targets `net7.0`, which is out of support.
- Upgrading backend projects to `net8.0` should be prioritized.
- Nullable warnings are still present in multiple model/controller files and can be cleaned up incrementally.
- There are historical/experimental folders in the repository; active QR stack is:
  - `VertigoCaffe`
  - `VertigoCaffeMenu/ClientApp`

---

## Roadmap Suggestions

- migrate to `.NET 8`
- add automated API and UI smoke tests
- introduce centralized logging/telemetry (Serilog + OpenTelemetry)
- add CI pipeline (build, test, lint)
- harden production settings (CORS policy, secrets management, data protection keys)

---

If you are onboarding to this project, start with:
1) `VertigoCaffe/Program.cs`
2) `VertigoCaffe/Areas/Customer/Controllers/HomeController.cs`
3) `VertigoCaffeMenu/ClientApp/src/components/Home.js`

These three files give the fastest end-to-end understanding of request flow, data shape, and UI rendering.