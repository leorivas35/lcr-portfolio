# CLAUDE.md

This file guides Claude Code when it works in this repository.

## Project overview

**LCR Portfolio** is a portfolio application. The backend is an ASP.NET Core Web
API on **.NET 10**, split into Clean Architecture layers, with EF Core, SQL Server,
ASP.NET Core Identity and JWT sign-in. Users register, read their profile and
address, and store files (resumes, music, images, ...).

The front end, `LCR_Web/`, is an **Angular 22** SPA (Single Page Application). So far it covers
a public home card, an about page, register, sign-in and the user's own profile; `Docs/` holds the reference material that guides it.

## Repository layout

```
LCRPortfolio.sln            All four layers and both test projects
LCR_API/                    Composition root and HTTP endpoints
  Program.cs                Service registration and middleware order
  Common/                   API registrations, CORS settings, error mapping, upload limit
  Features/Account/         AccountController and its request models
  Features/Archive/         ArchiveController and its request models
  OpenApi/  Security/       Bearer scheme for OpenAPI; CurrentUser (claims -> ICurrentUser)
LCR_Application/            Use cases
  Common/                   Messaging, Behaviors, Results, Persistence, Security, Files, Storage
  Features/                 Profiles, FileDocuments, FileImages (one file per use case)
LCR_Domain/                 Entities and value objects, no framework dependencies
  Common/                   BaseEntity, StoredFileEntity
  Entities/  ValueObjects/  Profile, AddressHistory, FileDocument, FileImage; Address
LCR_Infrastructure/         EF Core and external services
  Config/                   Entity type configurations
  Configuration/            Azure Key Vault and App Configuration sources
  Data/                     ApplicationContext, repositories, unit of work, interceptor
  Migrations/               EF Core migrations
  SecurityManager/          Identity (AppUser, IdentityService) and JWT issuing
  Services/                 File store, profile reads, secrets, local disk storage
LCR_Tests/                  LCR_UnitTests and LCR_IntegrationTests
LCR_Web/                    Angular app (its own npm project, not in the .sln)
  src/proxy.conf.json       Sends /api/** from the dev server to http://localhost:5048
  src/app/core/             Auth service, guard, interceptors, API error mapping
  src/app/shared/           Reusable components (text-field, icon)
  src/app/features/         Lazy pages: home, about, account/login, account/register, profile
Docs/                       Reference notes (Angular, ASP_NET, Architectures-Design Patterns,
                            Development Patterns, RxJS, TypeScript)
reports/  research_notes/   Research write-ups (not project code or specifications)
.claude/agents/             Subagents: code-improver (read-only reviewer),
                            net-clean-code-writer (writes, builds and tests C#),
                            angular-writer (writes, builds and tests Angular)
.claude/skills/             Skill: web-design-rules (how the front end must look)
.vscode/                    launch, tasks, settings; mcp.json registers the angular-cli MCP server
Dockerfile, docker-compose.yaml, compose.debug.yaml
dotnet-tools.json           Local tool: dotnet-ef
global.json                 Selects the Microsoft.Testing.Platform test runner
```

## Architecture

Project references point inward:

```
LCR_API ──► LCR_Application ──► LCR_Domain
   └──────► LCR_Infrastructure ──► LCR_Application, LCR_Domain
```

- **Domain** depends on nothing: no EF Core, no ASP.NET Core references.
- **Application** depends only on Domain and declares the interfaces that
  Infrastructure implements. It references the EF Core package for async query
  operators only; the DbContext and SQL Server stay in Infrastructure.
- **Infrastructure** implements those interfaces (`AddInfrastructure`).
- **API** wires everything up. Handlers reach the signed-in user through
  `ICurrentUser`, never `HttpContext`.

### Use cases (CQRS without a mediator)

- Each use case is a static class in its own file that holds a `Command` or `Query`
  record, an `internal` `Validator` (FluentValidation), an `internal` `Handler`, and
  its DTOs. See `LCR_Application/Features/Profiles/Commands/CreateProfile.cs`.
