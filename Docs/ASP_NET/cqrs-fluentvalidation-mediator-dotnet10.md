# CQRS in ASP.NET Core (.NET 10) with FluentValidation and a Free Mediator

*An architect's guide. The primary reference is the [Azure Architecture Center CQRS pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs).*

> **TL;DR**
> - CQRS splits your application into **commands**, which change state and express business intent, and **queries**, which read state and return DTOs with no side effects.
> - Adopt it **in phases**. Start with logical CQRS on one database. Move to separate read models fed by a transactional outbox when the read load or the read shape justifies it. Use event sourcing only if the domain really needs it.
> - Use **FluentValidation** inside a **mediator pipeline behavior**, so every command is validated before its handler runs.
> - Use **[martinothamar/Mediator](https://github.com/martinothamar/Mediator)** (MIT, source-generated) as the mediator. MediatR v13+ is no longer free for every company. Section 3 explains the choice.

---

## Table of contents

1. [The problem CQRS solves](#1-the-problem-cqrs-solves)
2. [The solution in one picture](#2-the-solution-in-one-picture)
3. [Choosing a free mediator](#3-choosing-a-free-mediator)
4. [Adoption roadmap: three phases](#4-adoption-roadmap-three-phases)
5. [Solution layout](#5-solution-layout)
6. [Phase 1 implementation: logical CQRS on one database](#6-phase-1-implementation-logical-cqrs-on-one-database)
7. [Validation strategy: where each rule lives](#7-validation-strategy-where-each-rule-lives)
8. [Phase 2: separate read models with an outbox](#8-phase-2-separate-read-models-with-an-outbox)
9. [Phase 3: event sourcing (only if needed)](#9-phase-3-event-sourcing-only-if-needed)
10. [Container concerns](#10-container-concerns)
11. [When not to use CQRS](#11-when-not-to-use-cqrs)
12. [Architecture decision checklist](#12-architecture-decision-checklist)
13. [References](#13-references)

---

## 1. The problem CQRS solves

The Azure reference describes the traditional approach: **one data model serves both reads and writes**. That works well for simple CRUD. As an application grows, it causes these problems:

| Problem | What it looks like in an ASP.NET Core app |
|---|---|
| **Data mismatch** | Your EF Core entity is shaped for invariants and relationships, but every screen needs a different flattened projection. DTO mapping grows everywhere. |
| **Lock contention** | Writes and heavy reporting queries hit the same tables and rows at the same time. |
| **Performance problems** | You can't index or denormalize for reads without hurting writes, and the reverse is also true. |
| **Security overlap** | One model exposes fields that should be writable to some callers and only readable to others, so authorization logic gets tangled. |

Reads and writes have different shapes, different scale, and different change rates. CQRS stops pretending they're the same thing.

## 2. The solution in one picture

```mermaid
flowchart LR
    subgraph API["ASP.NET Core Minimal API"]
        E1["POST /reservations"] --> C["BookRoomCommand"]
        E2["GET /reservations/{id}"] --> Q["GetReservationQuery"]
    end

    C --> M["Mediator pipeline<br/>(logging → validation → handler)"]
    Q --> M

    M --> CH["Command handler<br/>Domain model / aggregates"]
    M --> QH["Query handler<br/>DTO projections, no tracking"]

    CH --> W[("Write model<br/>normalized")]
    QH --> R[("Read model<br/>Phase 1: same DB<br/>Phase 2: separate store")]
    W -. "Phase 2: outbox → projector" .-> R
```

Rules from the reference, translated into code conventions:

- **Commands are business tasks, not data updates.** Name them `BookRoom`, `CancelReservation`, or `CheckInGuest`, never `UpdateReservation`. A command returns at most an identifier or a small result. It does **not** return the read model.
- **Queries never change data.** They return **DTOs with no domain logic**, projected directly from the database.
- **Validate commands before they run.** The reference says commands can be validated on the client and checked again on the server. FluentValidation is the server-side gate.
- **Commands may be processed asynchronously.** The reference mentions queues. You don't need that on day one, and Phase 2 sets you up for it.

## 3. Choosing a free mediator

> **Note:** A mediator is not required for CQRS. CQRS is a *modeling* decision. A mediator is a *dispatch convenience* that gives you one place to attach cross-cutting behaviors such as validation, logging, transactions, and metrics. Take that trade-off on purpose.

### Licensing landscape (checked December 2026)

| Option | License | Notes |
|---|---|---|
| **MediatR v13+** | Dual: RPL 1.5 or the Lucky Penny commercial license | Free "Community" tier for companies under $5M gross revenue, non-profits, education and non-production use, but you must register for a key. Larger companies pay. ([announcement](https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/)) |
| **MediatR ≤ 12.x** | Apache 2.0 | Still free, but **frozen**: no fixes and no .NET 10 work. Not a good base for new code. |
| **[martinothamar/Mediator](https://github.com/martinothamar/Mediator) 3.x** | **MIT** | A source generator. Handlers are wired at compile time, with no reflection and no runtime assembly scanning. Its API is very close to MediatR's. |
| **[Wolverine](https://wolverinefx.net/)** (JasperFx) | MIT | Includes a mediator, a message bus, and a built-in transactional outbox. Powerful, but it brings its own conventions and runtime. |
| **Hand-rolled dispatcher** | Yours | Around 60 lines of code. You own pipeline ordering, decorators, and every bug. |

### Decision: `Mediator` (martinothamar), v3.x

**Why:**

1. **MIT, with no revenue clause and no license key.** It's safe for personal, startup, and enterprise use alike.
2. **Compile-time generation.** Missing handlers become build errors, not runtime exceptions. Dispatch is close to a direct method call.
3. **Container friendly.** No reflection means it works with **trimming and Native AOT**, which matters for small, fast-starting images (see section 10).
4. **Low migration cost.** Its interfaces (`ICommand<T>`, `IQuery<T>`, `IPipelineBehavior<,>`) look very much like MediatR's, so existing MediatR knowledge carries over.

**When I'd choose differently:**

- **Wolverine** when Phase 2 or 3 arrives *and* you want a single framework for in-process handlers, durable messaging, and the outbox.
- **Hand-rolled** when the team bans source generators or needs only two or three handlers.

**Packages:**

```bash
dotnet add package Mediator.Abstractions
dotnet add package Mediator.SourceGenerator      # in the executable (API) project
dotnet add package FluentValidation
dotnet add package FluentValidation.DependencyInjectionExtensions
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

> **Warning:** Don't use `FluentValidation.AspNetCore` auto-validation. The FluentValidation maintainers have deprecated it. Validating in the mediator pipeline is explicit and works the same way for HTTP, background jobs, and tests.

## 4. Adoption roadmap: three phases

The guide follows a deliberate maturity path. Each phase is a complete, shippable architecture. Move to the next one only when you can name the problem it solves.

| Phase | What changes | Trigger to move on | Consistency |
|---|---|---|---|
| **1. Logical CQRS, one DB** | Separate command and query code paths, separate models (aggregates vs DTOs), one database | Read queries become slow or complex even after indexing; reads need a different shape or store | Strong (one transaction) |
| **2. Read models + outbox** | Commands write state **and** an outbox row in one transaction; a projector builds denormalized read tables or a read store | You need an audit trail of every change, temporal queries, or rebuildable views | **Eventual** (read side lags) |
| **3. Event sourcing** | The event stream *is* the write model; read models are projections of it | Rarely | Eventual |

This matches the reference's distinction between *separate models in a single data store* and *different data stores*, and its note that event sourcing adds significant complexity.

## 5. Solution layout

Organize by **feature (vertical slice)**, not by technical layer. Each use case keeps its command, validator, handler, and endpoint together:

```text
src/
  Hotel.Api/
    Program.cs
    Infrastructure/
      WriteDbContext.cs
      ReadDbContext.cs
      Behaviors/
        LoggingBehavior.cs
        ValidationBehavior.cs
      ValidationExceptionHandler.cs
    Domain/
      Reservation.cs
    Features/
      Reservations/
        BookRoom/
          BookRoomCommand.cs
          BookRoomValidator.cs
          BookRoomHandler.cs
        CancelReservation/
          ...
        GetReservation/
          GetReservationQuery.cs
          GetReservationHandler.cs
          ReservationDto.cs
        ReservationEndpoints.cs
  Hotel.Api.Tests/
docker-compose.yml
Dockerfile
```

## 6. Phase 1 implementation: logical CQRS on one database

### 6.1 The write model (domain)

The write model protects **invariants**. It's behavior-rich and not a bag of setters.

```csharp
// Domain/Reservation.cs
namespace Hotel.Api.Domain;

public sealed class Reservation
{
    public Guid Id { get; private set; }
    public Guid RoomId { get; private set; }
    public string GuestEmail { get; private set; } = default!;
    public DateOnly CheckIn { get; private set; }
    public DateOnly CheckOut { get; private set; }
    public ReservationStatus Status { get; private set; }
    public uint Version { get; private set; } // optimistic concurrency token

    private Reservation() { } // EF Core

    public static Reservation Book(Guid roomId, string guestEmail, DateOnly checkIn, DateOnly checkOut, DateOnly today)
    {
        // Domain invariants: always true, regardless of who calls.
        if (checkIn < today)
            throw new DomainException("Cannot book in the past.");
        if (checkOut <= checkIn)
            throw new DomainException("Check-out must be after check-in.");

        return new Reservation
        {
            Id = Guid.CreateVersion7(),
            RoomId = roomId,
            GuestEmail = guestEmail,
            CheckIn = checkIn,
            CheckOut = checkOut,
            Status = ReservationStatus.Confirmed
        };
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new DomainException("Reservation already cancelled.");
        Status = ReservationStatus.Cancelled;
    }
}

public enum ReservationStatus { Confirmed, Cancelled }

public sealed class DomainException(string message) : Exception(message);
```

### 6.2 Two DbContexts, one database

Even with a single database, give the read side its own context. **No tracking, no domain entities, only projections.** This makes the separation enforceable and lets you point the read side at a replica later without touching handlers.

```csharp
// Infrastructure/WriteDbContext.cs
public sealed class WriteDbContext(DbContextOptions<WriteDbContext> options) : DbContext(options)
{
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Reservation>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.GuestEmail).HasMaxLength(256);
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.Version).IsRowVersion(); // maps to xmin on PostgreSQL (Npgsql)
        });
    }
}

// Infrastructure/ReadDbContext.cs
public sealed class ReadDbContext : DbContext
{
    public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options)
        => ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

    // Phase 1: the read side maps the same table, read-only.
    public IQueryable<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder b)
        => b.Entity<Reservation>().ToTable("Reservations").Property(x => x.Status).HasConversion<string>();

    public override int SaveChanges() => throw new InvalidOperationException("Read context is read-only.");
    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        => throw new InvalidOperationException("Read context is read-only.");
}
```

> **Tip:** In Phase 1 the read context still sees the `Reservation` entity type, but query handlers must **only** `Select` into DTOs. Add an architecture test (for example with NetArchTest) that fails if a query handler returns a domain type.

### 6.3 Command, validator, handler

```csharp
// Features/Reservations/BookRoom/BookRoomCommand.cs
using Mediator;

public sealed record BookRoomCommand(
    Guid RoomId,
    string GuestEmail,
    DateOnly CheckIn,
    DateOnly CheckOut) : ICommand<Guid>;   // returns the new reservation id, not the read model
```

```csharp
// Features/Reservations/BookRoom/BookRoomValidator.cs
using FluentValidation;

public sealed class BookRoomValidator : AbstractValidator<BookRoomCommand>
{
    public BookRoomValidator(TimeProvider clock)
    {
        RuleFor(x => x.RoomId).NotEmpty();

        RuleFor(x => x.GuestEmail)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.CheckIn)
            .GreaterThanOrEqualTo(_ => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            .WithMessage("Check-in cannot be in the past.");

        RuleFor(x => x.CheckOut)
            .GreaterThan(x => x.CheckIn)
            .WithMessage("Check-out must be after check-in.");

        RuleFor(x => x)
            .Must(x => x.CheckOut.DayNumber - x.CheckIn.DayNumber <= 30)
            .WithName("Stay")
            .WithMessage("A stay cannot exceed 30 nights.");
    }
}
```

```csharp
// Features/Reservations/BookRoom/BookRoomHandler.cs
using Mediator;
using Microsoft.EntityFrameworkCore;

public sealed class BookRoomHandler(WriteDbContext db, TimeProvider clock)
    : ICommandHandler<BookRoomCommand, Guid>
{
    public async ValueTask<Guid> Handle(BookRoomCommand cmd, CancellationToken ct)
    {
        // Business rule that needs state: lives in the handler or domain, NOT in the validator.
        var overlaps = await db.Reservations.AnyAsync(r =>
            r.RoomId == cmd.RoomId &&
            r.Status == ReservationStatus.Confirmed &&
            r.CheckIn < cmd.CheckOut && cmd.CheckIn < r.CheckOut, ct);

        if (overlaps)
            throw new DomainException("Room is not available for those dates.");

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var reservation = Reservation.Book(cmd.RoomId, cmd.GuestEmail, cmd.CheckIn, cmd.CheckOut, today);

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(ct);

        return reservation.Id;
    }
}
```

> **Note:** The overlap check above has a race under concurrency. In production, back it with a database constraint. PostgreSQL's `EXCLUDE USING gist (room_id WITH =, daterange(check_in, check_out) WITH &&)` makes double-booking impossible, and you translate the constraint violation into a `DomainException`.

### 6.4 Query, DTO, handler

```csharp
// Features/Reservations/GetReservation/ReservationDto.cs
public sealed record ReservationDto(
    Guid Id, Guid RoomId, string GuestEmail,
    DateOnly CheckIn, DateOnly CheckOut, int Nights, string Status);

// Features/Reservations/GetReservation/GetReservationQuery.cs
using Mediator;
public sealed record GetReservationQuery(Guid Id) : IQuery<ReservationDto?>;

// Features/Reservations/GetReservation/GetReservationHandler.cs
using Mediator;
using Microsoft.EntityFrameworkCore;

public sealed class GetReservationHandler(ReadDbContext db)
    : IQueryHandler<GetReservationQuery, ReservationDto?>
{
    public async ValueTask<ReservationDto?> Handle(GetReservationQuery q, CancellationToken ct) =>
        await db.Reservations
            .Where(r => r.Id == q.Id)
            .Select(r => new ReservationDto(
                r.Id, r.RoomId, r.GuestEmail, r.CheckIn, r.CheckOut,
                r.CheckOut.DayNumber - r.CheckIn.DayNumber,
                r.Status.ToString()))
            .FirstOrDefaultAsync(ct);
}
```

> **Tip:** If EF Core can't translate a computed field (such as `DayNumber`) for your provider, compute it after materializing, or switch the read side to **Dapper with hand-written SQL**. That's a perfectly valid choice for the read side, and CQRS makes it a local decision.

### 6.5 The validation pipeline behavior

This is the core of the FluentValidation integration. **Every** message that has validators gets validated **before** its handler runs. Messages with no validators pass straight through.

```csharp
// Infrastructure/Behaviors/ValidationBehavior.cs
using FluentValidation;
using Mediator;

public sealed class ValidationBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next(message, cancellationToken);

        var context = new ValidationContext<TMessage>(message);

        var results = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next(message, cancellationToken);
    }
}
```

A logging behavior shows how behaviors are ordered:

```csharp
// Infrastructure/Behaviors/LoggingBehavior.cs
using System.Diagnostics;
using Mediator;

public sealed class LoggingBehavior<TMessage, TResponse>(ILogger<LoggingBehavior<TMessage, TResponse>> log)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken ct)
    {
        var name = typeof(TMessage).Name;
        var sw = Stopwatch.StartNew();
        try
        {
            return await next(message, ct);
        }
        finally
        {
            log.LogInformation("{Message} handled in {Elapsed} ms", name, sw.ElapsedMilliseconds);
        }
    }
}
```

### 6.6 Turning validation failures into HTTP 400 (ProblemDetails)

Use .NET's `IExceptionHandler` so the endpoints stay clean:

```csharp
// Infrastructure/ValidationExceptionHandler.cs
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

public sealed class ValidationExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        ProblemDetails? pd = ex switch
        {
            ValidationException ve => new HttpValidationProblemDetails(
                ve.Errors
                  .GroupBy(e => e.PropertyName)
                  .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed"
            },
            DomainException de => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Business rule violated",
                Detail = de.Message
            },
            _ => null
        };

        if (pd is null) return false; // let the default handler produce a 500

        http.Response.StatusCode = pd.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = pd,
            Exception = ex
        });
    }
}
```

> **Exceptions vs. Result types:** Throwing `ValidationException` is simple and idiomatic with FluentValidation. If you prefer *no exceptions for expected failures*, make your responses a `Result<T>` (hand-rolled, or a library such as ErrorOr) and have the behavior return a failed result instead of throwing. Choose **one** convention for the whole codebase.

### 6.7 Minimal API endpoints

Endpoints are thin. They translate HTTP into a message and a result back into HTTP. **No business logic lives here.**

```csharp
// Features/Reservations/ReservationEndpoints.cs
using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;

