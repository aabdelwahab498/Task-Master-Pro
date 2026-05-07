# Task Manager

A production-ready full-stack task management web app.

## Architecture

| Layer | Technology |
|-------|-----------|
| Frontend | React + Vite + TypeScript + Tailwind CSS v4 + shadcn/ui |
| Backend | Express + TypeScript + JWT authentication |
| Database | PostgreSQL via Drizzle ORM |
| Routing | Wouter (client-side) |
| Forms | react-hook-form + Zod validation |
| API Client | Auto-generated React Query hooks (Orval codegen from OpenAPI) |
| .NET Export | ASP.NET Core 8 project at `artifacts/dotnet-api/` |

## Project Structure

```
artifacts/
  task-manager/       # React+Vite frontend (port 18810, served at /)
  api-server/         # Express API backend (port 8080, served at /api)
  dotnet-api/         # .NET 8 ASP.NET Core project (GitHub export only)
lib/
  db/                 # Drizzle ORM schema + migrations
  api-spec/           # OpenAPI spec (openapi.yaml)
  api-client-react/   # Auto-generated React Query hooks + custom fetch
  api-zod/            # Zod validation schemas (generated from OpenAPI)
```

## Features

- **Auth**: Register and login with JWT (stored in localStorage as `tm_token`)
- **Tasks**: Full CRUD — create, read, update, delete, mark complete
- **Filters**: Filter by All / Pending / In Progress / Completed
- **Stats**: Dashboard overview — Total, Completed, Pending, In Progress, Overdue, Completion Rate
- **Dark Mode**: Toggle with `tm_dark` localStorage key
- **Responsive**: Works on mobile and desktop

## API Endpoints

All routes except health are under `/api`:

```
POST   /api/auth/register
POST   /api/auth/login
GET    /api/tasks               ?status=&priority=
POST   /api/tasks
GET    /api/tasks/stats
GET    /api/tasks/:id
PUT    /api/tasks/:id
DELETE /api/tasks/:id
PATCH  /api/tasks/:id/complete
```

Auth routes return `{ token, userId, username, email, expiresAt }`.
All `/tasks` routes require `Authorization: Bearer <token>` header.

## Environment Variables

| Variable | Description |
|----------|-------------|
| `JWT_SECRET` | Secret key for signing JWTs |
| `JWT_ISSUER` | JWT issuer (default: `TaskManagerAPI`) |
| `JWT_AUDIENCE` | JWT audience (default: `TaskManagerClient`) |
| `DATABASE_URL` | PostgreSQL connection string (auto-set by Replit) |

## Development

- **Frontend**: `pnpm --filter @workspace/task-manager run dev`
- **Backend**: `pnpm --filter @workspace/api-server run dev`
- **Codegen**: `pnpm --filter @workspace/api-spec run codegen`
- **DB push**: `pnpm --filter @workspace/db run db:push`

## User Preferences

- No emojis in UI
- Blue-indigo color palette (calm, professional)
- Dark mode support via `dark` class on `<html>`
- Toasts via Sonner (not shadcn toast)
