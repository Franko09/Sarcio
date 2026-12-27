# Sarcio

Maintenance requests for a small factory.

| Project | Purpose |
|---|---|
| `src/Sarcio.Api` | ASP.NET Core Web API: endpoints and wiring |
| `src/Sarcio.Domain` | Business rules, no framework code |
| `src/Sarcio.Infrastructure` | EF Core and SQL Server: database, repositories, migrations |
| `src/Sarcio.Web` | React + MUI front end (Vite, TypeScript) |

## Run

```
dotnet run --project src/Sarcio.Api
cd src/Sarcio.Web && npm install && npm run dev
```

In Development the API creates the database, applies migrations, and adds 18 pieces of sample
equipment and 20 sample requests to whichever table is empty.

## Database

Development uses the SQL Server default instance on `Jarvis` (database `Sarcio`, Windows authentication), set in
`src/Sarcio.Api/appsettings.Development.json`. To use another server, override it with user secrets:

```
dotnet user-secrets set "ConnectionStrings:Sarcio" "Server=(localdb)\MSSQLLocalDB;Database=Sarcio;Trusted_Connection=True;TrustServerCertificate=True" --project src/Sarcio.Api
```

Outside Development the API doesn't migrate or seed: set `ConnectionStrings:Sarcio` and apply
migrations as a deployment step.

### Migrations

The EF Core tool is pinned in `dotnet-tools.json`:

```
dotnet tool restore
dotnet ef migrations add <Name> --project src/Sarcio.Infrastructure --startup-project src/Sarcio.Api --output-dir Persistence/Migrations
```

CI fails if the model has changes without a migration.
