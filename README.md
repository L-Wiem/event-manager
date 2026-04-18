# event-manager
# EventManager

A web service platform for organizing, discovering, and managing events. Built with ASP.NET Core Minimal API and Entity Framework Core.

## Project Description

The Event Manager is a platform designed to simplify event organization and coordination. It allows organizers to create and manage events with multiple sessions, speakers, and venues. Participants can discover events, register, and receive real-time updates. The system provides a centralized solution for managing event details, registrations, waitlists, and communication.

## Architecture Overview

```
┌─────────────────────────────────────────────────┐
│                  API Layer                       │
│  (Minimal API Route Groups + Middleware)         │
│  ┌──────┐ ┌──────────┐ ┌───────────┐            │
│  │ Auth │ │ Events   │ │ Registr.  │  ...        │
│  └──────┘ └──────────┘ └───────────┘            │
├─────────────────────────────────────────────────┤
│             Service / Business Logic             │
│  ┌────────────┐ ┌────────────┐ ┌──────────────┐ │
│  │ Validation │ │ JWT Auth   │ │ Error Handle │ │
│  │ (Fluent)   │ │            │ │ (RFC 9457)   │ │
│  └────────────┘ └────────────┘ └──────────────┘ │
├─────────────────────────────────────────────────┤
│                  Data Layer                      │
│  ┌──────────────────┐ ┌───────────────────────┐ │
│  │ EF Core DbContext│ │ Entities & Configs    │ │
│  └──────────────────┘ └───────────────────────┘ │
├─────────────────────────────────────────────────┤
│              PostgreSQL (Docker)                  │
└─────────────────────────────────────────────────┘
```

## Tech Stack

| Component | Technology |
|---|---|
| Framework | ASP.NET Core Minimal API (.NET 10) |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| Authentication | JWT Bearer Tokens |
| Validation | FluentValidation |
| Error Handling | Problem Details (RFC 9457) |
| Containerization | Docker / Docker Compose |
| Testing | xUnit, WebApplicationFactory, Testcontainers |

## Entities

The data model consists of 7 core entities with the following relationships:

- **User** — system users with roles (Admin, Organizer, Attendee)
- **Event** — central entity with lifecycle states (Draft → Published → Completed/Cancelled)
- **Venue** — physical locations with capacity and geolocation
- **Session** — individual time slots within an event
- **Speaker** — presenters assigned to sessions
- **Registration** — tracks user enrollment with status (Pending, Confirmed, Cancelled, WaitListed)
- **Category** — event classification via many-to-many relationship
- **Notification** — messages triggered by event lifecycle changes

See the full ERD in [docs/architecture.md](docs/architecture.md).

## API Endpoints

| Group | Endpoints | Description |
|---|---|---|
| `/api/auth` | POST register, POST login, POST refresh | Authentication |
| `/api/events` | GET, GET/:id, POST, PUT/:id, DELETE/:id, PATCH/:id/status | Event management |
| `/api/events/:id/registrations` | GET, POST, DELETE | Registration handling |
| `/api/venues` | GET, GET/:id, POST, PUT/:id, DELETE/:id | Venue management |
| `/api/events/:id/sessions` | GET, POST, PUT/:id, DELETE/:id | Session management |
| `/api/speakers` | GET, GET/:id, POST, PUT/:id | Speaker management |
| `/api/categories` | GET, POST | Category management |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 9 SDK 9.0.200+)
- [Docker](https://www.docker.com/) and Docker Compose
- IDE: Visual Studio 2022 17.13+, Rider 2024.3+, or VS Code with C# Dev Kit

### Running Locally

```bash
# 1. Start the database
docker compose up -d

# 2. Apply migrations
dotnet ef database update --project EventManager.Data --startup-project EventManager.Api

# 3. Run the API
dotnet run --project EventManager.Api
```

The API will be available at `https://localhost:5001` with Swagger UI at `/swagger`.

### Running Tests

```bash
dotnet test
```

## Project Structure

```
EventManager.slnx                    # Solution file (XML format)
├── EventManager.Api/                 # API project
│   ├── Endpoints/                    # Route group definitions
│   ├── Middleware/                    # Error handling, auth
│   ├── DTOs/                         # Request/Response models
│   ├── Validators/                   # FluentValidation validators
│   └── Program.cs                    # App configuration
├── EventManager.Data/                # Data access project
│   ├── Entities/                     # Domain models
│   ├── Configurations/               # EF Core entity configs
│   ├── Migrations/                   # Database migrations
│   └── EventManagerDbContext.cs      # DbContext
├── EventManager.Tests/               # Test project
│   └── Integration/                  # Integration tests
└── docs/                             # Documentation
    ├── architecture.md               # Architecture & ERD
    ├── api-specification.md          # API contract details
    └── use-cases.md                  # Use cases & user stories
```

## Team

| Member | Responsibility |
|---|---|
| TBD | Events & Auth |
| TBD | Venues & Sessions |
| TBD | Registrations & Notifications |
| TBD | Speakers, Categories & Testing |

## Documentation

- [Architecture & ERD](docs/architecture.md)
- [Use Cases & User Stories](docs/use-cases.md)
- [API Specification](docs/api-specification.md)

## License

This project is developed as part of a university course and is not intended for production use.
