# FlexConMan Microservices

Sample Application for Training - Microservices Architecture

(c) 2025 Marc-Andre Bumann, CodeArchitect GmbH. All rights reserved.

## Technology Stack

- **Framework**: ASP.NET Core (.NET 8)
- **Database**: SQLite with Entity Framework Core (per service)
- **Authentication**: JWT Bearer Tokens
- **API Gateway**: Ocelot
- **Messaging**: RabbitMQ
- **UI**: ASP.NET Core Razor Pages with Bootstrap 5
- **Containerization**: Docker & Docker Compose
- **Testing**: xUnit, Moq, FluentAssertions, EF Core InMemory

## Architecture Overview

This application follows a microservices architecture with the following components:

- **API Gateway** - Single entry point routing requests to backend services
- **Identity Service** - User authentication and JWT token management
- **Venue Service** - Conference centers and rooms management
- **Conference Service** - Conferences, sessions, presentations, and contingents
- **Ticketing Service** - Ticket purchases and management
- **BFF (Backend for Frontend)** - Razor Pages UI aggregating backend services

## Key Features

### For Users (USER Role)
- Browse conferences, sessions, and presentations
- View purchased tickets ("My Tickets")
- Purchase tickets for sessions (online quota)
- View session details including availability

### For Administrators (ADMIN Role)
- Full CRUD operations on all entities
- Manage conference centers and rooms
- Create and manage conferences, sessions, and presentations
- View all tickets and purchases

## Project Structure

```
FlexConMan/
├── docker-compose.yml              # Container orchestration
├── src/
│   ├── Frontend/
│   │   └── FlexConMan.Bff/         # Razor Pages UI (BFF)
│   │       └── Pages/
│   │           ├── Account/        # Login, Logout, Register
│   │           ├── ConferenceCenters/
│   │           ├── Conferences/
│   │           ├── Presentations/
│   │           ├── Rooms/
│   │           ├── Sessions/
│   │           └── Tickets/
│   │
│   ├── Gateway/
│   │   └── FlexConMan.ApiGateway/  # Ocelot API Gateway
│   │
│   ├── Services/
│   │   ├── FlexConMan.IdentityService/    # Auth & Users
│   │   ├── FlexConMan.VenueService/       # Conference Centers & Rooms
│   │   ├── FlexConMan.ConferenceService/  # Conferences, Sessions, Presentations
│   │   └── FlexConMan.TicketingService/   # Tickets
│   │
│   └── Shared/
│       ├── FlexConMan.Shared.Contracts/      # DTOs & Events
│       └── FlexConMan.Shared.Infrastructure/ # Messaging & Common
│
└── tests/
    ├── FlexConMan.IdentityService.Tests/     # Identity Service unit tests
    ├── FlexConMan.VenueService.Tests/        # Venue Service unit tests
    ├── FlexConMan.ConferenceService.Tests/   # Conference Service unit tests
    └── FlexConMan.TicketingService.Tests/    # Ticketing Service unit tests
```

## Solution Architecture

```mermaid
graph TB
    subgraph "Frontend"
        BFF[BFF - Razor Pages<br/>Port 5005]
    end

    subgraph "Gateway"
        GW[API Gateway - Ocelot<br/>Port 5000]
    end

    subgraph "Services"
        IS[Identity Service<br/>Port 5001]
        VS[Venue Service<br/>Port 5002]
        CS[Conference Service<br/>Port 5003]
        TS[Ticketing Service<br/>Port 5004]
    end

    subgraph "Infrastructure"
        RMQ[RabbitMQ<br/>Port 5672/15672]
        DB1[(Identity DB)]
        DB2[(Venue DB)]
        DB3[(Conference DB)]
        DB4[(Ticketing DB)]
    end

    BFF --> GW
    GW --> IS
    GW --> VS
    GW --> CS
    GW --> TS

    IS --> DB1
    VS --> DB2
    CS --> DB3
    TS --> DB4

    IS -.-> RMQ
    VS -.-> RMQ
    CS -.-> RMQ
    TS -.-> RMQ
```

## Service Responsibilities

