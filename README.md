# order.service

A .NET 10 Web API for managing orders using PostgreSQL, Entity Framework Core, and OpenTelemetry.

## Tech Stack

- **Backend:** .NET 10, ASP.NET Core Web API
- **Database:** PostgreSQL, EF Core
- **Database Management:** pgAdmin
- **Logging:** ILogger
- **Tracing:** OpenTelemetry, Jaeger
- **Metrics:** OpenTelemetry, Prometheus
- **Log Management:** Loki
- **Dashboard:** Grafana
- **Infrastructure:** Docker, Docker Compose

## Features

- Order CRUD API
- PostgreSQL database integration
- Entity Framework Core migrations
- Structured application logging
- Distributed tracing (TraceId, SpanId)
- Custom application metrics
- Centralized logs, traces, and metrics
- Monitoring dashboards

## Architecture

```text
Client (Postman)
      |
      v
order.service (.NET 10)
      |
      ├── Logging
      ├── Tracing
      └── Metrics
      |
      v
Entity Framework Core
      |
      v
PostgreSQL

OpenTelemetry Collector
      |
      ├── Loki       (Logs)
      ├── Jaeger     (Traces)
      └── Prometheus (Metrics)
              |
              v
           Grafana
```

## Project Structure

```text
order.service/
├── Configuration/
├── Controllers/
├── Data/
├── DTOs/
├── Models/
├── Observability/
├── Services/
├── Program.cs
├── docker-compose.yml
└── README.md
```

## Prerequisites

- .NET 10 SDK
- Docker and Docker Compose
- pgAdmin
- Postman (optional)

## Getting Started

**1. Restore dependencies**

```bash
dotnet restore
dotnet tool restore
```

**2. Configure environment**

```bash
cp .env.example .env
```

Update the local passwords in `.env`.

**3. Start infrastructure**

```bash
docker compose up -d
```

**4. Configure database connection**

Configure the `ConnectionStrings:OrderDb` development user secret using your local PostgreSQL credentials.

**5. Apply database migrations**

```bash
dotnet ef database update
```

**6. Run the API**

```bash
dotnet run
```

## Services

| Service | URL |
|---|---|
| Order API | http://localhost:5138 |
| pgAdmin | http://localhost:5050 |
| Jaeger | http://localhost:16686 |
| Prometheus | http://localhost:9090 |
| Loki | http://localhost:3100 |
| Grafana | http://localhost:3000 |

### pgAdmin Login

- **Email:** `PGADMIN_DEFAULT_EMAIL` from `.env` (defaults to `admin@orderdev.com`)
- **Password:** `PGADMIN_DEFAULT_PASSWORD` from `.env`

Keep `.env` local and do not commit it; it contains passwords.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/health` | Health check |
| GET | `/api/orders` | Get all orders |
| GET | `/api/orders/{id}` | Get order |
| POST | `/api/orders` | Create order |
| PUT | `/api/orders/{id}` | Update order |
| DELETE | `/api/orders/{id}` | Delete order |

## Learning Objectives

- Understand .NET Web API development.
- Practice PostgreSQL and EF Core.
- Learn structured logging.
- Understand distributed tracing and context propagation.
- Monitor application performance using metrics.
- Build an observability stack with OpenTelemetry.


