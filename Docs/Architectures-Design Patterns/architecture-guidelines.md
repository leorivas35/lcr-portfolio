# Architecture Guidelines

These are the working rules for back-end development in LCR Portfolio. Unlike the study notes
elsewhere in `Docs/`, this file is a specification: new code should follow it.

- **Requested by:** Leo, December 27, 2026
- **Applies to:** `LCR_API`, `LCR_Application`, `LCR_Domain`, `LCR_Infrastructure` and `LCR_Tests`
- **Status:** the rules in sections 1 to 6 are agreed, except where a line is marked *Proposed*.
  The code does not follow all of them yet; section 7 lists the gaps.

**What the back end is for:** storing and serving files, such as PDFs and music. It runs on
.NET 10 with SQL Server, and its client is `LCR_Web`, the Angular front end.

## Contents

1. [Role and approach](#1-role-and-approach)
2. [Architecture](#2-architecture)
3. [Required libraries](#3-required-libraries)
4. [CQRS rules](#4-cqrs-rules)
5. [Domain events](#5-domain-events)
6. [Build pipeline](#6-build-pipeline)
7. [Where the code stands today](#7-where-the-code-stands-today)
8. [Open questions](#8-open-questions)
9. [Change log](#9-change-log)

## 1. Role and approach

- Work as a software architect with more than 11 years of experience: explain the trade-off
  behind a design decision, and prefer the simplest design that meets these rules.
- Combine **Clean Architecture** (which way dependencies point) with **Event-Driven
  Architecture** (how parts react to each other), and model the business with
  **Domain-Driven Design** (DDD).
- Explain the patterns as the work goes, because this project is also for study: say which pattern
  a change uses, why it fits, and what it costs.
- Cover new code with tests, and keep it buildable in an Azure Pipelines build.
- Record every change or update in a Markdown file in `Docs/`. Update the file that already
  covers the subject, and create one only if none exists. Changes to these rules go in the
  [change log](#9-change-log).

## 2. Architecture

Project references point inward:

```
LCR_API ──► LCR_Application ──► LCR_Domain
   └──────► LCR_Infrastructure ──► LCR_Application, LCR_Domain
```

| Layer | Holds | Must not |
|---|---|---|
| Domain | Aggregates, entities, value objects, domain events | Reference any other project, EF Core, ASP.NET Core or MediatR |
| Application | Commands, queries, handlers, validators, event handlers, interfaces | Reference the `DbContext` or `HttpContext` |
| Infrastructure | EF Core, repositories, Unit of Work, read services, external services | Hold business rules |
| API | Controllers, authentication, dependency injection setup | Hold business rules or query the database |

DDD rules:

- An aggregate protects its own rules. Change its state through methods that name the business
  action (`profile.Rename(name)`), not through public setters.
- Load and save whole aggregates through the aggregate root. One command changes one aggregate;
  other aggregates react through domain events.
- Use value objects for concepts defined by their values, such as `Address`.
- Name commands and events in the language of the business.

## 3. Required libraries

| Library | Version | License | Used for |
|---|---|---|---|
| MediatR | **12.5.0**, pinned (installed) | Apache-2.0 | Dispatching commands, queries and domain events |
| FluentValidation | 12.2.0 (already installed) | Apache-2.0 | Validating requests |
| Entity Framework Core | 10.0.x (already installed) | MIT | Persistence |

**Why MediatR 12.5.0.** It is the last release under Apache-2.0. From 13.0.0, MediatR uses the
Reciprocal Public License 1.5 or a commercial license. The commercial license has a free tier,
but it has eligibility limits and needs a license key. Checked on NuGet on December 27, 2026.

Pin the exact version, so that a routine package update cannot move to a commercial release:

```xml
<PackageReference Include="MediatR" Version="[12.5.0]" />
```

**The trade-off.** 12.5.0 dates from April 2025, and new development happens only in the later
versions, so do not expect fixes. `Docs/ASP_NET/cqrs-fluentvalidation-mediator-dotnet10.md`
recommends the MIT-licensed `Mediator` package for that reason. For this project, the MediatR
decision here takes precedence. Keep MediatR types out of Domain, and behind the project's own
`ICommand` and `IQuery` interfaces, so that it can be replaced later.

### How a request runs

```
Controller ──► ISender.Send ──► LoggingBehavior ──► ValidationBehavior ──► Handler
```

- **Mediator pattern:** the controller sends a message and does not know which class handles it.
  This keeps controllers thin and free of handler dependencies. The cost is that you can no longer
  jump from the call straight to the handler, and that a missing handler is only noticed when the
  request is sent. `MediatorPipelineTests` checks that every command and query has a handler.
- **Pipeline behavior:** a class that wraps every handler, like ASP.NET Core middleware wraps
  every HTTP request. Calling `next` continues to the handler. Use one for work that every
  request needs, so that no handler repeats it. Both are registered in `AddApplication()`, and
  the first one added is the outermost.
- **Project interfaces:** handlers implement `ICommandHandler` or `IQueryHandler`, which build on
  MediatR's `IRequestHandler`. The names show which side of CQRS a handler is on, and make every
  request return a `Result`.

**Validation.** Validators run in `ValidationBehavior`, before the handler. A failure returns a
`Result` with a validation error; it does not throw. Validators check the shape of the request,
and aggregates enforce business rules.

## 4. CQRS rules

| | Command (write) | Query (read) |
|---|---|---|
| Purpose | Changes state | Returns data and changes nothing |
| Data access | Write repository, tracked entities | Straight from the database, `.AsNoTracking()` |
| Unit of Work | **Required** | **Never** |
| Write repositories | Yes | **Never** |
| Returns | `Result`, or `Result<T>` with an id or small result | `Result<T>` with a DTO |

### Command side

- The Unit of Work commits every tracked change in **one atomic transaction**.
- The handler calls `IUnitOfWork.SaveChangesAsync` **once**, as its last step. Repositories and
  domain event handlers never save.
- Avoid `ExecuteUpdateAsync` and `ExecuteDeleteAsync` in commands. They write immediately and
  bypass the change tracker, so they fall outside the Unit of Work. Section 7 lists the one
  existing exception.

```csharp
internal sealed class Handler(IRepository<Profile> profiles, IUnitOfWork unitOfWork)
    : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command command, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(command.Id, cancellationToken);
        if (profile is null)
        {
            return Error.NotFound("Profile.NotFound", $"Profile '{command.Id}' was not found.");
        }

        profile.Rename(command.Name);                          // raises ProfileRenamed
        await unitOfWork.SaveChangesAsync(cancellationToken);  // the only save

        return Result.Success();
    }
}
```

### Query side

- Project to a DTO inside the query, so that SQL Server returns only the columns needed. Never
  load an entity and map it afterwards.
- Query code lives in an Infrastructure read service behind an Application interface, as
  `ProfileReadService` does today. This keeps the `DbContext` out of Application.

```csharp
return context.Profiles
    .AsNoTracking()
    .Where(p => p.Id == id)
    .Select(p => new ProfileDto(p.Id, p.Name, p.Description))
    .FirstOrDefaultAsync(cancellationToken);
```

The code samples in this file show the intended shape. They have not been compiled, and
`Rename` and `ProfileRenamed` do not exist yet.

## 5. Domain events

A domain event records something that has happened in the business, named in the past tense:
`ProfileRenamed`, `DocumentUploaded`.

- Aggregates raise events, and Application handles them. The code that raises an event does not
  know who reacts to it.
- Events are immutable records that carry ids and the values that changed, never entities.
- Domain defines its own `IDomainEvent`. Application wraps it in a MediatR `INotification`, so
  Domain needs no MediatR reference.

Events stay **in process**: there is no message broker and no outbox.

*Proposed* for how they are published:

1. The Unit of Work publishes the collected events **just before** it saves. Handlers that change
   the database then take part in the same transaction, and a failing handler cancels it all.
2. Work that leaves the database, such as sending an email, must not run in those handlers,
   because it cannot be rolled back. No feature needs this yet. The usual answer is an **outbox**
   table, so raise the question again when the first such feature appears.

## 6. Build pipeline

`azure-pipelines.yml`, in the repository root, is the **Continuous Integration** (CI) build. CI
means that every change is built and tested automatically on a clean machine, so a break shows up
in the pull request and not after the merge. The pipeline does not deploy anything.

```
Install SDK ──► Restore ──► Build (Release) ──► Test ──► Publish test results and coverage
```

It runs for every pull request, and for every push to `main`. Changes only in `Docs/`,
`LCR_Web/`, `reports/` or `research_notes/` do not start it.

| Choice | Why | Cost |
|---|---|---|
| Pipeline as code: a YAML file in the repository | Build changes are reviewed in pull requests, and old commits keep the build that fits them | The pipeline still has to be created once in Azure DevOps |
| One job | The API and both test projects share one build, and a free private project runs one job at a time | A larger test suite may need to be split later |
| `ubuntu-24.04`, not `ubuntu-latest` | The build machine changes only when we decide | Someone has to raise the version |
| `Release` configuration | Tests run against the optimized code that would be deployed | None in practice |
| Plain `dotnet` commands for restore, build and test | The same commands run on your machine. The .NET task adds its own test arguments, and some do not fit Microsoft.Testing.Platform | Results need their own publishing step |
| Test results are published even when a test fails | A failed run is when the details are needed | None |
| Pull requests to any branch, not only `main` | Stacked pull requests are tested too | More runs |

The integration tests replace the data boundary with fakes, so the build needs **no SQL Server and
no secrets**. Keep it free of secrets: the GitHub repository is public, and a pull request can
change the code that the build runs. The build also does not prove that EF Core queries, mappings
or migrations work.

Coverage is a report, not a gate: a low number does not fail the build. It counts the EF Core
migrations too, which makes `LCR_Infrastructure` look worse than it is.

### Run the same checks locally

```bash
dotnet restore LCRPortfolio.sln
dotnet build LCRPortfolio.sln --configuration Release --no-restore
dotnet test --solution LCRPortfolio.sln --configuration Release --no-build
```

### Create the pipeline (once)

1. In Azure DevOps, open the project and choose **Pipelines > New pipeline > GitHub**.
2. Sign in, approve the Azure Pipelines GitHub App for `leorivas35/lcr-portfolio`, and select it.
3. Choose **Existing Azure Pipelines YAML file**, the branch that has the file, and
   `/azure-pipelines.yml`. Then choose **Run**.
4. If the run stops with "No hosted parallelism has been purchased or granted", the organization
   has no free build machines yet. Request them from
   [Microsoft's parallel jobs page](https://learn.microsoft.com/azure/devops/pipelines/licensing/concurrent-jobs).
   Approval can take several business days.
5. To block merging when the build fails, require its check in the GitHub branch rules for `main`.

## 7. Where the code stands today

Reviewed on December 27, 2026, after the move to MediatR.

| Rule | Today |
|---|---|
| Clean Architecture layers | In place |
| FluentValidation before each handler | In place, through `ValidationBehavior` |
| Queries use `.AsNoTracking()` and DTOs | In place in `ProfileReadService` and `StoredFileStore.FindAsync` |
| MediatR | In place for every use case |
| Domain events | **Missing** |
| Azure Pipelines build | `azure-pipelines.yml` is written. The pipeline still has to be created in Azure DevOps (section 6) |
| Aggregates protect their state | **Gap.** `Profile` has public setters and no behavior |
| Repositories are write-only | **Gap.** `IRepository.Query()` offers reads. No code calls it, so it can be removed |
| Every write goes through the Unit of Work | **Gap.** `StoredFileStore.UpdateAsync` uses `ExecuteUpdateAsync`, so it does not load the old file (up to 50 MB by default). `IdentityService.RegisterAsync` runs its own transaction, because ASP.NET Core Identity saves the user itself |

## 8. Open questions

| Question | Until it is answered |
|---|---|
| Should events be published before the save, as section 5 proposes? | Section 5 is the default |

## 9. Change log

Add the newest entry at the top.

| Date | Change |
|---|---|
| 2026-12-27 | Added `azure-pipelines.yml`, which builds the solution and runs both test projects, and section 6 to explain it. Later sections moved down by one. |
| 2026-12-27 | Moved all use cases to MediatR 12.5.0: controllers send through `ISender`, and two pipeline behaviors replace the logging and validation decorators. Added "How a request runs" to section 3. |
| 2026-12-27 | Recorded Leo's answers: scope, purpose, in-process events, tests and pipeline, explaining patterns, and moving all existing handlers to MediatR. |
| 2026-12-27 | Created the guidelines from Leo's requirements, with a review of the current code. |