public static class ReservationEndpoints
{
    public static IEndpointRouteBuilder MapReservations(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reservations").WithTags("Reservations");

        // COMMAND
        group.MapPost("/", async Task<Created<object>> (BookRoomCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var id = await mediator.Send(cmd, ct);
            return TypedResults.Created($"/reservations/{id}", (object)new { id });
        })
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

        // COMMAND (no payload)
        group.MapPost("/{id:guid}/cancel", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new CancelReservationCommand(id), ct);
            return TypedResults.NoContent();
        });

        // QUERY
        group.MapGet("/{id:guid}", async Task<Results<Ok<ReservationDto>, NotFound>> (
            Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var dto = await mediator.Send(new GetReservationQuery(id), ct);
            return dto is null ? TypedResults.NotFound() : TypedResults.Ok(dto);
        });

        return app;
    }
}
```

> **Tip:** `POST /reservations/{id}/cancel` is deliberate. Task-based endpoints mirror task-based commands, as the reference recommends. Avoid a generic `PUT /reservations/{id}` that accepts any field.

### 6.8 Wiring it all together: `Program.cs`

```csharp
using FluentValidation;
using Mediator;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var writeCs = builder.Configuration.GetConnectionString("Write")!;
var readCs  = builder.Configuration.GetConnectionString("Read") ?? writeCs; // Phase 1: same DB

