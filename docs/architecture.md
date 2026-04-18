# Architecture & Design

## Solution Architecture

The application follows a layered architecture with two projects:

### EventManager.Api
The API layer responsible for:
- Minimal API route group definitions (one file per entity group)
- DTOs (request/response models, never exposing entities)
- FluentValidation validators
- Middleware (global error handling, authentication)
- Service registration and app configuration

### EventManager.Data
The data access layer responsible for:
- EF Core `DbContext` with entity configurations
- Entity classes (domain models)
- `IEntityTypeConfiguration<T>` for each entity (Fluent API)
- Database migrations

### EventManager.Tests (planned)
- Integration tests using `WebApplicationFactory`
- `Testcontainers` for PostgreSQL test database
- One test class per endpoint group

---

## Entity Relationship Diagram

### Entities & Relationships

```
USER (1) ──────── (N) EVENT           : organizes
USER (1) ──────── (N) REGISTRATION    : registers
EVENT (1) ─────── (N) REGISTRATION    : has
EVENT (1) ─────── (N) SESSION         : contains
EVENT (N) ─────── (1) VENUE           : held at
SESSION (N) ────── (1) SPEAKER        : presented by
EVENT (N) ─────── (N) CATEGORY        : tagged (via EVENT_CATEGORY)
EVENT (1) ─────── (N) NOTIFICATION    : triggers
```

### Entity Details

#### User
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| Email | string | Unique, required |
| PasswordHash | string | BCrypt hashed |
| FirstName | string | Required |
| LastName | string | Required |
| Role | enum | Admin, Organizer, Attendee |
| CreatedAt | DateTime | UTC |

#### Event
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| Title | string | Required, max 200 |
| Description | string | Required, max 2000 |
| StartDate | DateTime | UTC, must be future |
| EndDate | DateTime | UTC, must be after StartDate |
| MaxAttendees | int | Min 1 |
| Status | enum | Draft, Published, Cancelled, Completed |
| OrganizerId | Guid | FK → User |
| VenueId | Guid | FK → Venue |

#### Venue
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| Name | string | Required |
| Address | string | Required |
| City | string | Required |
| Capacity | int | Min 1 |
| Latitude | decimal | Optional |
| Longitude | decimal | Optional |

#### Session
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| Title | string | Required |
| Description | string | Optional |
| StartTime | DateTime | UTC |
| EndTime | DateTime | UTC |
| EventId | Guid | FK → Event |
| SpeakerId | Guid | FK → Speaker |

#### Speaker
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| Name | string | Required |
| Bio | string | Optional |
| Email | string | Required |
| PhotoUrl | string | Optional |

#### Registration
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| UserId | Guid | FK → User |
| EventId | Guid | FK → Event |
| RegisteredAt | DateTime | UTC |
| Status | enum | Pending, Confirmed, Cancelled, WaitListed |
| Unique constraint on (UserId, EventId) |

#### Category
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| Name | string | Required, unique |
| Description | string | Optional |

#### Notification
| Field | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| EventId | Guid | FK → Event |
| Message | string | Required |
| Type | enum | EventPublished, RegistrationConfirmed, WaitlistPromotion, EventCancelled |
| SentAt | DateTime | UTC |

---

## API Design Principles

### Route Groups (Minimal API)
Each entity group is registered as a `MapGroup` extension method:

```csharp
app.MapGroup("/api/events")
   .MapEventEndpoints()
   .WithTags("Events")
   .RequireAuthorization();
```

### Error Handling (RFC 9457)
All errors return standardized ProblemDetails:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Event with id '...' was not found.",
  "instance": "/api/events/..."
}
```

### Validation
FluentValidation with a global validation filter:

```csharp
public class CreateEventValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.StartDate).GreaterThan(DateTime.UtcNow);
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
        RuleFor(x => x.MaxAttendees).GreaterThan(0);
    }
}
```

### Authentication (JWT)
- Registration returns access token + refresh token
- Access token: short-lived (15-30 min)
- Refresh token: longer-lived (7 days)
- Role-based authorization via claims

---

## Technology Decisions

| Decision | Choice | Rationale |
|---|---|---|
| API style | Minimal API | Covered in course, lightweight, modern approach |
| Solution format | .slnx | New XML format, cleaner than .sln, supported in .NET 9.0.200+ |
| Database | PostgreSQL | Free, robust, Docker-friendly |
| Validation | FluentValidation | More expressive than DataAnnotations |
| Password hashing | BCrypt | Industry standard, built-in salt |
| IDs | GUIDs | No sequential exposure, safe for APIs |
