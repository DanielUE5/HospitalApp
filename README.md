# HospitalApp

A multi-hospital platform built with ASP.NET Core MVC and C#, connecting patients with participating hospitals.

The project is being developed incrementally, with small commits for each completed change.

## Current status

The MVC application serves the Home and Privacy pages. The [data layer](Data/) uses EF Core and Npgsql to store people, patients, doctors, hospitals, departments, staff memberships and assignments in PostgreSQL.

The first migration, `InitialCreate`, includes 11 application entities and six additional ASP.NET Core Identity tables. Registration, sign-in and hospital access policies are planned. The next data module covers rooms, beds, amenities and hospital pricing.

## Technology

- .NET 10, ASP.NET Core MVC and C# with nullable reference types enabled
- EF Core 10, ASP.NET Core Identity, Npgsql and PostgreSQL
- Razor views, HTML, CSS, JavaScript and Bootstrap

## Getting started

Install the .NET 10 SDK and start a local PostgreSQL server. Run the following commands from the directory containing `HospitalApp.csproj`.

### 1. Restore the project and check the EF Core tools

```sh
dotnet restore
dotnet build
dotnet ef --version
```

If the EF CLI is missing, run `dotnet tool install --global dotnet-ef --version 10.0.16`. To align an existing global installation with the project, run `dotnet tool update --global dotnet-ef --version 10.0.16`.

### 2. Configure the development database

The application requires `ConnectionStrings:DefaultConnection` at startup. The project already has a User Secrets ID. Replace the example port and username with your local PostgreSQL settings. If your server requires a password, include it in the local secret.

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=hospitalapp_dev;Username=your_local_user"
```

Use a dedicated development database. The PostgreSQL user needs permission to create the database or an existing database with permission to create tables in the `public` schema.

### 3. Apply the migration and start the application

```sh
dotnet ef database update
dotnet ef migrations list
dotnet run --launch-profile http
```

The repository includes `InitialCreate`. After the update, it should appear without a pending marker. In pgAdmin, refresh **Databases** on the configured host and port, then open **hospitalapp_dev → Schemas → public → Tables**. A fresh database contains 18 tables including `__EFMigrationsHistory`. Test data is planned.

Open <http://localhost:5022> in your browser. Stop the application with `Ctrl+C`.

For local HTTPS development, trust the development certificate and use the HTTPS profile:

```sh
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

The HTTPS profile uses <https://localhost:7042>.

## Planned development

- [x] Initial MVC application and repository documentation
- [x] Define initial requirements and roles
- [x] Document the multi-hospital data model and development plan
- [x] Implement the core entities and their EF Core configurations
- [x] Configure PostgreSQL and include the initial migration
- [ ] Model accommodation, pricing, admission requests, offers, stays and payments
- [ ] Add test data for two hospitals and verify database setup on a clean instance
- [ ] Add registration, sign-in and access policies for hospital staff
- [ ] Build hospital panels, catalogues, and bed availability management
- [ ] Implement admission documents, approved offers, reservations, and payments
- [ ] Implement schedules, appointment booking, and cancellation
- [ ] Expose REST API endpoints with validation and access control
- [ ] Test key workflows, including conflicting appointment requests
- [ ] Integrate a pilot hospital system to reduce duplicate staff work

## Design documents (Bulgarian)

- [Project scope](docs/project-scope.md)
- [Database design and diagrams](docs/database-design.md)
- [Research into hospital information systems](docs/database-research.md)
- [Bulgarian accommodation price research](docs/pricing-research-bg.md)
- [Multi-hospital concept](docs/multi-hospital-proposal.md)
- [Development plan](docs/development-plan.md)

## Project structure

```text
Controllers/                   MVC controllers
Data/ApplicationDbContext.cs   Identity and application database context
Data/Models/                   Entity classes and Enums/ (HospitalApp.Models)
Data/Configurations/           Fluent API mappings and constraints
Data/Migrations/               EF Core migrations and model snapshot
Views/                         Razor views and shared layouts
wwwroot/                       Static files and bundled frontend libraries
Properties/                    Local development launch profiles
Program.cs                     Application setup and request pipeline
```

## Configuration

Tracked `appsettings` files contain non-secret settings only. Use .NET User Secrets for local credentials. For deployments, supply the connection string through configuration such as the `ConnectionStrings__DefaultConnection` environment variable.

Build output and local development files are excluded by `.gitignore`.

## License

A project license has not been selected yet. Bundled third-party libraries retain their own licenses in `wwwroot/lib/`.
