# 🧑‍💼 Sellers Project

[![CI](https://github.com/waltermillan/Sellers/actions/workflows/ci.yml/badge.svg)](https://github.com/waltermillan/Sellers/actions/workflows/ci.yml)

Sales management application: sellers, buyers, products and sales, with sales processing and history. Built with **.NET 9 (C#)**, **Oracle Database** and **Angular**.

---

## 📅 Changelog

- **06/12/2026**: Pagination: products, buyers and sales are paged by the API (`page`, `pageSize`, total in `X-Total-Count`) and in the UI with a shared pager component; Excel and PDF exports still include the whole list. Products with no stock are now listed too.

- **05/12/2026**: Cleanup and polish:
  - **Frontend**: every screen except the login is protected by an auth guard; visitors without a valid session are sent to the login page.
  - **Sales list**: moved into an application service. A missing sale returns 404 instead of 500, and the related tables are loaded once instead of three queries per sale.
  - **CI**: the backend now builds and tests on Linux. 71 backend tests (61 unit and 10 integration) and 36 frontend tests run on every push.
  - **Operations**: `GET /health` reports whether the API and the database are up (503 when the database is down); the CI shows a code coverage report on every run.
  - **Docs**: architecture diagram and screenshots in this README.

- **04/12/2026**: Application services layer:
  - **Thin controllers**: every controller (sales, sellers, products, buyers and users) now delegates to an application service in `Core/Services` (`ISaleService`, `ISellerService`, `IProductService`, `IBuyerService`, `IUserService`). The services hold the business rules, mapping and logging; the controllers only translate HTTP requests and responses.
  - **Errors**: services throw `NotFoundException` (404), `BusinessRuleException` (400) and `ConflictException` (409), which the global exception handler turns into `ProblemDetails`. Duplicate user names return 409 and the UI shows the reason.
  - **Tests**: the old controller tests based on JSON fixtures were replaced by focused service unit tests with Moq. 64 backend tests (55 unit and 9 integration) and 34 frontend tests run on every push.

- **03/12/2026**: Security and stability review:
  - **Authentication**: JWT authentication. Login returns a signed token, every API endpoint requires it (`[Authorize]`), and the frontend sends it automatically through an HTTP interceptor. Expired sessions redirect to the login page.
  - **Passwords**: replaced unsalted SHA-256 with salted **PBKDF2** (100,000 iterations, constant-time comparison). Passwords are hashed server-side and the hash is never returned by the API.
  - **Secrets**: connection string and JWT signing key moved to `dotnet user-secrets`; secrets removed from the whole git history.
  - **API**: login credentials sent in the request body instead of the query string; internal exception details are no longer returned to clients.
  - **Sales processing**: added the missing `SaleProcessed` and `SaleHistoric` controllers; processed sales now show seller, buyer and product names (loaded once per table, no N+1).
  - **Database**: `T_SALE_PROCESSED` created with identity and primary key; `AMOUNT` stored as `NUMBER(12,2)`; demo users with PBKDF2 hashes; identity counters reset after seed data.
  - **Fixes**: Angular date format (`yyyy` instead of week-based `YYYY`), frontend build (missing stylesheets, bundle budget), unused AutoMapper package removed (known vulnerabilities), logging cleanup.
  - **Business rules**: the sale amount is always calculated on the server (price × quantity) and invalid quantities or products are rejected; sales processing runs as a single atomic operation in the backend (`SalesProcessingService`).
  - **Privacy**: the buyer's social security number is stored as text, masked in API responses (last 4 digits only) and never written to the logs.
  - **API contracts**: request and response DTOs with validation in every controller (name lengths, non-negative stock, prices that fit `NUMBER(9,2)`, positive quantities); updates return 404 for missing records.
  - **Error handling**: global exception handler returning `ProblemDetails`, which replaces the repeated try/catch blocks in the controllers. Foreign key violations, such as deleting a seller who has sales, return 409 Conflict and the UI explains why.
  - **Dates**: fixed dates moving back one day when creating or updating records (local midnight was converted to UTC).
  - **Quality**: GitHub Actions CI that builds and tests the backend (40 tests) and the frontend (34 tests) on every push; frontend tests use a mocked HTTP backend; Swagger supports JWT through the Authorize button; prices are shown with two decimals.
  - **Roles and validation**: users have a role (Admin or User) and only administrators can manage users, both in the API and in the UI; seller birth dates are validated (no future dates, age between 18 and 100) with a reusable `AgeRange` attribute.
  - **Pagination and integration tests**: optional paging for sellers (`page`, `pageSize`, total in `X-Total-Count`) with Previous/Next in the UI; 8 API integration tests covering authentication, roles, validation, missing records and pagination.

- **21/10/2026**: Sales Processing and History: bulk processing of pending sales into `T_SALE_PROCESSED`, automatic deletion of original sales after processing, and historical records in `T_SALE_HISTORIC`.

- **20/10/2026**: Sales Management: added Quantity and Amount fields to sales, with automatic amount calculation based on the product's price and quantity.

- **14/10/2026**: Database migrated from MariaDB to Oracle. The previous MariaDB version is kept in the [`v1-mariadb`](https://github.com/waltermillan/Sellers/tree/v1-mariadb) tag.

---

## 🎯 Objective

Practice full-stack development with .NET (C#), SQL and Angular (TypeScript), applying a layered architecture and security best practices.

---

## 🏗️ Architecture

![Sellers architecture](docs/architecture.svg)

---

## 📸 Screenshots  | Login | Sellers (paginated) | |---|---| | ![Login](docs/screenshots/login.png) | ![Sellers](docs/screenshots/sellers.png) | | **Sales** | **Users (Admin view)** | | ![Sales](docs/screenshots/sales.png) | ![Users](docs/screenshots/users.png) |  ---  ## 🚀 Features

### 🔧 Backend (`backend/`)

- **.NET 9** Web API with a layered architecture:
  - `Core`: entities, DTOs, repository interfaces and application services with the business rules
  - `Infrastructure`: Entity Framework Core (Oracle provider), repositories, logging
  - `API`: thin controllers, JWT authentication, global error handling, configuration
- **Security**: JWT Bearer authentication, PBKDF2 password hashing, secrets in `user-secrets`
- **Logging**: Serilog (rolling daily files in `logs/`)
- **Health check**: `GET /health` (no token needed) returns the API and database status as JSON, and 503 when the database is down
- **Validation and errors**: DTOs with data annotations; global exception handler with `ProblemDetails`
- **Tests**: unit tests (xUnit + Moq) and API integration tests (`WebApplicationFactory` with an in-memory database), run on every push by GitHub Actions, with a line and branch coverage report in each run

### 💻 Frontend (`frontend/`)

- **Angular 18**
- Login with JWT stored in `sessionStorage` and an HTTP interceptor that adds the `Authorization` header
- Export to Excel and PDF

### 🗄️ Database (`database/`)

- **Oracle Database** (tested with Oracle 21c XE)
- Entity-Relationship Diagram (ERD)
- DDL (tables, triggers), DML (initial data) and DQL (validation queries) scripts

---

## 🐳 Run with Docker

The quickest way to try the project: [Docker Desktop](https://www.docker.com/products/docker-desktop/) is the only requirement.

```bash
docker compose up --build
```

- The first run downloads Oracle XE (a large image) and creates the database, which takes a few minutes. Wait until the `oracle` logs show `DATABASE IS READY TO USE!`.
- Then open http://localhost:4200 and log in with `juan.perez` / `Demo1234` (Admin) or `maria.lopez` / `Demo1234` (User).
- Swagger: http://localhost:5184/swagger · Health check: http://localhost:5184/health
- The passwords and the JWT key in `docker-compose.yml` are demo values for local use only.
- `docker compose down` stops everything; `docker compose down -v --rmi all` also deletes the database volume and the images.

---
## 🧪 Installation

### ✅ Prerequisites

- [.NET SDK 9](https://dotnet.microsoft.com/)
- [Oracle Database 21c XE](https://www.oracle.com/database/technologies/xe-downloads.html) (or any Oracle database with a pluggable database)
- [Node.js + npm](https://nodejs.org/)

### 1. Clone the repository

```bash
git clone https://github.com/waltermillan/Sellers.git
cd Sellers
```

### 2. Create the database user

Connect as an administrator (`sqlplus / as sysdba`) and run:

```sql
ALTER SESSION SET CONTAINER = XEPDB1;
CREATE USER SELLER_APP IDENTIFIED BY "your_password" QUOTA UNLIMITED ON USERS;
GRANT CREATE SESSION, CREATE TABLE, CREATE SEQUENCE, CREATE TRIGGER, CREATE VIEW TO SELLER_APP;
```

### 3. Run the database scripts

Connected as `SELLER_APP`, run the scripts in this order:

1. `database/01_DDLs_CREATE_TABLES.sql`
2. `database/03_DDLs_CREATE_TRIGGERS.sql`
3. `database/04_DMLs_INSERT_INITIAL_DATA.sql`

(`02_DDLs_CREATE_SEQUENCES.sql` contains no statements: IDs use identity columns. `05_DQLs_VALIDATION_QUERIES.sql` is optional.)

> **Note:** the scripts are UTF-8. If you run them with SQL\*Plus, set `NLS_LANG` first so accented names are stored correctly:
> - PowerShell: `$env:NLS_LANG = "SPANISH_SPAIN.AL32UTF8"`
> - Bash: `export NLS_LANG=SPANISH_SPAIN.AL32UTF8`

### 4. Configure the API secrets

Secrets are **not** stored in the repository. From `backend/API`:

```bash
dotnet user-secrets set "ConnectionStrings:ConnectionDB" "User Id=SELLER_APP;Password=your_password;Data Source=localhost:1521/XEPDB1"
dotnet user-secrets set "Jwt:Key" "<a random Base64 string of at least 32 bytes>"
```

To generate a random JWT key:

- PowerShell: `$b = New-Object byte[] 64; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)`
- Bash: `openssl rand -base64 64 | tr -d '\n'`

### 5. Run the API

```bash
dotnet run --project backend/API --launch-profile http
```

The API listens on `http://localhost:5184` (Swagger UI at `http://localhost:5184/swagger`; to try protected endpoints, log in with `POST /api/users/login` and paste the returned token in **Authorize**).

### 6. Run the frontend

```bash
cd frontend
npm install
npx ng serve
```

Open `http://localhost:4200`.

### 7. Log in

The seed data includes three demo users, all with the password **`Demo1234`**:

| User | Role |
|---|---|
| `juan.perez` | Admin |
| `maria.lopez` | User |
| `carlos.garcia` | User |

---

## 🔐 Security notes

- Every endpoint except `POST /api/users/login` requires a valid JWT (`Authorization: Bearer <token>`). Tokens expire after 60 minutes.
- Passwords are stored as `PBKDF2$iterations$salt$hash` (SHA-256, 100,000 iterations, 16-byte random salt).
- The API never returns password hashes or internal exception details.
- Only administrators can create, update or delete users. The role is stored in `T_USER.ROLE` and travels in the JWT.

---

## 🗺️ Roadmap

- Pagination for processed sales, sales history and users

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