- Handlers implement `ICommandHandler<TCommand>`, `ICommandHandler<TCommand, TResponse>`
  or `IQueryHandler<TQuery, TResponse>`. Controller actions inject the interface with
  `[FromServices]`. There is no mediator library, although
  `Docs/ASP_NET/cqrs-fluentvalidation-mediator-dotnet10.md` discusses one.
- `AddApplication()` finds handlers and validators by assembly scan and wraps each
  handler as Logging → Validation → Handler. New ones need no manual registration.
- Handlers return `Result` / `Result<T>`. Return an `Error` for expected failures
  (validation, not found, conflict, ...) instead of throwing. In the API,
  `this.ToActionResult(error)` turns it into a ProblemDetails response.
- Writes use `IRepository<T>` plus `IUnitOfWork.SaveChangesAsync`. Profile reads use
  `IProfileReadService`, which projects no-tracking queries straight to DTOs.

### Domain model

- `BaseEntity` (abstract) gives every entity:
  - `Guid Id`, created with `Guid.CreateVersion7()` (time-ordered, index friendly).
    The database never generates ids.
  - `CreatedAtUtc` / `UpdatedAtUtc` with protected setters. `AuditTimestampsInterceptor`
    sets them on save; domain code and handlers must not.
- `Profile` is the aggregate root. `OwnerId` is the Identity user id, with at most one
  profile per user. Deleting a profile cascades to its `AddressHistories`, `Documents`
  and `Images`. Their `ProfileId` foreign key is a shadow property (`ShadowKeys.ProfileId`).
- `FileDocument` and `FileImage` both derive from `StoredFileEntity`, which holds the
  metadata, the bytes (`Content`) and the column length constants.
- `Address` is a value object, mapped as an owned type on `AppUser` (`Address_*` columns
  in `AspNetUsers`). No endpoint sets it yet.
- `AddressHistory` has no properties yet.

### Stored files

- File bytes live in SQL Server as `varbinary(max)`. `image/*` uploads go to `FileImages`
  and everything else to `FileDocuments`.
- Both types share the generic handlers in `LCR_Application/Common/Files/StoredFileHandlers.cs`;
  the per-type use cases are thin subclasses. Change shared behavior in the base classes.
- Do not load `Content` in read paths. `StoredFileStore` streams downloads, and updates
  with `ExecuteUpdateAsync`, which bypasses the interceptor, so it sets `UpdatedAtUtc` itself.
- `IFileStorage` / `LocalFileStorage` (disk storage) is registered but no handler uses it.

### API

| Endpoint | Access |
| --- | --- |
| `POST /api/account/register` | Anonymous, rate limited |
| `POST /api/account/login` | Anonymous, rate limited |
| `GET /api/account/profiles/me` | Signed in (own profile) |
| `GET /api/account/profiles/{id}` | Owner or Admin |
| `GET /api/account/profiles/{id}/address` | Owner or Admin |
| `POST /api/archive` | Signed in (multipart upload) |
| `GET /api/archive/{id}` | Owner only (download) |
| `PUT /api/archive/{id}` | Owner only (multipart) |

- A fallback policy requires a token on every endpoint without `[AllowAnonymous]`.
- Register and login share the `auth` rate-limit policy: a fixed window of
  `AccountController.AuthRateLimitPermits` (10) requests a minute per client IP, then 429.
  The policy name and permit count are constants on `AccountController`
  (`AuthRateLimitPolicy`, `AuthRateLimitPermits`), and `ApiServiceCollectionExtensions` and the
  tests reuse them. Change the limit there, not as a literal.
- Another user's profile or file answers **404, not 403**, so ids cannot be probed.
  The rules live in `ProfileAccess` and `StoredFileAccess`. Files are deliberately
  owner-only, even for admins.
- `CreateProfile`, `UpdateProfile`, `DeleteProfile`, `GetProfileList` and `GetProfileSingle`
  have handlers but no endpoints, and **they do no access checks**. Add checks before exposing
  them (`GetProfileById` is the checked version of `GetProfileSingle`).
