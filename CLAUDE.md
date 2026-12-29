# Sarcio — notes for Claude

Stories are built with the `story-workflow` skill: one task per phase (start, plan, decisions, build,
tests, refactor, clean-up, verify, QA, ship); the QA phase uses the `story-qa` skill. This file holds
the project facts both need.

## Layout and rules
- `src/Sarcio.Domain` (business rules), `src/Sarcio.Infrastructure` (EF Core, SQL Server),
  `src/Sarcio.Api` (minimal API), `src/Sarcio.Web` (React 19, MUI 9, MUI X DataGrid, Vite, TypeScript),
  `tests/Sarcio.Domain.Tests` (xUnit v3).
- Organize by aggregate in every project, with the same names in each layer: `WorkRequests`
  (class `WorkRequest`), `Assets` (class `Asset`), `Users` (class `User`). The users' words appear only in URLs
  and UI text: "Requests" (`/requests`), "Equipment" (`/equipment`, `/api/equipment`), "Users" (`/users`).
- No technology prefixes (`Ef…`, `SqlServer…`), no technical-role folders (`Configurations/`).
- The same operation has the same name for every aggregate, in every layer: **Create** (`WorkRequest.CreateAsync`,
  `CreateWorkRequest` endpoint, `createRequest()`, `CreateRequestForm`, `onCreated`, drawer `openCreate`), **Update**
  (`UpdateDetails`, `UpdateAsset` endpoint, `updateAsset()`), and so on. The users' verbs ("Report a broken machine", "Add
  equipment") stay in UI text only. Each feature folder has the same files: `types`, `api`, `rules`, `values`
  (empty form values, `valuesOf`), `<Thing>Form`, `Create<Thing>Form`, `<Thing>Details`, `<Thing>Drawer`.
- Member order in every C# type: constants, fields, constructors (public, then private, the EF one last),
  properties, public methods (static factories first), private methods, nested types. Test classes: helpers
  first, then tests grouped by the member they test, in the class's order.
- API endpoints follow REPR: one class per operation implementing `Endpoints/IEndpoint`, in its aggregate folder,
  named after the operation (`Assets/RetireAsset`): a static `Map` with its route, a private `HandleAsync`, and its
  request as a nested `Body` record. List each new endpoint in `Endpoints/EndpointMapping` (explicit, no scanning).
  A body that changes something implements `IVersionedBody` and the route adds `.RequireVersion()` (400 when the
  version is missing); shared lookups and 404s are in `<Aggregate>Lookup`.
- Domain: aggregates validate with `ValidationErrors` → `DomainValidationException` (400 with field
  errors); `ConflictException` → 409; `ConcurrencyConflictException` (code "concurrency"); a
  `rowversion` `Version` on each aggregate. All errors are Problem Details from `ErrorHandling/`.
- Web: shared pieces in `components/` and `lib/` (free-text filters such as location or team: `lib/textFilters`,
  `TextListFilter`; a text field suggesting recorded values: `SuggestingInput`; a one-choice list filter: `ChoiceFilter`;
  confirmed drawer actions such as retire or deactivate: `DrawerActions`). Pickers live with their aggregate:
  `assets/AssetPicker`, `users/UserPicker`; feature code in `features/<aggregate>/`; pages in `pages/`.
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
- #44: editing a user can change their role (#41); decide what happens to requests assigned to a technician who
  is no longer one, alongside deactivated users (#43).
