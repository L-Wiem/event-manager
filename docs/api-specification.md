# API Specification

## Base URL
```
https://localhost:5001/api
```

## Authentication
All endpoints except `POST /auth/register`, `POST /auth/login`, and `GET /events` require a valid JWT Bearer token.

```
Authorization: Bearer <access_token>
```

---

## Auth Endpoints

### POST /api/auth/register
Create a new user account.

**Request:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "firstName": "Max",
  "lastName": "Mustermann"
}
```

**Response:** `201 Created`
```json
{
  "userId": "guid",
  "email": "user@example.com",
  "accessToken": "jwt...",
  "refreshToken": "token...",
  "expiresAt": "2026-04-18T15:00:00Z"
}
```

### POST /api/auth/login
Authenticate and receive tokens.

**Request:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response:** `200 OK` — same shape as register response.

### POST /api/auth/refresh
Refresh an expired access token.

**Request:**
```json
{
  "refreshToken": "token..."
}
```

**Response:** `200 OK` — new access token and refresh token.

---

## Event Endpoints

### GET /api/events
List published events with filtering and pagination.

**Query Parameters:**
| Param | Type | Description |
|---|---|---|
| `search` | string | Search in title and description |
| `categoryId` | Guid | Filter by category |
| `city` | string | Filter by venue city |
| `fromDate` | DateTime | Events starting after this date |
| `toDate` | DateTime | Events starting before this date |
| `page` | int | Page number (default: 1) |
| `pageSize` | int | Items per page (default: 10, max: 50) |

**Response:** `200 OK`
```json
{
  "items": [...],
  "page": 1,
  "pageSize": 10,
  "totalCount": 42,
  "totalPages": 5
}
```

### GET /api/events/{id}
Get event details including sessions, speakers, venue, and registration count.

### POST /api/events
Create a new event (Organizer+ role required).

**Request:**
```json
{
  "title": "Tech Conference 2026",
  "description": "Annual technology conference...",
  "startDate": "2026-06-15T09:00:00Z",
  "endDate": "2026-06-15T18:00:00Z",
  "maxAttendees": 200,
  "venueId": "guid",
  "categoryIds": ["guid", "guid"]
}
```

**Response:** `201 Created` with Location header.

### PUT /api/events/{id}
Update an event (owner or Admin only, Draft status only).

### DELETE /api/events/{id}
Delete an event (owner or Admin only, Draft status only).

### PATCH /api/events/{id}/status
Change event status (owner or Admin only).

**Request:**
```json
{
  "status": "Published"
}
```

**Allowed transitions:** Draft → Published, Published → Cancelled, Published → Completed, Draft → Cancelled.

---

## Registration Endpoints

### GET /api/events/{eventId}/registrations
List registrations for an event (event owner or Admin).

### POST /api/events/{eventId}/registrations
Register current user for an event.

**Response:** `201 Created`
```json
{
  "registrationId": "guid",
  "status": "Confirmed",
  "registeredAt": "2026-04-18T10:00:00Z"
}
```

Or `status: "WaitListed"` if event is full.

### DELETE /api/events/{eventId}/registrations
Cancel current user's registration. If confirmed and waitlist exists, first waitlisted user is auto-promoted.

---

## Venue Endpoints

### GET /api/venues
List all venues, optional filter by city.

### GET /api/venues/{id}
Get venue details.

### POST /api/venues
Create venue (Organizer+ role).

### PUT /api/venues/{id}
Update venue.

### DELETE /api/venues/{id}
Delete venue (only if no events assigned).

---

## Session Endpoints

### GET /api/events/{eventId}/sessions
List sessions for an event.

### POST /api/events/{eventId}/sessions
Add session to event (event owner only).

**Request:**
```json
{
  "title": "Opening Keynote",
  "description": "Welcome and overview",
  "startTime": "2026-06-15T09:00:00Z",
  "endTime": "2026-06-15T10:00:00Z",
  "speakerId": "guid"
}
```

### PUT /api/events/{eventId}/sessions/{sessionId}
Update session.

### DELETE /api/events/{eventId}/sessions/{sessionId}
Remove session.

---

## Speaker Endpoints

### GET /api/speakers
List all speakers.

### GET /api/speakers/{id}
Get speaker details including their sessions.

### POST /api/speakers
Create a new speaker (Organizer+ role).

### PUT /api/speakers/{id}
Update speaker details.

---

## Category Endpoints

### GET /api/categories
List all categories.

### POST /api/categories
Create a category (Admin only).

---

## Error Responses

All errors follow RFC 9457 Problem Details format:

### 400 Bad Request (Validation)
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Validation Failed",
  "status": 400,
  "errors": {
    "Title": ["'Title' must not be empty."],
    "StartDate": ["'Start Date' must be greater than current date."]
  }
}
```

### 401 Unauthorized
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid or expired token."
}
```

### 404 Not Found
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Event with id '...' was not found."
}
```

### 409 Conflict
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "User is already registered for this event."
}
```
