# HR Hub API

A .NET 10 Web API with full CRUD and EF Core (PostgreSQL), generated from the `HR_Hub_Simple_Data_Structure` spreadsheet. Secured with Microsoft Entra ID (Azure AD) JWT bearer authentication.

## Solution layout

```
HRHub.sln
src/
  HRHub.Domain/          Entity classes + base classes (no external dependencies)
  HRHub.Infrastructure/  AppDbContext, EF Core Fluent API configurations, audit interceptor
  HRHub.Api/              Controllers, DTOs, Program.cs, Entra ID auth, Swagger
```

## Entities

| Entity | Notes |
|---|---|
| `Status` | Generic lookup (Active/Inactive/...), referenced by `StatusId` on almost every other table |
| `Title`, `Suffix`, `Gender`, `MaritalStatus` | Simple lookups (Name, Code, StatusId) |
| `Company` | Top of the org hierarchy |
| `Department` | Belongs to a `Company` |
| `Position` | Belongs to a `Company` + `Department` |
| `Employee` | Core identity record (name, title, suffix, status, admin flag) |
| `EmployeePersonal` | 1:1 extension of `Employee` — addresses, contact info, gender, birth info, marital status |
| `EmployeeGovernment` | 1:1 extension of `Employee` — Tax (TIN), SSS, Pag-IBIG, PhilHealth |
| `EmployeeCompany` | 1:1 extension of `Employee` — Company/Department/Position assignment, hire/regular/resign dates, and `AssignedTo` (self-referencing FK to `Employee` = immediate head/supervisor) |

All audit columns (`CreatedBy`, `CreatedDate`, `ModifiedBy`, `ModifiedDate`) on the entities that have them are populated **automatically** by `AuditableEntitySaveChangesInterceptor` from the authenticated Entra ID user's `oid` claim — they are never accepted as input on any DTO.

## ⚠️ Important: this was built without the ability to compile here

This solution was generated in a sandboxed environment whose network policy blocks `nuget.org`, so **I was not able to run `dotnet restore` / `dotnet build` / `dotnet ef migrations add` here.** Only `HRHub.Domain` (which has zero NuGet dependencies) was compiled and verified. The Infrastructure and Api projects were written carefully by hand but have **not** been build-verified by a compiler. Please run a build as your first step (see below) and let me know if anything needs fixing.

## 1. Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A PostgreSQL server (local, Docker, or Azure Database for PostgreSQL)
- A Microsoft Entra ID (Azure AD) App Registration exposing an API (for the JWT bearer audience/scope)

## 2. Restore & build

```bash
cd HRHub
dotnet restore
dotnet build
```

## 3. Configure the database connection

Edit `src/HRHub.Api/appsettings.json` (or better, use `appsettings.Development.json` / user-secrets so credentials don't end up in source control):

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=HRHub;Username=postgres;Password=YOUR_PASSWORD"
}
```

Recommended for local dev — keep real secrets out of appsettings.json entirely:

```bash
cd src/HRHub.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=HRHub;Username=postgres;Password=YOUR_PASSWORD"
```

## 4. Configure Microsoft Entra ID authentication

In `appsettings.json` (or user-secrets), fill in your own App Registration's values under `AzureAd`:

```json
"AzureAd": {
  "Instance": "https://login.microsoftonline.com/",
  "TenantId": "<your-tenant-id>",
  "ClientId": "<your-api-app-registration-client-id>",
  "Audience": "api://<your-api-app-registration-client-id>"
}
```

If you don't have an App Registration yet:
1. Azure Portal → Microsoft Entra ID → App registrations → New registration (this becomes the **API** app).
2. Expose an API → Add a scope (e.g. `Hub.Access`) → note the Application ID URI (this is your `Audience`).
3. Register a second App Registration for whatever client will call the API (Postman, a SPA, etc.), grant it permission to the API's scope, and use it to acquire access tokens.
4. Every endpoint in this API requires a valid bearer token (`[Authorize]` is applied to every controller) — there is no anonymous access.

**For quick local testing without wiring up Entra ID yet:** comment out the `[Authorize]` attribute on a controller, or temporarily add `app.UseAuthorization()`-bypassing test auth — but remember audit fields (`CreatedBy`/`ModifiedBy`) will then fall back to `"system"` since there's no authenticated user.

## 5. Create and apply the EF Core migration

```bash
cd src/HRHub.Api
dotnet tool install --global dotnet-ef   # if you don't already have it
dotnet ef migrations add Initial --project ../HRHub.Infrastructure --startup-project .
dotnet ef database update --project ../HRHub.Infrastructure --startup-project .
```

This creates all 12 tables (`Statuses`, `Titles`, `Suffixes`, `Genders`, `MaritalStatuses`, `Companies`, `Departments`, `Positions`, `Employees`, `EmployeePersonals`, `EmployeeGovernments`, `EmployeeCompanies`) with foreign keys, unique indexes, and the self-referencing `AssignedTo` relationship on `EmployeeCompany`.

## 6. Run the API

```bash
dotnet run --project src/HRHub.Api
```

Swagger UI is available at `https://localhost:<port>/swagger` in Development. Paste a valid Entra ID access token into the "Authorize" button to call endpoints.

