# JobPilot

An AI job-application assistant. Upload your resume, paste a job description, and JobPilot shows how well you match, which skills are missing, and how to tailor your resume bullets for that job. It also tracks every application on a board.

> **Status:** in active development. See the [roadmap](#roadmap).

## Tech stack

| Part | Choice |
|---|---|
| Backend | C# / ASP.NET Core Minimal APIs (.NET 10) |
| Database | PostgreSQL (Neon) through Entity Framework Core |
| Auth | ASP.NET Core Identity (HttpOnly cookie sessions) |
| Frontend | React + Vite + TypeScript *(coming in milestone 2)* |
| AI | OpenAI-compatible models *(coming in milestone 5)* |
| Tests | xUnit + `WebApplicationFactory` integration tests against real Postgres |
| Hosting | Docker on Render, CI/CD with GitHub Actions *(coming in milestone 3)* |

## Project structure

```
src/JobPilot.Api/
  Data/          AppDbContext, startup migrations, EF Core migrations
  Endpoints/     HTTP endpoints grouped by feature
  Program.cs     App setup: database, auth, API docs, health check
tests/JobPilot.Tests/
  Infrastructure/  Test host that runs the API against a throwaway database
```

## Local setup

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download) and a PostgreSQL database. A free [Neon](https://neon.tech) database works well and needs nothing installed.

1. **Get a connection string.** In Neon, open your project, select **Connect**, and choose the **.NET** format. It looks like:
   ```
   Host=<host>.neon.tech;Database=neondb;Username=<user>;Password=<password>;SSL Mode=VerifyFull
   ```
2. **Store it as a user secret** (kept outside the repo, never committed):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:Default" "<your connection string>" --project src/JobPilot.Api
   ```
3. **Run the API:**
   ```powershell
   dotnet run --project src/JobPilot.Api
   ```
   On startup the app applies database migrations, then opens the interactive API page at `http://localhost:5251/scalar`.

## Running tests

```powershell
dotnet test
```

Integration tests need a Postgres server. Set `JOBPILOT_TEST_DB` to a connection string for a role that can create databases (Neon's default owner role can). Each test class creates a temporary `jobpilot_test_*` database and drops it afterwards. Without the variable, integration tests are skipped.

```powershell
$env:JOBPILOT_TEST_DB = "<connection string>"
dotnet test
```

## Database migrations

Schema changes are EF Core migrations in `src/JobPilot.Api/Data/Migrations`, applied automatically at startup. After changing a model:

```powershell
dotnet tool restore
dotnet ef migrations add <MigrationName> --project src/JobPilot.Api --output-dir Data/Migrations
```

## API

| Method | Path | Description |
|---|---|---|
| POST | `/api/auth/register` | Create an account (`{ email, password }`) |
| POST | `/api/auth/login?useCookies=true` | Sign in and receive a session cookie |
| POST | `/api/auth/logout` | Sign out |
| GET | `/api/auth/manage/info` | Current user's email (401 if not signed in) |
| GET | `/healthz` | Health check |

## Roadmap

- [x] **1. Backend + login:** API, PostgreSQL, EF Core migrations, Identity auth, integration tests
- [ ] **2. Application tracker:** applications CRUD, React board, add-job form
- [ ] **3. Deploy:** Dockerfile, Render, GitHub Actions CI/CD
- [ ] **4. Resume:** PDF upload and text extraction
- [ ] **5. Match analysis:** AI skill extraction, match score, matched/missing skills
- [ ] **6. Tailored bullets:** AI rewrites grounded only in the resume's facts
- [ ] **7. Dashboard + polish:** stats, screenshots, demo
