# Use Cases & User Stories

## Actors

| Actor | Description |
|---|---|
| **Guest** | Unauthenticated user browsing events |
| **Attendee** | Registered user who can discover and register for events |
| **Organizer** | User who creates and manages events, sessions, and speakers |
| **Admin** | System administrator with full access |

---

## Use Cases

### UC-01: User Registration & Authentication

**Actor:** Guest → Attendee/Organizer

| | |
|---|---|
| **Precondition** | User has a valid email address |
| **Main Flow** | 1. Guest provides email, password, first name, last name<br>2. System validates input (email format, password strength)<br>3. System creates user account with Attendee role<br>4. System returns JWT access token + refresh token |
| **Alternative** | 2a. Email already exists → return 409 Conflict<br>2b. Validation fails → return 400 with ProblemDetails |
| **Postcondition** | User account created, JWT issued |

**User Stories:**
- As a guest, I want to register so I can sign up for events.
- As a user, I want to log in and receive a token so I can access protected endpoints.
- As a user, I want to refresh my token so I don't have to log in repeatedly.

---

### UC-02: Event Lifecycle Management

**Actor:** Organizer

| | |
|---|---|
| **Precondition** | User is authenticated with Organizer role |
| **Main Flow** | 1. Organizer creates event (title, description, dates, max attendees, venue)<br>2. Event is created in Draft status<br>3. Organizer adds sessions and assigns speakers<br>4. Organizer publishes event (Draft → Published)<br>5. Attendees can now discover and register<br>6. After event date, Organizer marks as Completed |
| **Alternative** | 4a. No sessions added → warn but allow publish<br>4b. Venue capacity < max attendees → return validation error<br>6a. Organizer cancels event → all registrations cancelled, notifications sent |
| **Postcondition** | Event progresses through its lifecycle |

**State Transitions:**
```
Draft → Published → Completed
  │                    ↑
  └──→ Cancelled ←────┘
```

**User Stories:**
- As an organizer, I want to create an event as a draft so I can prepare it before publishing.
- As an organizer, I want to publish an event so attendees can register.
- As an organizer, I want to cancel an event so registrations are automatically handled.
- As an organizer, I want to update event details while it's in draft.
- As an organizer, I want to set a maximum number of attendees.

---

### UC-03: Event Discovery & Search

**Actor:** Guest, Attendee

| | |
|---|---|
| **Precondition** | None (public endpoint) |
| **Main Flow** | 1. User browses published events<br>2. User filters by category, date range, city, or keyword<br>3. System returns paginated results sorted by date<br>4. User views event details including sessions, speakers, and venue |
| **Alternative** | 2a. No events match filters → return empty list with metadata |
| **Postcondition** | User sees matching events |

**User Stories:**
- As a guest, I want to browse upcoming events without logging in.
- As an attendee, I want to filter events by category and city.
- As an attendee, I want to see event details including schedule and speakers.
- As an attendee, I want to see how many spots are still available.

---

### UC-04: Event Registration with Waitlist

**Actor:** Attendee

| | |
|---|---|
| **Precondition** | User is authenticated, event is Published |
| **Main Flow** | 1. Attendee registers for an event<br>2. System checks capacity<br>3. If spots available → status = Confirmed<br>4. If full → status = WaitListed<br>5. System sends confirmation/waitlist notification |
| **Alternative** | 1a. User already registered → return 409 Conflict<br>1b. Event cancelled/completed → return 400<br>3a. When a confirmed attendee cancels → first waitlisted user auto-promoted to Confirmed |
| **Postcondition** | Registration created with appropriate status |

**User Stories:**
- As an attendee, I want to register for an event so I can attend.
- As an attendee, I want to be waitlisted when an event is full.
- As an attendee, I want to be automatically promoted when a spot opens up.
- As an attendee, I want to cancel my registration.
- As an organizer, I want to see a list of all registrations for my event.

---

### UC-05: Venue Management

**Actor:** Organizer, Admin

| | |
|---|---|
| **Precondition** | User is authenticated with Organizer or Admin role |
| **Main Flow** | 1. Organizer creates a venue (name, address, city, capacity, coordinates)<br>2. Venue is available for event assignment<br>3. System validates that event max attendees ≤ venue capacity |
| **Alternative** | 1a. Venue with same name and address exists → return 409 |
| **Postcondition** | Venue created and available for events |

**User Stories:**
- As an organizer, I want to create venues so I can assign them to events.
- As an organizer, I want to see venue capacity to plan accordingly.

---

### UC-06: Session & Speaker Management

**Actor:** Organizer

| | |
|---|---|
| **Precondition** | Event exists, user is the event organizer |
| **Main Flow** | 1. Organizer adds sessions to an event (title, time slot)<br>2. Organizer creates or assigns speakers to sessions<br>3. System validates no time overlap between sessions<br>4. Sessions are visible on event detail page |
| **Alternative** | 3a. Time overlap detected → return 400 with ProblemDetails<br>2a. Speaker doesn't exist → create new speaker record |
| **Postcondition** | Event has scheduled sessions with assigned speakers |

**User Stories:**
- As an organizer, I want to add sessions to my event with time slots.
- As an organizer, I want to assign speakers to sessions.
- As an organizer, I want the system to prevent overlapping sessions.

---

### UC-07: Notifications

**Actor:** System (automated)

| | |
|---|---|
| **Trigger** | Event status change, registration update |
| **Main Flow** | 1. Event is published → notify all users in matching categories<br>2. Registration confirmed → notify attendee<br>3. Waitlist promotion → notify attendee<br>4. Event cancelled → notify all registered attendees |
| **Postcondition** | Notification records created, optionally pushed via SignalR |

**User Stories:**
- As an attendee, I want to be notified when I'm promoted from the waitlist.
- As an attendee, I want to be notified when an event I registered for is cancelled.

---

### UC-08: Admin Operations

**Actor:** Admin

| | |
|---|---|
| **Precondition** | User has Admin role |
| **Main Flow** | 1. Admin can manage all events regardless of organizer<br>2. Admin can promote users to Organizer role<br>3. Admin can manage categories<br>4. Admin can view system-wide statistics |
| **Postcondition** | Administrative action completed |

**User Stories:**
- As an admin, I want to manage categories so events are well-organized.
- As an admin, I want to promote users to organizer role.