| Service | Responsibilities | Database |
|---------|-----------------|----------|
| **Identity Service** | User registration, login, JWT tokens, roles | IdentityDb.sqlite |
| **Venue Service** | Conference centers, rooms | VenueDb.sqlite |
| **Conference Service** | Conferences, sessions, presentations, contingents | ConferenceDb.sqlite |
| **Ticketing Service** | Ticket purchases, reservations | TicketingDb.sqlite |

## API Endpoints

### Identity Service (`/api/auth`, `/api/users`)
- `POST /api/auth/login` - Authenticate and get JWT token
- `POST /api/auth/register` - Register new user
- `GET /api/users` - List users (Admin)

### Venue Service (`/api/conference-centers`, `/api/rooms`)
- CRUD operations for conference centers
- CRUD operations for rooms

### Conference Service (`/api/conferences`, `/api/sessions`, `/api/presentations`, `/api/contingents`)
- CRUD operations for conferences
- CRUD operations for sessions (with contingent management)
- CRUD operations for presentations
- Contingent reservation/release

### Ticketing Service (`/api/tickets`)
- `GET /api/tickets` - Get user's tickets
- `POST /api/tickets/purchase` - Purchase tickets

## Domain Model

```mermaid
erDiagram
    ConferenceCenter ||--o{ Room : has
    ConferenceCenter ||--o{ Conference : hosts
    Conference ||--o{ Session : contains
    Room ||--o{ Session : hosts
    Presentation ||--o{ Session : "presented in"
    Contingent ||--o| Session : "manages quota"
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

## Running the Application

### Prerequisites
- Docker Desktop
- .NET 8 SDK (for local development)

### Using Docker Compose

```bash
# Start all services
docker-compose up -d

# Rebuild and start
docker-compose up -d --build

# View logs
docker-compose logs -f

# Stop all services
docker-compose down
```

### Access Points

| Service | URL |
|---------|-----|
| **BFF (Web UI)** | http://localhost:5005 |
| **API Gateway** | http://localhost:5000 |
| **RabbitMQ Management** | http://localhost:15672 (guest/guest) |

### Default Credentials

| User | Password | Role |
|------|----------|------|
| admin@flex.con | Admin123! | ADMIN |

## Inter-Service Communication

- **Synchronous**: HTTP REST calls via API Gateway
- **Asynchronous**: RabbitMQ for event-driven communication

### Published Events

| Service | Event | Description |
|---------|-------|-------------|
| Identity | UserRegisteredEvent | New user registered |
| Venue | ConferenceCenterCreatedEvent | New venue created |
| Conference | SessionCreatedEvent | New session with contingent |
| Ticketing | TicketPurchasedEvent | Tickets purchased |

## Testing

The solution includes comprehensive unit tests for all backend services.

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests for a specific service
dotnet test tests/FlexConMan.IdentityService.Tests

# Run tests with coverage (requires coverlet)
dotnet test --collect:"XPlat Code Coverage"
```

### Test Projects

| Test Project | Tests | Coverage |
|--------------|-------|----------|
| FlexConMan.IdentityService.Tests | 8 | AuthController (login, register, refresh tokens) |
| FlexConMan.VenueService.Tests | 22 | ConferenceCentersController, RoomsController |
| FlexConMan.ConferenceService.Tests | 22 | ConferencesController, PresentationsController |
| FlexConMan.TicketingService.Tests | 14 | TicketsController (get, purchase, status) |
| **Total** | **66** | |

### Testing Stack

- **xUnit** - Test framework
- **Moq** - Mocking framework for dependencies
- **FluentAssertions** - Readable assertion syntax
- **EF Core InMemory** - In-memory database for integration testing

### Test Categories

- **Controller Tests** - Test API endpoints with mocked dependencies
- **Authorization Tests** - Verify role-based access (USER vs ADMIN)
- **Validation Tests** - Input validation and error handling
- **Event Publishing Tests** - Verify integration events are published

## Development

### Local Development (without Docker)

Each service can be run individually:

```bash
# Run Identity Service
cd src/Services/FlexConMan.IdentityService
dotnet run

# Run other services similarly...
```

### Configuration

- **Local**: Uses `ocelot.json` for gateway routing
- **Docker**: Uses `ocelot.docker.json` with container names
