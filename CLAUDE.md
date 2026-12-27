# Sarcio — notes for Claude

Stories are built with the `story-workflow` skill: one task per phase (start, plan, decisions, build,
tests, refactor, clean-up, verify, QA, ship); the QA phase uses the `story-qa` skill. This file holds
the project facts both need.

## Layout and rules
- `src/Sarcio.Domain` (business rules), `src/Sarcio.Infrastructure` (EF Core, SQL Server),
  `src/Sarcio.Api` (minimal API), `src/Sarcio.Web` (React 19, MUI 9, MUI X DataGrid, Vite, TypeScript),
  `tests/Sarcio.Domain.Tests` (xUnit v3).
- Organize by aggregate in every project, with the same names in each layer: `WorkRequests`
  (class `WorkRequest`), `Assets` (class `Asset`). The users' words appear only in URLs and UI text:
  "Requests" (`/requests`), "Equipment" (`/equipment`, `/api/equipment`).
- No technology prefixes (`Ef…`, `SqlServer…`), no technical-role folders (`Configurations/`).
- Domain: aggregates validate with `ValidationErrors` → `DomainValidationException` (400 with field
  errors); `ConflictException` → 409; `ConcurrencyConflictException` (code "concurrency"); a
  `rowversion` `Version` on each aggregate. All errors are Problem Details from `ErrorHandling/`.
- Web: shared pieces in `components/` and `lib/`; feature code in `features/<aggregate>/`; pages in `pages/`.
- Build settings in `Directory.Build.props` (warnings are errors); package versions in
  `Directory.Packages.props`; LF line endings (`.gitattributes`).

## Git and GitHub
- Repo `Franko09/Sarcio` (public), board = user project #5.
- Branch: `flevesque/<feat|refactor|chore|fix>/<short-name>` from an up-to-date `main`.
- Commit: `<type>(app): #N - <Sentence case description>`, ending with the Co-Authored-By line.
- PR: Summary / Ticket (`Closes #N`) / Changes / Test plan, ending with the Claude Code line.
  Merge with `gh pr merge N --merge --delete-branch`, only after `gh pr checks N --watch` passes.
- Board status: project id `PVT_kwHOAVJKks4BxAS9`, field `PVTSSF_lAHOAVJKks4BxAS9zhu6T2g`,
  options Todo `f75ad846`, In Progress `47fc9ee4`, Done `98236657`.
  Item id: `gh project item-list 5 --owner Franko09 --format json -q '.items[] | select(.content.number==N) | .id'`
  (a just-added issue can take a few seconds to appear). Move:
  `gh project item-edit --id ITEM --project-id PVT_kwHOAVJKks4BxAS9 --field-id PVTSSF_lAHOAVJKks4BxAS9zhu6T2g --single-select-option-id OPTION`.

## Commands (same as CI)
- Build: `dotnet build Sarcio.slnx -c Release` (Release, because the user's running API locks Debug output).
- Tests: `dotnet test -c Release --no-build` (Microsoft.Testing.Platform, set in `global.json`);
  in `src/Sarcio.Web`: `npm run lint`, `npm test`, `npm run build`.
- Migrations: `dotnet ef migrations add <Name> --project src/Sarcio.Infrastructure --startup-project src/Sarcio.Api --configuration Release --no-build --output-dir Persistence/Migrations`
  — rebuild before anything else runs with `--no-build`. Check: `dotnet ef migrations has-pending-model-changes` (same project flags).

## Running it to verify
- Database: local SQL Server `Jarvis`, database `Sarcio` (`sqlcmd -S Jarvis -E -C -W -d Sarcio`).
  It is the user's real dev database: put back or delete anything you change.
- The user's own API (port 5136) and Vite (5173) may be running: never stop them. Use your own ports:
  - API: `ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Sarcio.Api -c Release --no-build --no-launch-profile --urls http://localhost:5199`
  - Vite (from `src/Sarcio.Web`): `SARCIO_API_URL=http://localhost:5199 npx vite --port 5174 --strictPort --bypass-lock`
  - Browser: headless Edge with `--remote-debugging-port=9333` and a scratchpad `--user-data-dir`,
    driven over CDP by a Node script (`node --experimental-websocket`). Phone shots at 500 px wide
    (headless minimum is about 492).
- Stop only those processes afterwards (match `Sarcio.Api` + `5199`, `vite` + `5174`, the Edge user-data-dir).

## Cleanups waiting for a story
Do these in the story named, then delete the line.
- #22: update `filters.test.ts` / `filterParams.test.ts` to the shared `useUrlFilters` API, and add
  tests for the equipment filters and `lib/predicates` (the #22 work is in a stash on its branch).
- #23: turn `useRequestDrawer` into a generic drawer-URL hook shared with the equipment drawer.
- #23 or #27 (whichever first shows a date for equipment): move `DateTimeCell` to `components/`.
- #25: move `SaveErrorAlert` to `components/`, with its wording passed in as props.
