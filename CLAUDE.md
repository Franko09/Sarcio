# Sarcio — notes for Claude

Stories are built with the `story-workflow` skill: one task per phase (start, plan, decisions, build,
tests, refactor, clean-up, verify, QA, ship); the QA phase uses the `story-qa` skill. This file holds
the project facts both need.

## Layout and rules
- `src/Sarcio.Domain` (business rules), `src/Sarcio.Infrastructure` (EF Core, SQL Server),
  `src/Sarcio.Api` (minimal API), `src/Sarcio.Web` (Vue 3, Nuxt UI 4 through its Vite plugin, Tailwind CSS 4, Vite,
  TypeScript 6),
  `tests/Sarcio.Domain.Tests` (xUnit v3), `tests/Sarcio.Api.Tests` (the real API in memory on a throwaway SQL
  Server database, `SARCIO_TEST_SQL`, default Jarvis; CI runs a SQL Server container).
- Organize by aggregate in every project, with the same names in each layer: `WorkRequests`
  (class `WorkRequest`), `Assets` (class `Asset`), `Users` (class `User`), `Roles` (class `Role`, `/roles`,
  `/api/roles`: a name and a set of `Permission`s; the catalogue with areas and labels is `PermissionCatalogue`,
  and a new permission is added there, in the web's `features/roles/types.ts`, and to roles by migration; a
  user has one role, `User.RoleId`; the starting four come from the `AddRoles` migration, their ids in
  `Persistence/Roles/SeededRoles`), `Settings` (app-wide settings; `SignInSettings`, one record with a fixed id from
  its migration: who must use MFA, the MFA section of `/settings`, `/api/settings/sign-in`). Sign-in is `Accounts`: the user's
  access rules are on `User` (`GiveAccess`, `CompleteAccessSetup`, `RemoveAccess`, `CanSignIn`); passwords,
  setup links and the session cookie are ASP.NET Core Identity, in `Infrastructure/Accounts` behind
  `IAccountService`, with the `Account` entity in `Persistence/Accounts`; the endpoints are in `Api/Accounts`
  (`/api/account`); the web's are in `features/accounts`. MFA is Identity's authenticator (TOTP), recovery codes and
  remember-device cookie, behind `IAccountService` (`MfaRules` holds its numbers and messages, mirrored by the web's
  `accounts/mfaRules.ts`); sign-in is two steps when it's on (`SignIn`, then `SignInWithCode`). While a role requires
  MFA that the user hasn't turned on, the session gets no permissions (`SessionClaims`, `MustSetUpMfa`) and the web
  shows `pages/MfaRequiredPage` in place of every page. The users' words appear only in URLs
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
  version is missing); shared lookups and 404s are in `<Aggregate>Lookup`. Every endpoint needs a signed-in
  user (the fallback policy in `Program.cs`); open ones add `.AllowAnonymous()`, and every other one names what it
  needs with `.RequirePermission(Permission.X, …)` (any of them; `Endpoints/EndpointPermissions`). A new endpoint
  gets a row in `tests/Sarcio.Api.Tests/EndpointPermissionTests`. The session
  holds the role's permissions, refreshed from the database on every request (`SessionClaims`). The signed-in
  user's id: `ClaimsPrincipal.UserId()`; their permissions: `.Has(Permission.X)`, `.Permissions()`. Nobody gives
  more than they have: an endpoint that gives a role, changes someone who has one, or sets a role's permissions
  checks `Api/Roles/Grants` first (403). Deactivating, deleting, removing access or changing the role of a user
  calls `LastAdministrator.EnsureOthersRemainAsync` first (409 "last-administrator").
- Domain: aggregates validate with `ValidationErrors` → `DomainValidationException` (400 with field
  errors); `ConflictException` → 409; `ConcurrencyConflictException` (code "concurrency"); a
  `rowversion` `Version` on each aggregate. All errors are Problem Details from `ErrorHandling/`.