builder.Services.AddDbContext<WriteDbContext>(o => o.UseNpgsql(writeCs));
builder.Services.AddDbContext<ReadDbContext>(o => o.UseNpgsql(readCs));

builder.Services.AddSingleton(TimeProvider.System);

// FluentValidation: registers every AbstractValidator<T> in this assembly (scoped by default)
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Mediator (source generated). Order of PipelineBehaviors = order of execution (outermost first).
builder.Services.AddMediator((MediatorOptions options) =>
{
    // Scoped, because handlers depend on scoped DbContexts and validators.
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors =
    [
        typeof(LoggingBehavior<,>),
        typeof(ValidationBehavior<,>),
    ];
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddHealthChecks().AddDbContextCheck<WriteDbContext>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.MapOpenApi();
app.MapHealthChecks("/health");
app.MapReservations();

app.Run();

public partial class Program; // for WebApplicationFactory in integration tests
```

The request flow for `POST /reservations`:

```mermaid
sequenceDiagram
    participant C as Client
    participant E as Minimal API endpoint
    participant L as LoggingBehavior
    participant V as ValidationBehavior
    participant H as BookRoomHandler
    participant DB as PostgreSQL

    C->>E: POST /reservations {json}
    E->>L: mediator.Send(BookRoomCommand)
    L->>V: next()
    V->>V: Run BookRoomValidator
    alt invalid
        V-->>E: throw ValidationException
        E-->>C: 400 ValidationProblemDetails
    else valid
        V->>H: next()
        H->>DB: overlap check + INSERT
        H-->>E: reservationId
        E-->>C: 201 Created
    end
```

### 6.9 Testing

Because handlers and validators are plain classes, most tests need no HTTP:

```csharp
public class BookRoomValidatorTests
{
    private readonly BookRoomValidator _sut =
        new(new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 0, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void Rejects_checkout_before_checkin()
    {
        var cmd = new BookRoomCommand(Guid.NewGuid(), "a@b.com",
            new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 19));

        var result = _sut.TestValidate(cmd);  // FluentValidation.TestHelper

        result.ShouldHaveValidationErrorFor(x => x.CheckOut);
    }
}
```

Use `WebApplicationFactory<Program>` with **Testcontainers** (a PostgreSQL container) for end-to-end tests of endpoint, pipeline, handler and database. That fits the containerized workflow, and you avoid SQLite or in-memory providers that behave differently from production.

## 7. Validation strategy: where each rule lives

A common CQRS mistake is putting **every** rule in FluentValidation. Use three layers:

| Layer | Purpose | Examples | Tool |
|---|---|---|---|
| **1. Input / shape** | Is the request well-formed? Stateless, cheap, runs first. | Required fields, formats, lengths, ranges, cross-field (`CheckOut > CheckIn`) | **FluentValidation** in the pipeline |
| **2. Business rules needing state** | Is this allowed *given current data*? | Room availability, guest not blacklisted, reservation belongs to caller | **Command handler** (or a domain service) |
| **3. Invariants** | Must *always* hold, whoever calls | Cannot cancel twice, cannot book in the past | **Domain model** + **DB constraints** |

Guidelines:

- **Keep validators free of I/O when you can.** FluentValidation supports `MustAsync` with DB lookups, but that hides queries in validation, makes ordering subtle, and doesn't protect against races. Lightweight existence checks such as "room id exists" are acceptable. Availability is not.
- **Duplicate deliberately.** `CheckOut > CheckIn` appears in both the validator (for a friendly 400 with a field name) and the domain (for a guarantee). That's intentional, not a smell.
- **Validate queries too, when they take input.** Paging limits and search filters get validators, and the same pipeline behavior handles them.
- **Validate on the client as well.** In Angular, mirror the layer 1 rules with Reactive Forms validators for a fast UX, but never trust the client.

## 8. Phase 2: separate read models with an outbox

**Move here only when Phase 1's read side hurts.** Typical signs are expensive joins and aggregations on hot screens, read traffic that dwarfs writes, or a need for a different store such as a search index, a document database, or a Redis cache.

### 8.1 What changes

```mermaid
flowchart LR
    H["Command handler"] -->|"one transaction"| W[("Write tables")]
    H -->|"same transaction"| O[("outbox_messages")]
    P["Projector<br/>(BackgroundService or worker container)"] -->|"poll / LISTEN"| O
    P -->|"idempotent upsert"| R[("Read model<br/>reservation_summaries<br/>or another store")]
    Q["Query handler"] --> R
```

The reference highlights two non-negotiables here:

1. **Atomicity of state + event.** Use the **Transactional Outbox**, so state and its event are saved together or not at all. Never "save, then publish to the broker" as two steps.
2. **Idempotent consumers.** Delivery is *at least once*, so a projector must tolerate duplicates.

### 8.2 Outbox sketch

```csharp
public sealed class OutboxMessage
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string Type { get; init; }
    public required string Payload { get; init; }  // JSON
    public DateTimeOffset OccurredAt { get; init; }
    public DateTimeOffset? ProcessedAt { get; set; }
}

public sealed record ReservationBooked(Guid ReservationId, Guid RoomId, string GuestEmail,
                                       DateOnly CheckIn, DateOnly CheckOut);

// In BookRoomHandler, before SaveChangesAsync:
db.Outbox.Add(new OutboxMessage
{
    Type = nameof(ReservationBooked),
    Payload = JsonSerializer.Serialize(new ReservationBooked(
        reservation.Id, reservation.RoomId, reservation.GuestEmail,
        reservation.CheckIn, reservation.CheckOut)),
    OccurredAt = clock.GetUtcNow()
});
await db.SaveChangesAsync(ct); // reservation + outbox row commit together
```

```csharp
public sealed class ReservationProjector(IServiceScopeFactory scopes, ILogger<ReservationProjector> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<WriteDbContext>();

            // FOR UPDATE SKIP LOCKED lets several replicas share the work safely.
            var batch = await db.Outbox
                .FromSql($"""
                    SELECT * FROM outbox_messages
                    WHERE processed_at IS NULL
                    ORDER BY occurred_at
                    LIMIT 50
                    FOR UPDATE SKIP LOCKED
                    """)
                .ToListAsync(stoppingToken);

            foreach (var msg in batch)
            {
                // Idempotent: INSERT ... ON CONFLICT (reservation_id) DO UPDATE
                await ProjectAsync(db, msg, stoppingToken);
                msg.ProcessedAt = DateTimeOffset.UtcNow;
            }

            await db.SaveChangesAsync(stoppingToken);
        }
    }

    // ProjectAsync: deserialize by Type and upsert into reservation_summaries (omitted for brevity)
}
```

> **Note:** The `FOR UPDATE` row locks only hold inside a transaction. Wrap the batch in `db.Database.BeginTransactionAsync()` in real code.

> **Build vs. buy:** The sketch shows the mechanics. In production, consider an MIT-licensed library that already handles retries, ordering, and cleanup, such as **Wolverine** (built-in EF Core outbox), MassTransit's outbox (check its current license, since MassTransit v9 also moved to a commercial model), or DotNetCore.CAP.

### 8.3 Living with eventual consistency

- **Read-your-writes:** after a command, return the id and let the UI navigate to a page that tolerates a short delay, or have the command handler return the minimal data the UI needs immediately.
- **Version stamps:** include the aggregate `Version` in read DTOs and send it back on the next command (`If-Match` / ETag), so stale-data conflicts are detected rather than silently overwritten.
- **Rebuildable views:** design projections so you can truncate a read table and replay the outbox or history. That's your schema migration strategy for read models.

## 9. Phase 3: event sourcing (only if needed)

Here, the **event store becomes the write model and the single source of truth**. Aggregates are rebuilt by replaying their events, and read models are projections, which is exactly the "materialized views from events" model in the reference.

**Reasons to adopt:** regulatory audit of *every* state change, temporal queries ("what did this look like last Tuesday?"), or domains where events are the natural language (finance, logistics).

**Costs the reference warns about:** significant design complexity, eventual consistency everywhere, event versioning and upcasting, and the need for **snapshots** for long-lived aggregates.

**Tooling in .NET:** [Marten](https://martendb.io/) (MIT, PostgreSQL-based, so it fits the Phase 1–2 database) or EventStoreDB/KurrentDB. Your commands, validators, pipeline behaviors and endpoints **don't change**. Only the inside of the command handlers and the projector changes. That's the payoff of keeping Phase 1 clean.

## 10. Container concerns

| Concern | Recommendation |
|---|---|
| **Base image** | Multi-stage build: `mcr.microsoft.com/dotnet/sdk:10.0` to build, then `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled` to run (distroless, non-root by default). The source-generated mediator has no reflection, which keeps **trimming / Native AOT** open if you need faster cold starts. |
| **Configuration** | Pass connection strings by environment: `ConnectionStrings__Write`, `ConnectionStrings__Read`. In Phase 1 they point at the same server. In Phase 2 `Read` can point at a replica or another store **without code changes**. |
| **Migrations** | Don't run `Database.Migrate()` at app startup when you scale to multiple replicas. Run migrations as a one-off job or init container (an EF Core migration bundle, `dotnet ef migrations bundle`). |
| **Projector placement** | Start as a `BackgroundService` inside the API. Split it into its own **worker container** when it needs independent scaling or deployment. `FOR UPDATE SKIP LOCKED` lets several replicas run safely. |
| **Scaling** | CQRS lets you scale the read path (API replicas plus read replicas or caches) separately from the write path, which the reference ties to the Well-Architected *Performance Efficiency* pillar. |
| **Health checks** | `/health` for liveness, plus a readiness check that includes the database and, in Phase 2, **outbox lag** (age of the oldest unprocessed message). |
| **Observability** | Put OpenTelemetry tracing in the `LoggingBehavior`, or use Mediator's built-in telemetry options, so each command and query becomes a span. |
| **Local dev** | Use `docker compose`, or **.NET Aspire** for a dashboard and service discovery. |

A minimal `docker-compose.yml` for Phase 1:

```yaml
services:
  db:
    image: postgres:17
    environment:
      POSTGRES_USER: hotel
      POSTGRES_PASSWORD: hotel
      POSTGRES_DB: hotel
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U hotel"]
      interval: 5s
      retries: 10
    volumes: [ "pgdata:/var/lib/postgresql/data" ]

  migrate:
    build: { context: ., target: migrations }   # runs the EF migration bundle, then exits
    environment:
      ConnectionStrings__Write: "Host=db;Database=hotel;Username=hotel;Password=hotel"
    depends_on: { db: { condition: service_healthy } }

  api:
    build: { context: ., target: final }
    ports: [ "8080:8080" ]
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ConnectionStrings__Write: "Host=db;Database=hotel;Username=hotel;Password=hotel"
      # Phase 2: ConnectionStrings__Read: "Host=db-replica;..."
    depends_on:
      migrate: { condition: service_completed_successfully }