## 7. Seeding lookup data

Before you can create an `Employee`, you'll need at least one row in `Statuses` (required FK everywhere) and, as needed, `Titles`/`Suffixes`/`Genders`/`MaritalStatuses`/`Companies`/`Departments`/`Positions`. Use the respective `POST` endpoints, or add an EF Core seed via `HasData` in the relevant configuration class if you'd like fixed reference data baked into the migration.

**Create a `"DEL"` status too** (`POST /api/statuses` with `Code: "DEL"`) - this is what every soft-delete endpoint below points records at, so it must exist before any soft delete can succeed.

## API surface

Every entity below has a controller at `/api/<plural-name>` with `GET` (list), `GET /{id}` (single), `POST` (create), `PUT /{id}` (update), and a "delete" action that is either a soft delete or a real delete depending on whether the entity has a `StatusId`:

| Entity | "Delete" action |
|---|---|
| `Title`, `Suffix`, `Gender`, `MaritalStatus`, `Company`, `Department`, `Position`, `Employee` | **`PATCH /{id}`** - soft delete. No row is physically removed; `StatusId` is re-pointed at the `Status` row whose `Code` is `"DEL"`. Returns `409 Conflict` if no such `Status` exists yet. |
| `Status` | `DELETE /{id}` - a real delete. `Status` has no `StatusId` of its own to flip (it *is* the status lookup table), so there's nothing to soft-delete it with. |
| `EmployeePersonal`, `EmployeeGovernment`, `EmployeeCompany` | `DELETE /{id}` - a real delete. These 1:1 extension tables have no `StatusId` of their own; soft-deleting the parent `Employee` is what matters for them. |

Routes:

- `/api/statuses` - `DELETE`
- `/api/titles` - `PATCH`
- `/api/suffixes` - `PATCH`
- `/api/genders` - `PATCH`
- `/api/maritalstatuses` - `PATCH`
- `/api/companies` - `PATCH`
- `/api/departments` - `PATCH`
- `/api/positions` - `PATCH`
- `/api/employees` - `PATCH`
- `/api/employeepersonals` (plus `GET /by-employee/{employeeId}`) - `DELETE`
- `/api/employeegovernments` (plus `GET /by-employee/{employeeId}`) - `DELETE`
- `/api/employeecompanies` (plus `GET /by-employee/{employeeId}` and `GET /direct-reports/{employeeId}`) - `DELETE`

All create/update requests validate that referenced foreign keys actually exist (e.g. you can't create a `Department` with a `CompanyId` that doesn't exist) and return `400 Bad Request` / `409 Conflict` with a descriptive message when they don't.

Note: soft-deleting via `StatusId` does **not** currently filter "DEL"-status rows out of `GET` list/detail responses, and unique indexes (e.g. `Title.Code`) are still enforced across *all* rows including soft-deleted ones - so a soft-deleted `Title`'s `Code` can't be reused by a new one. If you'd like either of those behaviors added, let me know.