- Web: Vue single-file components with `<script setup lang="ts">`; Nuxt UI components (`UButton`, `UTable`, …) and
  composables (`useToast`) are auto-imported, with their types in the generated `components.d.ts` and
  `auto-imports.d.ts` (committed; a Vite run refreshes them). Icons are Lucide names (`i-lucide-wrench`). The theme
  (blue on slate, fully rounded controls) is in `vite.config.ts`. Shared components are grouped by role in `components/`:
  `controls/` (small building blocks: `AppChip`, `TextLink`, `SuggestingInput`, `FormActions`), `table/`, `filters/`,
  `drawers/` (the drawer and its detail pieces), `dialogs/`, `alerts/`; `PageHeader` is in `layout/` with the page
  frame. Put a new shared component in the folder of its role. Shared pieces in `components/` and `lib/`:
  composables in `lib/composables/`: `useAsync`, `useForm` (unsaved-changes guard), `useDialogForm` (a one-field form in a
  `FormDialog`), `useUrlFilters`, `useDrawerUrl`, `useNotify` (toasts); plain helpers (`api`, `dates`, `validation`, …) in `lib/`;
  the list table `ListTable` (one virtually scrolled list, no pages; rows stay one line high) with `tableColumns` (`sortableHeader`, `chipColumn`); `SideDrawer` + `DrawerHeader` (which
  names the drawer); `DetailList`/`DetailItem`/`DetailText`; free-text filters such as location or team:
  `lib/textFilters`, `TextListFilter`; a text field suggesting recorded values: `SuggestingInput`; a one-choice list
  filter: `ChoiceFilter`; confirmed drawer actions such as retire or deactivate: `DrawerActions`; a small dialog holding
  a form, such as a cancel reason or a technician: `FormDialog`. Form fields use Nuxt UI's `UFormField` directly (it
  links the label, error and help to the input). Pickers live with their aggregate: `assets/AssetPicker`,
  `users/UserPicker`; feature code in `features/<aggregate>/`; pages in `pages/`, loaded on first visit
  (`router.ts`). A link inside a drawer or detail: `TextLink`. A form's Cancel and submit buttons: `FormActions`.
  A password field: `controls/PasswordInput`. A link to copy and send: `dialogs/CopyLinkDialog`. Pages before
  sign-in use `layout/AccountFrame` and `meta: { public: true }` in `router.ts`; every other route needs a
  signed-in user (`features/accounts/signInGuard`). Who is signed in: `useCurrentUser()` (`can('ManageAccess')`,
  `permissions`); buttons and actions show only with `can(...)`, mirroring the endpoint's permission; a page's
  permissions are on its `layout/navigation` item (`canOpen`; a refused page renders `pages/NoAccessPage` at its
  own URL), and so is its menu section: Maintenance (daily work), then the collapsible Management (Users, Roles) and
  Configuration (its Settings page, `/settings`, holds app-wide settings as one card per section, MFA first); a page outside the menu names itself with `meta: { title }` in `router.ts`; `isWithin` in `features/roles/rules` mirrors `Grants` to hide what the API would refuse. Technician pickers are `UserPicker takes-repairs`.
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
  in `src/Sarcio.Web`: `npm run lint`, `npm run format:check`, `npm test`, `npm run build` (`vue-tsc -b`, then Vite).
  Format with `npm run format` (Prettier, settings in `.prettierrc.json`) before committing. TypeScript stays on 6:
  `vue-tsc` needs its JavaScript API, which TypeScript 7 doesn't have.
- Web tests go in `src/Sarcio.Web/tests/`, mirroring `src/` (`tests/features/assets/rules.test.ts` tests
  `src/features/assets/rules.ts`), never next to the code.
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
- Signing in: on a database copy where no administrator can sign in, the API logs the first administrator's
  setup link at startup (`Accounts:FirstAdministrator` in `appsettings.Development.json`, `admin@sarcio.example`);
  start it with `Accounts__AppUrl=http://localhost:5174` so the link opens on your Vite. Open it, choose a
  password, and you're signed in. Others get access from their user drawer.
- While your API runs it locks the Release output: stop it before building again.
- Stop only those processes afterwards (match `Sarcio.Api` + `5199`, `vite` + `5174`, the Edge user-data-dir).

## Cleanups waiting for a story
Do these in the story named, then delete the line.
- #68: the sign-in methods are a new section of Configuration › Settings (`pages/SettingsPage`, `features/settings`,
  `SignInSettings`); people who sign in through a provider skip Sarcio's MFA (`MustSetUpMfaAsync`, the code step).