- Upload actions need `[FileUploadLimit]`, which raises the request body limit to match
  `FileUpload:MaxFileSizeBytes` (50 MB by default).
- In Development only: OpenAPI at `/openapi/v1.json` and Swagger UI at `/swagger`.
- Launch profiles: `http` → `http://localhost:5048`, `https` → `https://localhost:7245`.
- `LCR_API.http` holds sample requests for the VS Code / Visual Studio HTTP client.

## Front end (`LCR_Web/`)

- Call the API with relative URLs (`/api/...`). The dev server proxies them, so CORS is not used.
  Run the API with the `http` profile: the `https` profile redirects port 5048 to 7245, which
  sends the browser around the proxy.
- `Auth` keeps the JWT **in memory only**, so refreshing the page signs the user out. There is no
  refresh token. Do not put the token in browser storage.
- `authInterceptor` adds the token to `/api/` URLs only. `errorInterceptor` signs out on a 401 from
  any API call except login.
- Forms use Signal Forms. `toFormErrors` maps the API's ProblemDetails onto the form's fields.
- `ACCOUNT_LIMITS` (`core/auth/auth.models.ts`) and the DTO interfaces copy the API by hand. Update
  them when the API changes.
- Dates read from the database are sent without a `Z`. Read them with `parseUtc`, not `new Date`.
- Follow the `web-design-rules` skill for anything visual. The design is in Figma:
  <https://www.figma.com/design/6m3JwpchulWVmasli7hrDD>. Its colors and type sizes are Tailwind
  theme tokens in `src/styles.css`, next to the shared `card`, `btn-primary` and `link` classes.
- `/` and `/about` are public with fixed text; `/profile` needs sign-in and shows API data.
- Icons: add the Heroicons path to `shared/icon/icon.ts`. Do not install an icon package.
- Code style: standalone components, signals, zoneless, `@Service`, Tailwind, Prettier. Specs sit next
  to the code and use Vitest.

## Configuration

- `Jwt:SigningKey` (at least 32 characters) is **required and not in appsettings**; the API
  does not start without it. Set it once per machine:
  `dotnet user-secrets set "Jwt:SigningKey" "<random value>" --project LCR_API`
- `ConnectionStrings:DefaultConnection` points to LocalDB in Development and to the `sql`
  compose service in `appsettings.json`.
- `KeyVault:VaultUri` and `AppConfiguration:Endpoint` turn on the Azure sources; empty means
  off. Key Vault secret names use `--` for `:`.
- `Cors:AllowedOrigins` is `http://localhost:4200` in Development and empty elsewhere.
- Settings use the options pattern, with `ValidateOnStart` for JWT, upload and CORS settings.
- Never commit real secrets. Use user secrets, environment variables or Key Vault.

## Commands

Run from the repository root. The .NET 10 SDK is required.

```bash
dotnet build LCRPortfolio.sln                      # build the solution
dotnet run --project LCR_API                       # run the API (http profile, port 5048)
dotnet run --project LCR_API --launch-profile https

dotnet test --solution LCRPortfolio.sln            # all tests
dotnet test --project LCR_Tests/LCR_UnitTests      # unit tests
dotnet test --project LCR_Tests/LCR_IntegrationTests  # integration tests
dotnet test --project LCR_Tests/LCR_UnitTests -- --filter-method "*MethodName"  # one test

dotnet tool restore                                # install dotnet-ef
dotnet ef migrations add <Name> --project LCR_Infrastructure
dotnet ef database update --project LCR_Infrastructure

docker compose up sql                              # SQL Server only, port 1433
```

Front end, from `LCR_Web/`:

```bash
npm ci                                             # install packages
npm start                                          # dev server on http://localhost:4200 (start the API too)
npm test -- --watch=false                          # unit tests
npm run build                                      # production build
npx prettier --write src                           # format
```

- The API does not apply migrations at startup; run `database update` yourself.
- `dotnet ef` uses `ApplicationContextFactory`: LocalDB by default, or the server in the
  `LCR_CONNECTION_STRING` environment variable.
- `global.json` selects Microsoft.Testing.Platform, so `dotnet test` takes `--project` /
  `--solution` and passes test filters after `--`.
