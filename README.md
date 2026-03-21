# RecruitHub

A modern recruitment platform API built with **.NET 10** and **Minimal APIs**. RecruitHub provides a complete backend for managing companies, job postings, user authentication, and analytics — designed with clean architecture principles and production-ready patterns.

## Features

- **JWT Authentication & Role-Based Authorization** — Secure endpoints with role-based access control (Admin, Employer, Applicant)
- **Company Management** — Full CRUD operations for company profiles
- **Job Posting System** — Create, update, delete, and browse job listings with JSONB metadata (skills, benefits, salary ranges)
- **Full-Text Search** — PostgreSQL `tsvector` powered search across job titles and descriptions with relevance ranking
- **Cursor-Based Pagination** — Efficient, scalable pagination for job listings
- **Analytics Dashboard** — Aggregated insights including jobs per week, top skills demand, and company summaries using CTEs and window functions
- **Input Validation** — Request validation with FluentValidation
- **Auto Database Migration & Seeding** — Automatic schema migration and initial role/admin seeding on startup
- **Docker & Docker Compose** — Multi-stage Dockerfile with one-command setup (API + PostgreSQL + pgvector)
- **CI/CD with GitHub Actions** — Automated build, test, and Docker image verification on every push

## Tech Stack

| Layer | Technology |
|---|---|
| **Framework** | .NET 10, ASP.NET Core Minimal APIs |
| **Database** | PostgreSQL |
| **ORM** | Entity Framework Core 10 |
| **Micro-ORM** | Dapper (search, pagination, dashboard queries) |
| **Authentication** | ASP.NET Core Identity + JWT Bearer |
| **Validation** | FluentValidation |
| **API Docs** | Swagger / OpenAPI |
| **Containerization** | Docker, Docker Compose |
| **CI/CD** | GitHub Actions |
| **Testing** | xUnit |

## Architecture

```
RecruitHub/
├── src/
│   ├── RecruitHub.Core/            # Domain entities, DTOs, repository interfaces
│   │   ├── Common/                 # Base entity
│   │   ├── DTOs/                   # Request/response records
│   │   ├── Entities/               # AppUser, Company, Job
│   │   ├── MetaDatas/              # JobMetadata, SalaryRange
│   │   └── Repositories/           # IRepository<T>
│   ├── RecruitHub.Infrastructure/  # Data access, EF Core, migrations
│   │   ├── Data/                   # Generic repository, seeder
│   │   └── Persistence/            # AppDbContext
│   └── RecruitHub.Api/             # Minimal API endpoints, validators, startup
│       ├── Extensions/             # Auth, Company, Job, Dashboard endpoints
│       └── Validators/             # FluentValidation validators
└── tests/
    └── RecruitHub.Tests/           # Unit tests
        ├── Validators/             # Validator tests
        ├── Entities/               # Entity tests
        ├── DTOs/                   # DTO tests
        └── Models/                 # Metadata model tests
```

## API Endpoints

### Authentication
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | Public | Register as Employer or Applicant |
| `POST` | `/api/auth/login` | Public | Login and receive JWT token |

### Companies
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/companies` | Public | List all companies |
| `GET` | `/api/companies/{id}` | Public | Get company by ID |
| `POST` | `/api/companies` | Admin | Create a company |
| `PUT` | `/api/companies/{id}` | Admin | Update a company |
| `DELETE` | `/api/companies/{id}` | Admin | Delete a company |

### Jobs
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/jobs` | Public | List jobs (cursor-paginated) |
| `GET` | `/api/jobs/search?query=` | Public | Full-text search across jobs |
| `GET` | `/api/jobs/{id}` | Public | Get job by ID |
| `POST` | `/api/jobs` | Admin, Employer | Create a job posting |
| `PUT` | `/api/jobs/{id}` | Admin | Update a job posting |
| `DELETE` | `/api/jobs/{id}` | Admin | Delete a job posting |

### Dashboard
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/dashboard/jobs-per-week` | Admin | Weekly job posting trends with running totals |
| `GET` | `/api/dashboard/top-skills?top=10` | Admin | Most in-demand skills across all postings |
| `GET` | `/api/dashboard/companies-summary` | Admin | Company rankings by job count |

### Health Check
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/healthcheck` | Public | API health status |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (v14+)
- [Docker](https://www.docker.com/products/docker-desktop/) (optional)

### Option 1: Run with Docker Compose (Recommended)

```bash
git clone https://github.com/aykutkaann/RecruitHub.git
cd RecruitHub
docker-compose up --build
```

That's it. The API will be available at `http://localhost:8080/swagger`. PostgreSQL with pgvector is included — no local database setup needed.

To rebuild after code changes:
```bash
docker-compose up --build
```

To start fresh (resets database):
```bash
docker-compose down -v && docker-compose up --build
```

### Option 2: Run Locally

1. **Clone the repository**
   ```bash
   git clone https://github.com/aykutkaann/RecruitHub.git
   cd RecruitHub
   ```

2. **Configure the database connection**

   Update the connection string in `src/RecruitHub.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "Postgres": "Host=localhost;Port=5432;Database=RecruitHub;Username=postgres;Password=yourpassword"
     }
   }
   ```

3. **Run the application**
   ```bash
   dotnet run --project src/RecruitHub.Api
   ```
   The database will be automatically migrated and seeded with default roles and an admin account on first run.

4. **Explore the API**

   Navigate to `https://localhost:<port>/swagger` to view the interactive API documentation.

### Default Admin Account

| Email | Password |
|---|---|
| `admin@admin.com` | `Admin@123!` |

### Running Tests

```bash
dotnet test
```

## CI/CD

GitHub Actions workflow runs on every push to `main` and on pull requests:

- Restores, builds, and tests the project against a PostgreSQL service container
- Builds the Docker image to verify the Dockerfile

## Key Implementation Details

- **Generic Repository Pattern** — `IRepository<T>` with EF Core implementation for standard CRUD; Dapper used for complex read queries (search, pagination, analytics)
- **JSONB Metadata** — Job metadata (skills, benefits, salary) stored as PostgreSQL JSONB with GIN indexing for efficient querying
- **Full-Text Search** — Stored generated `tsvector` column computed from job title and description, indexed with GIN for fast `plainto_tsquery` lookups
- **Advanced SQL** — Dashboard endpoints use CTEs, window functions (`SUM OVER`, `RANK`, `ROW_NUMBER`, `LAG`), and `jsonb_array_elements_text` for analytics
- **Cursor-Based Pagination** — Uses `CreatedAt` timestamps as cursors for consistent, performant pagination over large datasets
- **Snake Case Convention** — Database columns use snake_case naming via `EFCore.NamingConventions`

## License

This project is open source and available under the [MIT License](LICENSE).