volumes:
  pgdata:
```

> **Warning:** Credentials are inline only for local development. Use Docker/Kubernetes secrets or a vault elsewhere.

## 11. When not to use CQRS

From the reference, and from experience:

- **The domain is simple CRUD.** An admin screen over a lookup table doesn't need commands and handlers. A plain minimal API with EF Core is fine, and you can mix both styles in one app.
- **The team is new to the domain.** CQRS works best with *task-based* operations. If you can't name the tasks yet, you'll end up with `UpdateXCommand` everywhere, which is CRUD with extra steps.
- **You're adding a mediator "because everyone does".** If you have no cross-cutting behaviors, calling handler classes directly is CQRS too.

CQRS fits best in **collaborative domains** where many users change the same data, in **task-based UIs**, in systems where **reads far outnumber writes**, and where **separate teams** own the write logic and the read/UI side.

## 12. Architecture decision checklist

Before you merge a new feature, check:

- [ ] The command name is a **business verb** (`BookRoom`, not `UpdateReservation`).
- [ ] The command returns an id or a minimal result, **not** a read DTO.
- [ ] A validator exists for every command that takes user input. It has no hidden heavy I/O.
- [ ] State-dependent rules live in the handler or domain. Invariants are in the domain and backed by DB constraints.
- [ ] The query handler uses `ReadDbContext` (no tracking) and **projects to a DTO**. It never returns a domain entity.
- [ ] The endpoint is thin: it maps HTTP to a message and a result to HTTP.
- [ ] *(Phase 2)* State and outbox are written in the **same transaction**, and the projector is **idempotent**.
- [ ] Tests: validator unit tests, plus at least one Testcontainers integration test per endpoint.

## 13. References

- Microsoft: [CQRS pattern, Azure Architecture Center](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- Microsoft: [Transactional Outbox pattern](https://learn.microsoft.com/en-us/azure/architecture/databases/guide/transactional-outbox-cosmos)
- Microsoft: [Event Sourcing pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/event-sourcing)
- [martinothamar/Mediator on GitHub](https://github.com/martinothamar/Mediator) (MIT) · [NuGet: Mediator.SourceGenerator](https://www.nuget.org/packages/Mediator.SourceGenerator)
- [FluentValidation docs](https://docs.fluentvalidation.net/) · [NuGet: FluentValidation 12.x](https://www.nuget.org/packages/FluentValidation)
- Jimmy Bogard: [AutoMapper and MediatR commercial editions launch](https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/)
- [Wolverine](https://wolverinefx.net/) · [Marten](https://martendb.io/)