- Compose also defines `lcrapi` (port 5003) and `redis`. `lcrapi` sets no `Jwt__SigningKey`,
  so it fails at startup until you supply one. No code uses Redis yet.

## Testing

- The test projects use **xUnit v3** (`xunit.v3`) on **Microsoft.Testing.Platform**, with
  NSubstitute for fakes and `Microsoft.Testing.Extensions.CodeCoverage`. `Xunit` and
  `NSubstitute` are global usings. Pass `TestContext.Current.CancellationToken` to async calls.
- Every Account and Archive endpoint has a unit suite
  (`LCR_UnitTests/Api/<Controller>/<Endpoint>Tests.cs`, controller with fake handlers) and an
  integration suite (`LCR_IntegrationTests/Api/<Controller>/<Endpoint>EndpointTests.cs`).
  Add both for a new endpoint.
- Handler, validator and service tests go in `LCR_UnitTests/Application` and
  `LCR_UnitTests/Infrastructure`. `InternalsVisibleTo` gives `LCR_UnitTests` access to
  internal handlers, validators and services.
- Unit test helpers: `ControllerTestContext` and `FakeCurrentUser`.
- Integration tests use `ApiFactory` (`WebApplicationFactory<Program>`): real routing, JWT,
  handlers and access checks, with only the data boundary faked. Create one per test, call
  `Fake<T>()` before the first request, and use `CreateClientAs(userId, roles)` to sign in.
- Rate-limit tests (`LoginEndpointTests`, `RegisterEndpointTests`) send
  `AuthRateLimitPermits` allowed requests, then expect 429. They also check that the rejected
  request never reached `IIdentityService`.
- No test runs against a real database yet, so EF Core queries, mappings and migrations are
  not covered. Tests that need real SQL Server should follow
  `Docs/ASP_NET/Test Framework for Unit and Integration Testing_XUnit was choose.md`
  (Testcontainers.MsSql + Respawn). **Do not use the EF Core in-memory provider.**
- Unit tests must not need Docker. Integration tests may use real SQL Server via containers.

## Conventions

The `.editorconfig` sets C# style. The main rules:

- 4-space indentation in `.cs` files, 2 spaces in `.csproj` and JSON files.
  C# files use a UTF-8 BOM and end with a newline.
- Allman braces (opening brace on its own line).
- File-scoped namespaces matching the folder (`namespace LCR_Domain.Entities;`).
- Prefer `var`; prefer `int`/`string` over `Int32`/`String`.
- Naming: PascalCase for types, members and constants; private instance
  fields `_camelCase`; private static fields `s_camelCase`; interfaces `I`-prefixed.
- Block-bodied methods and constructors; expression-bodied properties are fine.
- Primary constructors for dependency injection; `internal sealed` for implementations.
- `System.*` usings first.
- `Nullable` and `ImplicitUsings` are on in every project. Use `required` for
  mandatory properties.
- Use collection expressions (`= [];`) to initialize navigation collections.
- Define each length limit once as a constant and reuse it in the request model,
  validator and EF Core configuration.
- Keep ASP.NET Core and EF Core packages on the 10.0.x line: 11.x targets net11.0.
- The `.editorconfig` was adapted from the Roslyn repo. Its
  `file_header_template` (.NET Foundation license) and `src/...` path sections
  do not apply here: **do not add .NET Foundation license headers to files.**

## Planned stack (from `Docs/`)

`Docs/Angular/spa-angular-erp.md` describes the target full-stack design. Not built yet:

- **Front end:** NgRx SignalStore, role guards, and pages for files and addresses.
- **Back end:** optimistic concurrency (row versions and HTTP 409 responses).
- **Hosting:** nginx serves the SPA and proxies `/api/*` to the API on the same origin,
  so no CORS is needed in production.

The other notes in `Docs/` are study references. Read them when you work on the
matching area. They are not specifications for code in this repo.

## Communication
- Whenever you finish creating or editing a document or file, end your reply
  with a short "✅ Done updating <file>" line that lists what changed.
