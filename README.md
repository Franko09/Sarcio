# Sarcio

Maintenance requests for a small factory.

| Project | Purpose |
|---|---|
| `src/Sarcio.Api` | ASP.NET Core Web API: endpoints and wiring |
| `src/Sarcio.Domain` | Business rules, no framework code |
| `src/Sarcio.Infrastructure` | EF Core and SQL Server: database, repositories, migrations |
| `src/Sarcio.Web` | Vue 3 front end with Nuxt UI and Tailwind CSS (Vite, TypeScript) |
| `tests/Sarcio.Domain.Tests` | xUnit tests for the business rules |

## Run

```
dotnet run --project src/Sarcio.Api
cd src/Sarcio.Web && npm install && npm run dev
```

In Development the API creates the database, applies migrations, and adds 18 pieces of sample
equipment and 20 sample requests to whichever table is empty.

## First sign-in

Everyone signs in with their email and a password. Nobody types a password into a file. When no
administrator can sign in, the API creates the first one at startup from configuration, gives them access,
and writes their one-time setup link to its log (valid for 48 hours):

```
warn: Sarcio.Infrastructure.Accounts.FirstAdministrator[0]
      No administrator can sign in yet. Sarcio Administrator can choose their password with this link, valid for 48 hours: http://localhost:5173/setup?user=…&token=…
```

Open the link, choose a password, and you're signed in. Development uses `admin@sarcio.example`
(`Accounts` in `src/Sarcio.Api/appsettings.Development.json`). Elsewhere, set:

| Setting | What it is |
|---|---|
| `Accounts:FirstAdministrator:Name`, `Accounts:FirstAdministrator:Email` | Who becomes the first administrator. An existing user with that email is made one. |
| `Accounts:AppUrl` | Where people open Sarcio, e.g. `https://sarcio.example.com`, so the logged link opens as is. |

Administrators, and anyone whose role can give sign-in access, then give everyone else access from their
user drawer (**Give access**), which makes a setup link to copy and send them. The same drawer resets a forgotten password and removes access. A
restart also sends a new link to the configured administrator whenever no administrator can sign in, for
example on a database restored without one.

Sign-in uses ASP.NET Core Identity. Passwords need at least 12 characters, with no rules about mixing
character types. Five wrong passwords in a row pause sign-in for 15 minutes. The session is a secure,
HTTP-only, same-site cookie.

### Multi-factor authentication (MFA)

Anyone can turn on MFA on their **Security** page (account menu): they scan a QR code with an authenticator
app (or type its key), confirm a code, and keep 10 one-time recovery codes. Sign-in then asks for a code from
the app, or a recovery code, after the password; "Remember this device" skips it on that browser for 30 days.
Wrong codes count towards the same lockout as wrong passwords.

Administrators choose who must use MFA in the MFA section of **Configuration › Settings**: nobody, everyone, or people
with chosen roles. Someone newly required sees only the MFA setup until they finish, from their next click.
An administrator with **Manage access** can reset someone's MFA from their drawer when they lose their
phone. If the only administrator loses both their phone and their recovery codes, set `TwoFactorEnabled` to
0 for their row in the `Accounts` table; they can then sign in with their password and set it up again.

## Roles

What people can do comes from their role. Every user has one, and a role is a name, a description and a
set of permissions picked from a fixed list grouped by area (requests, equipment, users, roles, sign-in
settings). Four roles come with a new database:

| Role | Can |
|---|---|
| Administrator | Everything, always, including permissions added later. It can be renamed but never deleted. |
| Supervisor | See, report, edit, assign and cancel requests; manage equipment; see and manage users. |
| Technician | See, report and edit requests, and be assigned repairs; see equipment and users. |
| Operator | See and report requests; see equipment and users. |

Roles are managed on the **Roles** page. A role can be deleted once nobody has it. Nobody can give more than
they have: you can only tick permissions you hold yourself, give a role whose permissions you all hold, or
change someone whose role has none you lack. Requests can be assigned to anyone whose role has
**Be assigned repairs**.

The API checks the permission on every call (403 otherwise), and the app hides what the role doesn't allow:
pages leave the navigation and open as "You don't have access", and buttons such as **New request**,
**Edit** or **Assign** disappear. Changing who a request is assigned to needs **Assign requests**, also
through an edit; the request forms' people and equipment lists open to anyone who reports or edits
requests. Someone must always be able to sign in as an administrator: the last one can't be deactivated,
deleted, given another role or removed from sign-in.

## Test

```
dotnet test
cd src/Sarcio.Web && npm test
```

The domain tests need no database. The API tests (`tests/Sarcio.Api.Tests`) host the real API on a
throwaway database `Sarcio_ApiTests_<guid>`, created and dropped by the run, on the SQL Server named by the
`SARCIO_TEST_SQL` connection string (without a database; default the local `Jarvis`, trusted); they check
every endpoint against its permission. The web tests (Vitest) cover the filters, form rules and
composables without a browser. They live in `src/Sarcio.Web/tests/`, in the same folders as the code they test
(`tests/lib/composables/useForm.test.ts` tests `src/lib/composables/useForm.ts`). Tests are named `Method_ShouldResult_WhenCondition`, or "should … when …" in Vitest.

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
