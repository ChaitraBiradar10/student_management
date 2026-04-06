# Student Management System — ASP.NET Core Web API

A layered REST API for managing student records, built with ASP.NET Core 8, Entity Framework Core, JWT authentication, Serilog logging, and Swagger documentation.

---

## Project Structure

```
StudentManagement/
├── StudentManagement.API/          # Entry point — controllers, middleware, config
│   ├── Controllers/
│   │   ├── AuthController.cs       # Token generation
│   │   └── StudentsController.cs   # CRUD endpoints
│   ├── Extensions/
│   │   └── JwtService.cs
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── StudentManagement.Core/         # Domain models, DTOs, shared types
│   ├── Entities/Student.cs
│   ├── DTOs/StudentDto.cs
│   └── Common/ApiResponse.cs
│
├── StudentManagement.Repository/   # EF Core context, migrations, data access
│   ├── AppDbContext.cs
│   ├── Interfaces/IStudentRepository.cs
│   ├── Repositories/StudentRepository.cs
│   └── Migrations/
│
├── StudentManagement.Service/      # Business logic
│   ├── Interfaces/IStudentService.cs
│   └── Services/StudentService.cs
│
├── Dockerfile
├── docker-compose.yml
└── StudentManagement.sln
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (local or Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) *(for Docker setup)*

---

## Option 1 — Run Locally

### 1. Clone the repository

```bash
git clone https://github.com/your-username/StudentManagement.git
cd StudentManagement
```

### 2. Update the connection string

Edit `StudentManagement.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Apply database migrations

```bash
cd StudentManagement.API
dotnet ef database update --project ../StudentManagement.Repository
```

### 4. Run the API

```bash
dotnet run --project StudentManagement.API
```

The API starts at `https://localhost:5001`. Swagger opens at the root: `https://localhost:5001/`.

---

## Option 2 — Run with Docker

```bash
docker-compose up --build
```

This starts both the API (port **8080**) and SQL Server (port **1433**) in containers. Migrations run automatically on startup.

Swagger: `http://localhost:8080`

---

## API Endpoints

### Authentication

| Method | Endpoint         | Auth Required |
|--------|------------------|---------------|
| POST   | `/api/auth/token` | No            |

**Request body:**
```json
{
  "username": "admin",
  "password": "Admin@123"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Token generated successfully.",
  "data": {
    "token": "eyJhbGci...",
    "expiresIn": "8 hours"
  }
}
```

---

### Students (all require Bearer token)

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | `/api/students`       | Get all students     |
| GET    | `/api/students/{id}`  | Get student by ID    |
| POST   | `/api/students`       | Create new student   |
| PUT    | `/api/students/{id}`  | Update student       |
| DELETE | `/api/students/{id}`  | Delete student       |

**Create / Update payload:**
```json
{
  "name": "Rahul Sharma",
  "email": "rahul@example.com",
  "age": 21,
  "course": "Computer Science"
}
```

---

## Using Swagger

1. Open `http://localhost:8080` (Docker) or `https://localhost:5001` (local).
2. Call `POST /api/auth/token` to get a JWT.
3. Click **Authorize** (top right), paste the token as `Bearer <token>`.
4. All student endpoints are now accessible.

---

## Configuration Reference

| Key | Description | Default |
|-----|-------------|---------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string | localhost |
| `Jwt:Key` | Signing key (min 32 chars) | *(set in appsettings)* |
| `Jwt:Issuer` | Token issuer | `StudentManagementAPI` |
| `Jwt:Audience` | Token audience | `StudentManagementClient` |
| `Auth:Username` | Login username | `admin` |
| `Auth:Password` | Login password | `Admin@123` |

> In production, move secrets to environment variables or a secrets manager — never commit them to source control.

---

## Logging

Logs are written to the console and to `logs/app-YYYYMMDD.log` (rolling daily, 7-day retention). Log level can be adjusted in `appsettings.json` under the `Serilog` section.

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server 2022 |
| Auth | JWT Bearer |
| Logging | Serilog |
| Docs | Swagger / Swashbuckle |
| Container | Docker + Docker Compose |
