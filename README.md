# FlexConMan
Sample Application for Training

� 2025 Marc-Andr� Bumann, CodeArchitect GmbH. All rights reserved.

## Technology Stack

- **Framework**: ASP.NET Core Razor Pages (.NET 9)
- **Database**: SQLite with Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **UI**: Bootstrap 5
- **Authorization**: Role-based (USER, ADMIN)

## Key Features

### For Users (USER Role)
- Browse conferences, sessions, and presentations
- View purchased tickets ("My Purchases")
- Register for sessions
- View session details including availability

### For Administrators (ADMIN Role)
- Full CRUD operations on all entities
- Manage conference centers, rooms, conferences
- Create and manage sessions and presentations
- User role management
- View all tickets and purchases

## User Roles

- **USER**: Regular conference attendees with limited access
- **ADMIN**: Full administrative access to all features

## Project Structure

```
FlexConMan.sln
└── FlexConMan-Monolith/
    ├── Areas/
    │   └── Identity/Pages/Account/    # Login, Logout, Register
    ├── Exceptions/                     # Custom exceptions
    ├── Migrations/                     # EF Core migrations
    ├── Models/                         # Domain entities & DbContext
    ├── Pages/                          # Razor Pages (UI)
    │   ├── ConferenceCenters/          # CRUD for conference centers
    │   ├── Conferences/                # CRUD for conferences
    │   ├── Presentations/              # CRUD for presentations
    │   ├── Rooms/                      # CRUD for rooms
    │   ├── Sessions/                   # CRUD for sessions
    │   ├── Tickets/                    # Ticket management
    │   └── Users/                      # User & role management
    └── wwwroot/                        # Static files (CSS, JS)
```

## Solution Architecture

```mermaid
graph TB
    subgraph "FlexConMan Solution"
        subgraph "Presentation Layer"
            RP[Razor Pages]
            ID[Identity Area]
        end

        subgraph "Domain Layer"
            MOD[Models]
            EXC[Exceptions]
        end

        subgraph "Data Layer"
            DBC[ApplicationDbContext]
            MIG[Migrations]
        end

        subgraph "Infrastructure"
            DB[(SQLite Database)]
            AUTH[ASP.NET Identity]
        end
    end

    RP --> MOD
    ID --> AUTH
    MOD --> DBC
    DBC --> DB
    AUTH --> DBC
```

## Domain Model

```mermaid
erDiagram
    ConferenceCenter ||--o{ Room : has
    ConferenceCenter ||--o{ Conference : hosts
    Conference ||--o{ Session : contains
    Room ||--o{ Session : hosts
    Presentation ||--o{ Session : "presented in"
    Contingent ||--o{ Session : "manages quota"
    Session ||--o{ Ticket : "sold as"
    User ||--o{ Ticket : purchases

    ConferenceCenter {
        int CcId PK
        string Name
        string City
        string Email
    }

    Room {
        int RoomId PK
        int CcId FK
        string Name
        int NumberOfSeats
    }

    Conference {
        int ConferenceId PK
        int CcId FK
        string Name
        datetime DateFrom
        datetime DateTo
    }

    Session {
        int SessionId PK
        datetime Datetime
        int RoomId FK
        int ConferenceId FK
        int PreId FK
        int ContingentId FK
    }

    Presentation {
        int PreId PK
        string Title
        string Speaker
    }

    Contingent {
        int ContingentId PK
        int RemainingBoxofficeQuota
        int RemainingOnlineQuota
    }

    Ticket {
        int OrderId PK
        string CustomerId FK
        int SessionId FK
    }

    User {
        string Id PK
        string Name
        string Firstname
        string Email
    }
```
