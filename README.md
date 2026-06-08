# GLMS — Global Logistics Management System

PROG7311 POE TechMove Logistics.

I built this as a logistics management system where staff can manage clients, contracts, and service requests. Part 2 was a single MVC app talking straight to SQL Server. Part 3 split it into a Web API backend and an MVC frontend that calls the API with JWT — plus integration tests and Docker Compose.

---

## Student details

- Name: Orearababetse Riba
- Student number: ST10446648
- Module: PROG7311
- Part 2 demo: https://youtu.be/9aLdW_ukaKQ
- Part 3 demo: [paste your new YouTube link here]

---

## What's in the solution

| Project | What it does |
|---------|--------------|
| GLMS.Api | REST API, JWT auth, EF Core, SQL Server, Swagger |
| GLMS | MVC frontend — calls the API via HttpClient (no direct DB access) |
| GLMS.Tests | Unit tests + integration tests (21 total) |

How data flows:

Browser → GLMS (MVC) → HttpClient + JWT → GLMS.Api → SQL Server

---

## Main features

- Client, contract, and service request management
- Contract PDF upload/download (GUID filenames, PDF-only validation)
- Business rule: can't create a service request on an Expired or OnHold contract
- USD to ZAR conversion using the Frankfurter exchange rate API
- Admin contract search (status + date range)
- JWT-protected API endpoints with Swagger testing
- Docker Compose stack: SQL Server + API + MVC

---

## How to run locally (Visual Studio)

1. Clone the repo and open GLMS/GLMS.slnx
2. Make sure SQL Server Express is running (localhost\SQLEXPRESS)
3. Update the connection string in GLMS.Api/appsettings.json if needed
4. Apply migrations from the GLMS.Api folder:

cd GLMS/GLMS.Api
dotnet ef database update

5. Start both projects using the "API + MVC" launch profile
6. Open:
   - MVC: https://localhost:7256
   - API Swagger: https://localhost:7080/swagger

API login for Swagger: username glms, password GlmsDev123 (dev credentials in appsettings).

---

## How to run with Docker

Make sure Docker Desktop is running, then:

cd GLMS
docker compose up --build

Then open:
- MVC: http://localhost:5252
- Swagger: http://localhost:5080/swagger

In Docker, MVC shows "Hello, docker-demo-user!" because Linux containers can't use Windows Negotiate auth — that's expected for the container demo.

---

## How to run tests

cd GLMS
dotnet test

You should see 21 tests passed (13 unit + 8 integration).

---

## AI assistance

Parts of this project were assisted by Microsoft Copilot and DeepSeek for guidance and draft suggestions. I integrated everything, tested it, and verified the final submission myself.

---

## Repo structure

GLMS/
├── GLMS.Api/          ← backend API (owns the database)
├── GLMS/              ← MVC frontend
├── GLMS.Tests/        ← tests
└── docker-compose.yml ← full stack in containers
