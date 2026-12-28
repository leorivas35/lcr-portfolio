# CLAUDE.md

This file guides Claude Code when it works in this repository.

## Project overview

**LCR Portfolio** is a portfolio application. The backend is an ASP.NET Core Web
API on **.NET 10**, split into Clean Architecture layers, with EF Core, SQL Server,
ASP.NET Core Identity and JWT sign-in. Users register, read their profile and
address, and store files (resumes, music, images, ...).

The front end, `LCR_Web/`, is an **Angular 22** SPA (Single Page Application). So far it covers
a public home card, an about page, register, sign-in and the user's own profile; `Docs/` holds the reference material that guides it.

`LCR_Web/` is its own npm project, not part of the `.sln`. `reports/` and `research_notes/` are
research write-ups, not project code or specifications.

Area guides, loaded when you work in that folder. Read them before planning work there:

- `LCR_Web/CLAUDE.md`: front-end rules and commands.
- `LCR_Tests/CLAUDE.md`: test setup, helpers and conventions.

Rules that always apply:

- Do not put the JWT in browser storage. The front end keeps it in memory only.
- Do not use the EF Core in-memory provider in tests.
- Every new endpoint needs both a unit suite and an integration suite.
- Mirror API contract changes (DTO fields, account limits) in `LCR_Web`, which copies them by
  hand: `ACCOUNT_LIMITS` and the DTO interfaces. Backend tests do not catch a mismatch.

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

### Use cases (CQRS with MediatR)

The rules are in `Docs/Architectures-Design Patterns/architecture-guidelines.md`.

- Each use case is a static class in its own file that holds a `Command` or `Query`
  record, an `internal` `Validator` (FluentValidation), an `internal` `Handler`, and
  its DTOs. See `LCR_Application/Features/Profiles/Commands/CreateProfile.cs`.
- Handlers implement `ICommandHandler<TCommand>`, `ICommandHandler<TCommand, TResponse>`
  or `IQueryHandler<TQuery, TResponse>`, which wrap MediatR's `IRequestHandler`. Controllers
  inject `ISender` and call `sender.Send(...)`.
- MediatR is pinned to `[12.5.0]`, the last Apache-2.0 release. Do not upgrade it.
- `AddApplication()` finds handlers and validators by assembly scan. Pipeline behaviors run
  each request as Logging → Validation → Handler. New ones need no manual registration.
- Handlers return `Result` / `Result<T>`. Return an `Error` for expected failures
  (validation, not found, conflict, ...) instead of throwing. In the API,
  `this.ToActionResult(error)` turns it into a ProblemDetails response.
- Writes use `IRepository<T>` plus `IUnitOfWork.SaveChangesAsync`. Profile reads use
  `IProfileReadService`, which projects no-tracking queries straight to DTOs.

### Profile rules (RulesEngine prototype)

- Business rules for a profile's name and description live in the `ProfileRules` section of
  `LCR_API/appsettings.json` and run on Microsoft RulesEngine. The code is in
  `LCR_Application/Features/Profiles/Rules/`.
- `AddProfileRules` adds them to a command's FluentValidation validator (`Register`,
  `CreateProfile`, `UpdateProfile`). Such a validator must be run with `ValidateAsync`.
- Keep structural checks (required, length, format) in the validator. Use a configured rule
  only for policy that should change without a rebuild.
- Rules compile at start-up; a broken expression stops the API. Changes need a restart.
- Expressions can only call registered types (the input and the library's safe defaults). Never
  register a type that reaches files, the network or processes.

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

- A fallback policy requires a token on every endpoint without `[AllowAnonymous]`.
- Register and login share the `auth` rate-limit policy: a fixed window of
  `AccountController.AuthRateLimitPermits` (10) requests a minute per client IP, then 429.
  The policy name and permit count are constants on `AccountController`
  (`AuthRateLimitPolicy`, `AuthRateLimitPermits`), and `ApiServiceCollectionExtensions` and the
  tests reuse them. Change the limit there, not as a literal.
- Another user's profile or file answers **404, not 403**, so ids cannot be probed.
  The rules live in `ProfileAccess` and `StoredFileAccess`. Profiles and their addresses are
  readable by the owner and by admins. Files are deliberately owner-only, even for admins.
- `CreateProfile`, `UpdateProfile`, `DeleteProfile`, `GetProfileList` and `GetProfileSingle`
  have handlers but no endpoints, and **they do no access checks**. Add checks before exposing
  them (`GetProfileById` is the checked version of `GetProfileSingle`).
- Upload actions need `[FileUploadLimit]`, which raises the request body limit to match
  `FileUpload:MaxFileSizeBytes` (50 MB by default).
- In Development only: OpenAPI at `/openapi/v1.json` and Swagger UI at `/swagger`.
- Launch profiles: `http` → `http://localhost:5048`, `https` → `https://localhost:7245`.
- `LCR_API.http` holds sample requests for the VS Code / Visual Studio HTTP client.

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
dotnet run --project LCR_API --launch-profile https  # not with LCR_Web: redirects 5048 to 7245, past its dev proxy

dotnet test --solution LCRPortfolio.sln            # all tests
dotnet test --project LCR_Tests/LCR_UnitTests      # unit tests
dotnet test --project LCR_Tests/LCR_IntegrationTests  # integration tests
dotnet test --project LCR_Tests/LCR_UnitTests -- --filter-method "*MethodName"  # one test

dotnet tool restore                                # install dotnet-ef
dotnet ef migrations add <Name> --project LCR_Infrastructure
dotnet ef database update --project LCR_Infrastructure

docker compose up sql                              # SQL Server only, port 1433
```

- `azure-pipelines.yml` builds the solution and runs all tests in Azure Pipelines. Keep it free of
  secrets; section 6 of the architecture guidelines explains it.
- The API does not apply migrations at startup; run `database update` yourself.
- `dotnet ef` uses `ApplicationContextFactory`: LocalDB by default, or the server in the
  `LCR_CONNECTION_STRING` environment variable.
- `global.json` selects Microsoft.Testing.Platform, so `dotnet test` takes `--project` /
  `--solution` and passes test filters after `--`.
- Compose also defines `lcrapi` (port 5003) and `redis`. `lcrapi` sets no `Jwt__SigningKey`,
  so it fails at startup until you supply one. No code uses Redis yet.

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
