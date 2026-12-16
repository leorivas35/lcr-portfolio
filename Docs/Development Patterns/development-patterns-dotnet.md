# Enterprise (PoEAA) and Gang of Four Design Patterns in Modern .NET

> Reference for **every pattern in Martin Fowler's *Patterns of Enterprise Application Architecture* (PoEAA, 2002)**, plus the **18 most common Gang of Four (GoF) design patterns** (section 11, including Decorator), mapped to how you build the same thing today in ASP.NET Core and EF Core. Running example: the **ERP Inventory API** used in [dotnet-backend.md](dotnet-backend.md) and [spa-angular-erp.md](spa-angular-erp.md).

> Stack used in this guide: **.NET 10 (LTS) / C# 14 / ASP.NET Core 10** minimal APIs, **EF Core 10**, **SQL Server 2022**, Dapper where raw SQL is the point of the pattern. .NET 11 (STS, November 2026) is also out; nothing below depends on a version-specific API that changed in it. Versions current as of December 2026.

> DI lifetimes, scopes, `IHttpClientFactory` and the Options pattern are covered in depth in [dotnet-backend.md, section 1](dotnet-backend.md#1-dependency-injection-and-service-scopes). This file links there instead of repeating it.

## Table of contents

- [0. How to read this guide](#0-how-to-read-this-guide)
   - [0.1 Overview](#01-overview)
   - [0.2 Key concepts: where each group lives in an ASP.NET Core app](#02-key-concepts-where-each-group-lives-in-an-aspnet-core-app)
   - [0.3 When to use this file](#03-when-to-use-this-file)
   - [0.4 Practical example: conventions and shared code](#04-practical-example-conventions-and-shared-code)
   - [0.5 Common pitfalls](#05-common-pitfalls)
   - [0.6 Quick checklist](#06-quick-checklist)
- [1. Domain logic patterns](#1-domain-logic-patterns)
   - [1.1 Transaction Script](#11-transaction-script)
   - [1.2 Domain Model](#12-domain-model)
   - [1.3 Table Module](#13-table-module)
   - [1.4 Service Layer](#14-service-layer)
   - [1.5 Checklist: domain logic](#15-checklist-domain-logic)
- [2. Data source architectural patterns](#2-data-source-architectural-patterns)
   - [2.1 Table Data Gateway](#21-table-data-gateway)
   - [2.2 Row Data Gateway](#22-row-data-gateway)
   - [2.3 Active Record](#23-active-record)
   - [2.4 Data Mapper](#24-data-mapper)
   - [2.5 Checklist: data source](#25-checklist-data-source)
- [3. Object-relational behavioral patterns](#3-object-relational-behavioral-patterns)
   - [3.1 Unit of Work](#31-unit-of-work)
   - [3.2 Identity Map](#32-identity-map)
   - [3.3 Lazy Load](#33-lazy-load)
   - [3.4 Checklist: behavioral](#34-checklist-behavioral)
- [4. Object-relational structural patterns](#4-object-relational-structural-patterns)
   - [4.1 Identity Field](#41-identity-field)
   - [4.2 Foreign Key Mapping](#42-foreign-key-mapping)
   - [4.3 Association Table Mapping](#43-association-table-mapping)
   - [4.4 Dependent Mapping](#44-dependent-mapping)
   - [4.5 Embedded Value](#45-embedded-value)
   - [4.6 Serialized LOB](#46-serialized-lob)
   - [4.7 Single Table Inheritance](#47-single-table-inheritance)
   - [4.8 Class Table Inheritance](#48-class-table-inheritance)
   - [4.9 Concrete Table Inheritance](#49-concrete-table-inheritance)
   - [4.10 Inheritance Mappers](#410-inheritance-mappers)
   - [4.11 Checklist: structural](#411-checklist-structural)
- [5. Object-relational metadata mapping patterns](#5-object-relational-metadata-mapping-patterns)
   - [5.1 Metadata Mapping](#51-metadata-mapping)
   - [5.2 Query Object](#52-query-object)
   - [5.3 Repository](#53-repository)
   - [5.4 Checklist: metadata mapping](#54-checklist-metadata-mapping)
- [6. Web presentation patterns](#6-web-presentation-patterns)
   - [6.1 Model View Controller](#61-model-view-controller)
   - [6.2 Page Controller](#62-page-controller)
   - [6.3 Front Controller](#63-front-controller)
   - [6.4 Template View](#64-template-view)
   - [6.5 Transform View](#65-transform-view)
   - [6.6 Two Step View](#66-two-step-view)
   - [6.7 Application Controller](#67-application-controller)
   - [6.8 Checklist: web presentation](#68-checklist-web-presentation)
- [7. Distribution patterns](#7-distribution-patterns)
   - [7.1 Remote Facade](#71-remote-facade)
   - [7.2 Data Transfer Object](#72-data-transfer-object)
   - [7.3 Checklist: distribution](#73-checklist-distribution)
- [8. Offline concurrency patterns](#8-offline-concurrency-patterns)
   - [8.1 Optimistic Offline Lock](#81-optimistic-offline-lock)
   - [8.2 Pessimistic Offline Lock](#82-pessimistic-offline-lock)
   - [8.3 Coarse-Grained Lock](#83-coarse-grained-lock)
   - [8.4 Implicit Lock](#84-implicit-lock)
   - [8.5 Checklist: offline concurrency](#85-checklist-offline-concurrency)
- [9. Session state patterns](#9-session-state-patterns)
   - [9.1 Client Session State](#91-client-session-state)
   - [9.2 Server Session State](#92-server-session-state)
   - [9.3 Database Session State](#93-database-session-state)
   - [9.4 Checklist: session state](#94-checklist-session-state)
- [10. Base patterns](#10-base-patterns)
   - [10.1 Gateway](#101-gateway)
   - [10.2 Mapper](#102-mapper)
   - [10.3 Layer Supertype](#103-layer-supertype)
   - [10.4 Separated Interface](#104-separated-interface)
   - [10.5 Registry](#105-registry)
   - [10.6 Value Object](#106-value-object)
   - [10.7 Money](#107-money)
   - [10.8 Special Case](#108-special-case)
   - [10.9 Plugin](#109-plugin)
   - [10.10 Service Stub](#1010-service-stub)
   - [10.11 Record Set](#1011-record-set)
   - [10.12 Checklist: base patterns](#1012-checklist-base-patterns)
- [11. Gang of Four (GoF) design patterns](#11-gang-of-four-gof-design-patterns)
   - [11.1 Overview](#111-overview)
   - [11.2 Singleton](#112-singleton)
   - [11.3 Factory Method](#113-factory-method)
   - [11.4 Abstract Factory](#114-abstract-factory)
   - [11.5 Builder](#115-builder)
   - [11.6 Prototype](#116-prototype)
   - [11.7 Adapter](#117-adapter)
   - [11.8 Decorator](#118-decorator)
   - [11.9 Facade](#119-facade)
   - [11.10 Proxy](#1110-proxy)
   - [11.11 Composite](#1111-composite)
   - [11.12 Strategy](#1112-strategy)
   - [11.13 Observer](#1113-observer)
   - [11.14 Command](#1114-command)
   - [11.15 Template Method](#1115-template-method)
   - [11.16 Iterator](#1116-iterator)
   - [11.17 State](#1117-state)
   - [11.18 Chain of Responsibility](#1118-chain-of-responsibility)
   - [11.19 Mediator](#1119-mediator)
   - [11.20 Checklist: GoF patterns](#1120-checklist-gof-patterns)
- [12. Quick-reference summary table](#12-quick-reference-summary-table)
- [13. Putting it together: recommended defaults for the ERP API](#13-putting-it-together-recommended-defaults-for-the-erp-api)
- [Appendix A: Composition root (Program.cs)](#appendix-a-composition-root-programcs)
- [References](#references)

---

## 0. How to read this guide

### 0.1 Overview

PoEAA is a catalog of 51 patterns for the parts of business software that every team rebuilds: organizing domain logic, talking to a relational database, handling web requests, moving data between processes, dealing with concurrent edits, and keeping session state. Most of them are now **built into the framework** you use every day. `DbContext` is a Unit of Work and an Identity Map, EF Core *is* a Data Mapper, the ASP.NET Core routing pipeline is a Front Controller, and Razor layouts are a Two Step View.

That changes the practical question. It is rarely "how do I implement this pattern?" and usually:

1. **Recognize it** in the framework, so you know what the framework is doing for you (and what it costs).
2. **Decide whether to add another layer** on top (for example, a Repository over `DbSet<T>`), which is often a mistake.
3. **Implement the few that are still yours to write**: Domain Model, Service Layer, Value Object, Money, Special Case, Gateway, Optimistic/Pessimistic Offline Lock, Decorator.

[↑ Back to Table of Contents](#table-of-contents)

### 0.2 Key concepts: where each group lives in an ASP.NET Core app

```text
 HTTP request
     │
     ▼
 ┌───────────────────────────────────────────────────────────────┐
 │ Web presentation   Front Controller (routing + middleware),   │  §6
 │                    Page Controller / MVC, Template View,      │
 │                    Two Step View, Application Controller      │
 ├───────────────────────────────────────────────────────────────┤
 │ Distribution       Remote Facade (coarse endpoints), DTO      │  §7
 │ Session state      cookies/JWT, ISession, draft tables        │  §9
 ├───────────────────────────────────────────────────────────────┤
 │ Domain logic       Service Layer → Domain Model               │  §1
 │                    (or Transaction Script / Table Module)     │
 ├───────────────────────────────────────────────────────────────┤
 │ Data source        EF Core = Data Mapper + Unit of Work +     │  §2–5
 │                    Identity Map + Lazy Load + Metadata Map;   │
 │                    Repository, Query Object; Dapper gateways  │
 │ Concurrency        rowversion, lock table, interceptors       │  §8
 └───────────────────────────────────────────────────────────────┘
     │
     ▼
 SQL Server 2022            Base patterns (§10) and GoF patterns (§11) appear in every layer.
```

[↑ Back to Table of Contents](#table-of-contents)

### 0.3 When to use this file

- **Designing a new feature**: check the "Use when / Avoid when" lines of the 2 or 3 candidate patterns before writing code.
- **Reviewing code**: the quick-reference table in [section 12](#12-quick-reference-summary-table) lets you name what you see ("this is a Transaction Script that is growing into a Domain Model").
- **Interview prep**: every pattern has a one-line intent and its .NET equivalent.

[↑ Back to Table of Contents](#table-of-contents)

### 0.4 Practical example: conventions and shared code

Each pattern uses the same layout:

| Label | Meaning |
|---|---|
| **Overview** | Fowler's intent in one or two sentences |
| **.NET equivalent** | What already implements it in .NET (the "key concept" to remember) |
| **Use when / Avoid when** | Objective criteria |
| **Example** | Modern C#: primary constructors, records, `required`, nullable reference types, async with `CancellationToken`, `TypedResults`, DI |
| **Pitfalls** | What goes wrong in real code |

Each category ends with a short **checklist**. Every C# block starts with a comment that gives its file path, uses a file-scoped namespace, and compiles together with the global usings and shared model below.

```csharp
// GlobalUsings.cs
global using Erp.Shared;
global using Microsoft.AspNetCore.Http.HttpResults;
global using Microsoft.EntityFrameworkCore;
```

```csharp
// Shared/ErpDb.cs: the Inventory API model reused by many examples
namespace Erp.Shared;

public class Product
{
    public Guid Id { get; set; }                       // EF Core generates a sequential GUID on Add()
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[] RowVersion { get; set; } = [];       // SQL Server rowversion (section 8.1)
}

public class StockMovement
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }                  // + receipt, - issue
    public required string Reason { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}

public class ErpDb(DbContextOptions<ErpDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e =>
        {
            e.HasIndex(p => p.Sku).IsUnique();
            e.Property(p => p.Sku).HasMaxLength(32);
            e.Property(p => p.Name).HasMaxLength(200);
            e.Property(p => p.UnitPrice).HasPrecision(18, 2);
            e.Property(p => p.RowVersion).IsRowVersion();
        });
        b.Entity<StockMovement>(e =>
        {
            e.Property(m => m.Reason).HasMaxLength(100);
            e.HasIndex(m => new { m.ProductId, m.OccurredAt });
        });
    }
}
```

```csharp
// Shared/Connections.cs: used by the Dapper-based examples (sections 2 and 10)
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace Erp.Shared;

public interface IDbConnectionFactory
{
    Task<DbConnection> OpenAsync(CancellationToken ct);
}

public sealed class SqlConnectionFactory(IConfiguration config) : IDbConnectionFactory
{
    public async Task<DbConnection> OpenAsync(CancellationToken ct)
    {
        var connection = new SqlConnection(config.GetConnectionString("Erp"));
        await connection.OpenAsync(ct);
        return connection;
    }
}
```

All registrations are collected in [Appendix A](#appendix-a-composition-root-programcs).

**NuGet packages used:** `Microsoft.EntityFrameworkCore.SqlServer` 10, `Microsoft.EntityFrameworkCore.Proxies` 10 (3.3 only), `Dapper` 2.1, `Scrutor` 7.0, `Microsoft.Extensions.Caching.Hybrid`, `Microsoft.Extensions.Http.Resilience`, `Microsoft.AspNetCore.Authentication.JwtBearer` 10. Test project: `xunit`, `Microsoft.AspNetCore.Mvc.Testing` 10, `Microsoft.Extensions.TimeProvider.Testing`.

> **Verified:** every C# block, Razor view and Razor component in this file (PoEAA and GoF sections) was compiled together as one project with **.NET SDK 10.0.116**. In a separate xUnit project, all 20 `DbContext` models generated their SQL Server create scripts, the key LINQ queries were translated to SQL (for example the JSON query in 4.6 becomes `JSON_VALUE`), the host booted with `ValidateOnBuild` and every registration in Appendix A, the tests in 10.10 and 11.8.4.2 passed, and the GoF examples were checked (FIFO and average valuation, BOM explosion, approval chain, state transitions, CSV import): 33 of 33 checks passed. Nothing was run against a real SQL Server or supplier API.

[↑ Back to Table of Contents](#table-of-contents)

### 0.5 Common pitfalls

- **Pattern-shopping.** PoEAA patterns are answers to specific forces (complexity of rules, number of tables, latency between processes). Adding Repository + Unit of Work + Service Layer + DTO + Mapper to a 5-endpoint CRUD API costs more than it saves.
- **Re-implementing what EF Core already is.** A generic `IRepository<T>` + `IUnitOfWork` over `DbContext` hides `Include`, projections, `AsNoTracking`, `ExecuteUpdate` and transactions behind a weaker API.
- **Reading 2002 code samples literally.** Fowler's examples are Java/C# 1.0 with hand-written SQL and `DataSet`s. The *intent* is timeless; the implementation usually is not.

[↑ Back to Table of Contents](#table-of-contents)

### 0.6 Quick checklist

- [ ] I can name which PoEAA pattern each framework type implements (`DbContext`, `DbSet<T>`, `IQueryable<T>`, routing, Razor layout)
- [ ] I pick domain-logic style (Transaction Script / Domain Model) per feature, based on rule complexity
- [ ] I add a layer only when I can name the force that requires it

[↑ Back to Table of Contents](#table-of-contents)

---

## 1. Domain logic patterns

How to organize business rules. The choice between these is the most important design decision in a feature: it decides how the code ages.

```text
Effort to add a feature
  ▲            Transaction Script
  │           /
  │          /        Table Module
  │         /       /
  │        /      /          Domain Model
  │       /     /       ___________________
  │      /   /  ______/
  │     / /____/
  └─────────────────────────────────────────▶ Complexity of domain logic
```

[↑ Back to Table of Contents](#table-of-contents)

### 1.1 Transaction Script

**Overview.** Organize business logic as one procedure per business transaction (one request = one script that validates, reads, changes and saves).

**.NET equivalent.** A minimal API handler or a "vertical slice" handler class that talks to `DbContext` directly.

**Use when:** rules are simple (CRUD plus a few checks), the team is small, the feature is unlikely to grow. Most internal ERP admin screens fit here.
**Avoid when:** the same rule (for example "available = on hand − reserved") starts appearing in several scripts. That duplication is the signal to move to a Domain Model.

```csharp
// Patterns/DomainLogic/TransactionScript.cs
namespace Erp.Patterns.TransactionScript;

public sealed record ReceiveStockRequest(string Sku, int Quantity, string Reason);

public static class ReceiveStockEndpoint
{
    public static IEndpointRouteBuilder MapReceiveStock(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/stock/receipts", HandleAsync);
        return app;
    }

    // The whole business transaction is one procedure: validate, load, change, save.
    private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> HandleAsync(
        ReceiveStockRequest req, ErpDb db, TimeProvider clock, CancellationToken ct)
    {
        if (req.Quantity <= 0)
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["quantity"] = ["Quantity must be positive."],
            });

        var product = await db.Products.SingleOrDefaultAsync(p => p.Sku == req.Sku, ct);
        if (product is null) return TypedResults.NotFound();

        product.QuantityOnHand += req.Quantity;
        db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id,
            Quantity = req.Quantity,
            Reason = req.Reason,
            OccurredAt = clock.GetUtcNow(),
        });

        await db.SaveChangesAsync(ct);
        return TypedResults.Ok(product.QuantityOnHand);
    }
}
```

**Pitfalls.** Copy-pasted rules across scripts; 300-line handlers. Extract shared *queries* into Query Objects (section 5.2) and shared *rules* into a Domain Model before the copies diverge.

[↑ Back to Table of Contents](#table-of-contents)

### 1.2 Domain Model

**Overview.** An object model of the domain that holds both data and behavior. Invariants are enforced inside the objects, so no caller can put them in an invalid state.

**.NET equivalent.** Plain C# classes (no base class required) with private setters, constructors that validate, methods named after business operations, mapped by EF Core through backing fields and private constructors.

**Use when:** rules are rich and interrelated (reservations, allocation, pricing, credit limits), several use cases touch the same entities, and you want to unit-test rules without a database.
**Avoid when:** the feature is CRUD. A Domain Model with only getters and setters (an "anemic" model) has the cost without the benefit.

```csharp
// Patterns/DomainLogic/DomainModel.cs
namespace Erp.Patterns.DomainModel;

public sealed class InventoryItem
{
    private readonly List<StockLedgerEntry> _ledger = [];

    private InventoryItem() { }                              // used by EF Core only

    public InventoryItem(string sku, int reorderLevel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentOutOfRangeException.ThrowIfNegative(reorderLevel);
        Sku = sku;
        ReorderLevel = reorderLevel;
    }

    public Guid Id { get; private set; }
    public string Sku { get; private set; } = "";
    public int OnHand { get; private set; }
    public int Reserved { get; private set; }
    public int ReorderLevel { get; private set; }
    public IReadOnlyList<StockLedgerEntry> Ledger => _ledger;

    // Derived values: not mapped (no setter, no backing field), always consistent.
    public int Available => OnHand - Reserved;
    public bool NeedsReorder => Available <= ReorderLevel;

    public void Receive(int quantity, DateTimeOffset at)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        OnHand += quantity;
        _ledger.Add(new StockLedgerEntry(quantity, "Receipt", at));
    }

    public void Reserve(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        if (quantity > Available)
            throw new InsufficientStockException(Sku, quantity, Available);
        Reserved += quantity;
    }

    public void Ship(int quantity, DateTimeOffset at)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        if (quantity > Reserved)
            throw new InvalidOperationException("Only reserved stock can be shipped.");
        Reserved -= quantity;
        OnHand -= quantity;
        _ledger.Add(new StockLedgerEntry(-quantity, "Shipment", at));
    }
}

public sealed record StockLedgerEntry(int Quantity, string Reason, DateTimeOffset At);

public sealed class InsufficientStockException(string sku, int requested, int available)
    : Exception($"SKU {sku}: requested {requested}, available {available}.");

public class DomainModelDb(DbContextOptions<DomainModelDb> options) : DbContext(options)
{
    public DbSet<InventoryItem> Items => Set<InventoryItem>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<InventoryItem>(e =>
        {
            e.HasIndex(i => i.Sku).IsUnique();
            e.Property(i => i.Sku).HasMaxLength(32);
            // EF finds the _ledger field by convention and writes to it directly.
            e.OwnsMany(i => i.Ledger, l =>
            {
                l.ToTable("StockLedger");
                l.Property(x => x.Reason).HasMaxLength(50);
            });
        });
}
```

The rules can be unit-tested with no database at all: `new InventoryItem("BOLT-M8", 10).Reserve(5)` throws `InsufficientStockException`.

**Pitfalls.** Public setters "for EF" (EF does not need them); injecting services into entities (pass values in, as `at` above); one giant object graph. Keep aggregates small and reference other aggregates by id.

[↑ Back to Table of Contents](#table-of-contents)

### 1.3 Table Module

**Overview.** One class handles the business logic for **all rows** of a table or view. You work on sets of records, not on one object per row.

**.NET equivalent.** Historically `DataTable`/`DataSet`. Today: a class that applies set-based operations through `IQueryable<T>`, `ExecuteUpdateAsync` and `ExecuteDeleteAsync`, or through SQL.

**Use when:** logic is naturally set-based (reprice a category, deactivate dead stock, period-end valuation) and loading every row as an object would be wasteful.
**Avoid when:** you need per-entity invariants. `ExecuteUpdate` bypasses the change tracker, your domain methods and `SaveChanges` interceptors.

```csharp
// Patterns/DomainLogic/TableModule.cs
namespace Erp.Patterns.TableModule;

// One instance handles the whole Products table; every method works on a set of rows.
public sealed class ProductsModule(ErpDb db)
{
    public Task<int> RepriceAsync(string skuPrefix, decimal percent, CancellationToken ct) =>
        db.Products
          .Where(p => p.IsActive && p.Sku.StartsWith(skuPrefix))
          .ExecuteUpdateAsync(s => s.SetProperty(
              p => p.UnitPrice,
              p => Math.Round(p.UnitPrice * (1 + percent / 100m), 2)), ct);

    public Task<int> DeactivateDeadStockAsync(DateTimeOffset noMovementSince, CancellationToken ct) =>
        db.Products
          .Where(p => p.IsActive &&
                      !db.StockMovements.Any(m => m.ProductId == p.Id && m.OccurredAt >= noMovementSince))
          .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsActive, false), ct);

    public Task<decimal> StockValueAsync(CancellationToken ct) =>
        db.Products.Where(p => p.IsActive).SumAsync(p => p.UnitPrice * p.QuantityOnHand, ct);
}
```

**Pitfalls.** Mixing tracked entities and `ExecuteUpdate` in one request: entities already loaded keep their old values. Call `ExecuteUpdate` first, or reload.

[↑ Back to Table of Contents](#table-of-contents)

### 1.4 Service Layer

**Overview.** Defines the application's boundary: a set of operations (use cases) that coordinates domain objects, transactions, security and notifications. Business rules stay in the domain; the service layer only orchestrates.

**.NET equivalent.** A scoped application service (or one handler class per use case), injected into thin endpoints. Same role as CQRS command/query handlers.

**Use when:** several clients use the same operations (Angular SPA, a background worker, an import job), or one use case touches several aggregates and external systems.
**Avoid when:** it would just forward one call to the database. A Transaction Script endpoint is fine then.

```csharp
// Patterns/DomainLogic/ServiceLayer.cs
using Erp.Patterns.DomainModel;

namespace Erp.Patterns.ServiceLayer;

public sealed record ReserveStockCommand(string Sku, int Quantity, Guid SalesOrderId);
public sealed record ReservationResult(string Sku, int Reserved, int AvailableAfter);

public interface IInventoryService
{
    Task<ReservationResult> ReserveAsync(ReserveStockCommand cmd, CancellationToken ct);
}

public interface IStockAlerts
{
    Task LowStockAsync(string sku, int available, CancellationToken ct);
}

// Application boundary: loads, calls the domain, commits, notifies. No business rules here.
public sealed class InventoryService(
    DomainModelDb db, IStockAlerts alerts, ILogger<InventoryService> log) : IInventoryService
{
    public async Task<ReservationResult> ReserveAsync(ReserveStockCommand cmd, CancellationToken ct)
    {
        var item = await db.Items.SingleOrDefaultAsync(i => i.Sku == cmd.Sku, ct)
                   ?? throw new KeyNotFoundException($"SKU {cmd.Sku} not found.");

        item.Reserve(cmd.Quantity);                 // the rule lives in the Domain Model
        await db.SaveChangesAsync(ct);              // one transaction per use case

        log.LogInformation("Reserved {Quantity} of {Sku} for order {OrderId}",
            cmd.Quantity, cmd.Sku, cmd.SalesOrderId);

        if (item.NeedsReorder)
            await alerts.LowStockAsync(item.Sku, item.Available, ct);

        return new ReservationResult(item.Sku, cmd.Quantity, item.Available);
    }
}

public sealed class LoggingStockAlerts(ILogger<LoggingStockAlerts> log) : IStockAlerts
{
    public Task LowStockAsync(string sku, int available, CancellationToken ct)
    {
        log.LogWarning("Low stock: {Sku} has {Available} available", sku, available);
        return Task.CompletedTask;
    }
}

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventory(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/inventory");

        // The endpoint only translates HTTP <-> use case.
        group.MapPost("/reservations", async Task<Results<Ok<ReservationResult>, NotFound, Conflict<string>>> (
            ReserveStockCommand cmd, IInventoryService inventory, CancellationToken ct) =>
        {
            try
            {
                return TypedResults.Ok(await inventory.ReserveAsync(cmd, ct));
            }
            catch (KeyNotFoundException)
            {
                return TypedResults.NotFound();
            }
            catch (InsufficientStockException ex)
            {
                return TypedResults.Conflict(ex.Message);
            }
        });

        return app;
    }
}
```

**Pitfalls.** Business rules creeping into the service (`if (item.OnHand - item.Reserved < qty)`), which turns the Domain Model anemic. Services calling other services in long chains. One `XxxService` with 40 methods: prefer one class per use case once it grows.

[↑ Back to Table of Contents](#table-of-contents)

### 1.5 Checklist: domain logic

- [ ] Each feature has a deliberate style: Transaction Script for CRUD, Domain Model for rich rules, Table Module for set-based batch work
- [ ] Invariants live in entities (private setters, validating constructors and methods), not in endpoints
- [ ] Endpoints are thin: bind, call one use case, map the result to `TypedResults`
- [ ] Domain rules are unit-tested without a database

[↑ Back to Table of Contents](#table-of-contents)

---

## 2. Data source architectural patterns

How domain logic talks to the database. In .NET the realistic choices are **EF Core (Data Mapper)** for most work and **Dapper or raw ADO.NET (gateways)** for hot paths, reports and legacy schemas.

| Pattern | Object per… | Contains domain logic? | Typical .NET tool |
|---|---|---|---|
| Table Data Gateway | table | No | Dapper / ADO.NET class |
| Row Data Gateway | row | No | Dapper-mapped class with `Insert/Update` |
| Active Record | row | **Yes** | Rare in .NET (no mainstream library) |
| Data Mapper | (mapper per type) | Domain objects are persistence-ignorant | **EF Core** |

[↑ Back to Table of Contents](#table-of-contents)

### 2.1 Table Data Gateway

**Overview.** One object that acts as a gateway to a database table: all SQL for that table lives in it, and it returns plain data.

**.NET equivalent.** A Dapper-based class per table (or per read model).

**Use when:** you want full control of SQL (reports, hot read paths, stored procedures, a legacy schema EF maps badly).
**Avoid when:** you need change tracking across many related rows. You would be rebuilding a Unit of Work.

```csharp
// Patterns/DataSource/TableDataGateway.cs
using Dapper;

namespace Erp.Patterns.TableDataGateway;

public sealed record ProductRow(Guid Id, string Sku, string Name, decimal UnitPrice, int QuantityOnHand);

// One object per TABLE. Stateless: safe as a singleton or scoped service.
public sealed class ProductGateway(IDbConnectionFactory connections)
{
    private const string Columns = "Id, Sku, Name, UnitPrice, QuantityOnHand";

    public async Task<ProductRow?> FindBySkuAsync(string sku, CancellationToken ct)
    {
        await using var cn = await connections.OpenAsync(ct);
        return await cn.QuerySingleOrDefaultAsync<ProductRow>(new CommandDefinition(
            $"SELECT {Columns} FROM Products WHERE Sku = @sku", new { sku }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ProductRow>> FindBelowReorderLevelAsync(CancellationToken ct)
    {
        await using var cn = await connections.OpenAsync(ct);
        var rows = await cn.QueryAsync<ProductRow>(new CommandDefinition(
            $"SELECT {Columns} FROM Products WHERE IsActive = 1 AND QuantityOnHand <= ReorderLevel ORDER BY Sku",
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<int> AdjustQuantityAsync(Guid id, int delta, CancellationToken ct)
    {
        await using var cn = await connections.OpenAsync(ct);
        return await cn.ExecuteAsync(new CommandDefinition(
            "UPDATE Products SET QuantityOnHand = QuantityOnHand + @delta WHERE Id = @id",
            new { id, delta }, cancellationToken: ct));
    }
}
```

**Pitfalls.** String-concatenating user input into SQL (always parameters; `{Columns}` above is a constant). Forgetting `CommandDefinition` and losing cancellation.

[↑ Back to Table of Contents](#table-of-contents)

### 2.2 Row Data Gateway

**Overview.** An object that mirrors **one row**: one field per column plus `Insert`, `Update`, `Delete`. Finders live in a separate class. No domain logic.

**.NET equivalent.** No framework type; a Dapper-mapped class. Rare in new .NET code because EF Core gives you the same thing with tracking.

**Use when:** a small tool or script against a simple table, without EF.
**Avoid when:** you are tempted to add business methods to it. At that point it has become an Active Record.

```csharp
// Patterns/DataSource/RowDataGateway.cs
using System.Data.Common;
using Dapper;

namespace Erp.Patterns.RowDataGateway;

// One instance per ROW. Fields mirror columns; persistence methods only.
public sealed class WarehouseRow
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Code { get; set; }
    public required string Name { get; set; }

    public Task InsertAsync(DbConnection cn, CancellationToken ct) =>
        cn.ExecuteAsync(new CommandDefinition(
            "INSERT INTO Warehouses (Id, Code, Name) VALUES (@Id, @Code, @Name)", this, cancellationToken: ct));

    public Task UpdateAsync(DbConnection cn, CancellationToken ct) =>
        cn.ExecuteAsync(new CommandDefinition(
            "UPDATE Warehouses SET Code = @Code, Name = @Name WHERE Id = @Id", this, cancellationToken: ct));

    public Task DeleteAsync(DbConnection cn, CancellationToken ct) =>
        cn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM Warehouses WHERE Id = @Id", new { Id }, cancellationToken: ct));
}

// Finders are separate so the gateway stays "one row".
public static class WarehouseFinder
{
    public static Task<WarehouseRow?> FindByCodeAsync(DbConnection cn, string code, CancellationToken ct) =>
        cn.QuerySingleOrDefaultAsync<WarehouseRow>(new CommandDefinition(
            "SELECT Id, Code, Name FROM Warehouses WHERE Code = @code", new { code }, cancellationToken: ct));
}
```

**Pitfalls.** Each object opens its own connection: pass the connection (and transaction) in, as above.

[↑ Back to Table of Contents](#table-of-contents)

### 2.3 Active Record

**Overview.** An object that wraps a row, encapsulates database access **and** adds domain logic on that data (`customer.Save()`, `customer.CanPlaceOrder()`).

**.NET equivalent.** None in the mainstream stack (Ruby on Rails and Laravel are built on it). EF Core deliberately chose Data Mapper.

**Use when:** domain logic is simple and maps 1:1 to tables, in a small app or script.
**Avoid when:** you want to unit-test rules without a database, or the object model diverges from the schema. Both are typical in an ERP.

```csharp
// Patterns/DataSource/ActiveRecord.cs
using System.Data.Common;
using Dapper;

namespace Erp.Patterns.ActiveRecord;

// Row data + persistence + domain logic in one class.
public sealed class Customer
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal Balance { get; set; }

    // Domain logic...
    public bool CanPlaceOrder(decimal amount) => Balance + amount <= CreditLimit;

    // ...and data access, side by side.
    public static Task<Customer?> FindAsync(DbConnection cn, Guid id, CancellationToken ct) =>
        cn.QuerySingleOrDefaultAsync<Customer>(new CommandDefinition(
            "SELECT Id, Name, CreditLimit, Balance FROM Customers WHERE Id = @id", new { id }, cancellationToken: ct));

    public Task SaveAsync(DbConnection cn, CancellationToken ct) =>
        cn.ExecuteAsync(new CommandDefinition("""
            UPDATE Customers SET Name = @Name, CreditLimit = @CreditLimit, Balance = @Balance WHERE Id = @Id;
            IF @@ROWCOUNT = 0
                INSERT INTO Customers (Id, Name, CreditLimit, Balance) VALUES (@Id, @Name, @CreditLimit, @Balance);
            """, this, cancellationToken: ct));
}
```

**Pitfalls.** Rules become impossible to test without SQL Server; static finders make mocking hard. If you like the ergonomics, get them from EF Core instead (`db.Customers.Add(c); await db.SaveChangesAsync()`).

[↑ Back to Table of Contents](#table-of-contents)

### 2.4 Data Mapper

**Overview.** A layer of mappers that moves data between objects and the database while keeping them **independent of each other**. Domain objects know nothing about tables or SQL.

**.NET equivalent.** **EF Core.** Mapping lives in `IEntityTypeConfiguration<T>` classes (or `OnModelCreating`), and EF materializes objects through private constructors and backing fields. Hand-written mappers over Dapper are the alternative for read models.

**Use when:** default choice for read/write business entities in .NET.
**Avoid when:** a hot read path or report needs SQL that EF cannot express well. Use a Table Data Gateway or `SqlQuery<T>` for that query only.

```csharp
// Patterns/DataSource/DataMapper.cs
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Erp.Patterns.DataMapper;

// Domain class: no base class, no attributes, no SQL. It does not know it is persisted.
public sealed class Supplier
{
    private Supplier() { }                                  // for materialization

    public Supplier(string name, string taxId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(taxId);
        Name = name;
        TaxId = taxId;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public string TaxId { get; private set; } = "";
    public bool IsBlocked { get; private set; }

    public void Block() => IsBlocked = true;
}

// The mapper: all knowledge of schema, table and column names lives here.
public sealed class SupplierMap : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> e)
    {
        e.ToTable("Suppliers", "purchasing");
        e.HasKey(s => s.Id);
        e.Property(s => s.Name).HasMaxLength(200);
        e.Property(s => s.TaxId).HasColumnName("TaxNumber").HasMaxLength(20);
        e.HasIndex(s => s.TaxId).IsUnique();
    }
}

public class PurchasingDb(DbContextOptions<PurchasingDb> options) : DbContext(options)
{
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    // In a real project: b.ApplyConfigurationsFromAssembly(typeof(PurchasingDb).Assembly);
    protected override void OnModelCreating(ModelBuilder b) => b.ApplyConfiguration(new SupplierMap());
}
```

**Pitfalls.** Letting EF leak into the domain (data annotations everywhere, navigation properties added only for queries). Keep mapping in configuration classes; use projections (`Select`) for reads.

[↑ Back to Table of Contents](#table-of-contents)

### 2.5 Checklist: data source

- [ ] EF Core (Data Mapper) is the default for business entities
- [ ] Dapper/raw SQL is used for specific hot paths or reports, behind a gateway class
- [ ] All SQL is parameterized and receives the `CancellationToken`
- [ ] Mapping is in `IEntityTypeConfiguration<T>` classes, not attributes on domain classes

[↑ Back to Table of Contents](#table-of-contents)

---

## 3. Object-relational behavioral patterns

What happens *between* loading and saving: tracking changes, keeping one object per row, deferring loads. EF Core's `DbContext` implements all three.

[↑ Back to Table of Contents](#table-of-contents)

### 3.1 Unit of Work

**Overview.** Keeps a list of objects affected by a business transaction and coordinates writing out all changes (inserts, updates, deletes, in the right order) as one unit.

**.NET equivalent.** **`DbContext`**: its change tracker records new/dirty/removed entities, and `SaveChangesAsync()` writes them all in one database transaction. `Database.BeginTransactionAsync()` extends the unit over several `SaveChanges` calls or raw SQL.

**Use when:** always, implicitly, with EF Core. One `DbContext` per request (scoped) = one unit of work per use case.
**Avoid when:** don't wrap `DbContext` in your own `IUnitOfWork` unless you have a concrete reason (several data stores, or a domain layer that must not reference EF).

```csharp
// Patterns/Behavioral/UnitOfWork.cs
namespace Erp.Patterns.UnitOfWork;

public sealed class KitAssemblyService(ErpDb db, TimeProvider clock)
{
    // Consumes components and produces kits. Every change is tracked by the DbContext
    // and committed by ONE SaveChangesAsync = ONE database transaction.
    public async Task AssembleAsync(string kitSku, IReadOnlyCollection<string> componentSkus, int quantity,
        CancellationToken ct)
    {
        var skus = componentSkus.Append(kitSku).ToList();
        var products = await db.Products.Where(p => skus.Contains(p.Sku)).ToDictionaryAsync(p => p.Sku, ct);
        var now = clock.GetUtcNow();

        foreach (var sku in componentSkus)
        {
            var component = products[sku];
            if (component.QuantityOnHand < quantity)
                throw new InvalidOperationException($"Not enough {sku} to build {quantity} x {kitSku}.");

            component.QuantityOnHand -= quantity;                       // registered as dirty
            db.StockMovements.Add(new StockMovement                     // registered as new
            {
                ProductId = component.Id, Quantity = -quantity, Reason = $"Kit {kitSku}", OccurredAt = now,
            });
        }

        var kit = products[kitSku];
        kit.QuantityOnHand += quantity;
        db.StockMovements.Add(new StockMovement
        {
            ProductId = kit.Id, Quantity = quantity, Reason = "Kit build", OccurredAt = now,
        });

        await db.SaveChangesAsync(ct);   // commit: INSERTs and UPDATEs, ordered by EF, all or nothing
    }

    // A unit of work that spans set-based SQL and tracked changes needs an explicit transaction.
    public async Task ArchiveMovementsAsync(DateTimeOffset before, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();     // required when EnableRetryOnFailure is on
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            await db.Database.ExecuteSqlAsync(
                $"INSERT INTO StockMovementsArchive SELECT * FROM StockMovements WHERE OccurredAt < {before}", ct);
            await db.StockMovements.Where(m => m.OccurredAt < before).ExecuteDeleteAsync(ct);

            await tx.CommitAsync(ct);
        });
    }
}
```

**Pitfalls.** Calling `SaveChangesAsync` after each line (many transactions, partial failures). Sharing one `DbContext` across threads (it is not thread-safe). Long-lived contexts in background services (see [dotnet-backend.md 1.5](dotnet-backend.md#15-common-pitfalls)).

[↑ Back to Table of Contents](#table-of-contents)

### 3.2 Identity Map

**Overview.** Ensures each row is loaded only once per business transaction by keeping every loaded object in a map, keyed by identity. Two lookups of the same id return the **same instance**.

**.NET equivalent.** The **`DbContext` change tracker**. `FindAsync` checks it before going to the database. Tracking queries still run SQL, but return the already-tracked instance. `AsNoTracking()` bypasses the map; `AsNoTrackingWithIdentityResolution()` builds a temporary one for that query only.

**Use when:** always, implicitly, for read/write work.
**Avoid when:** read-only queries. Use `AsNoTracking()` (or a `Select` projection) to save memory and CPU.

```csharp
// Patterns/Behavioral/IdentityMap.cs
using System.Collections.Concurrent;

namespace Erp.Patterns.IdentityMap;

public static class IdentityMapDemo
{
    public static async Task ShowAsync(ErpDb db, Guid id, CancellationToken ct)
    {
        var a = await db.Products.SingleAsync(p => p.Id == id, ct);   // SQL runs; entity tracked
        var b = await db.Products.FindAsync([id], ct);                // no SQL: served from the map
        a.Name = "Changed in memory";
        var c = await db.Products.SingleAsync(p => p.Id == id, ct);   // SQL runs again, but EF returns
                                                                      // the SAME instance and keeps a's change
        var d = await db.Products.AsNoTracking().SingleAsync(p => p.Id == id, ct);   // new instance, not tracked

        Console.WriteLine(ReferenceEquals(a, b) && ReferenceEquals(a, c));          // True
        Console.WriteLine(ReferenceEquals(a, d));                                   // False
        Console.WriteLine(c.Name);                                                  // "Changed in memory"
    }
}

// Hand-rolled version for a Dapper-based path. Scope it to ONE request (register as scoped).
public sealed class IdentityMap<TKey, TEntity> where TKey : notnull where TEntity : class
{
    private readonly ConcurrentDictionary<TKey, TEntity> _map = new();

    public async Task<TEntity?> GetOrLoadAsync(TKey id, Func<TKey, Task<TEntity?>> load)
    {
        if (_map.TryGetValue(id, out var cached)) return cached;
        var loaded = await load(id);
        return loaded is null ? null : _map.GetOrAdd(id, loaded);
    }
}
```

**Pitfalls.** Expecting a tracking query to refresh an entity you already changed (it won't; use `Entry(e).ReloadAsync()`). A singleton identity map becomes a cache with no invalidation.

[↑ Back to Table of Contents](#table-of-contents)

### 3.3 Lazy Load

**Overview.** An object that doesn't contain all the data you need but knows how to get it when first accessed.

**.NET equivalent.** EF Core offers three loading strategies: **eager** (`Include`), **explicit** (`Entry(x).Collection(...).LoadAsync()`), and **lazy** (`UseLazyLoadingProxies()` with `virtual` navigations, from `Microsoft.EntityFrameworkCore.Proxies`). For in-memory values, `Lazy<T>`.

**Use when:** lazy proxies only in desktop or batch code where round-trips are cheap. Explicit loading when you load related data conditionally. `Lazy<T>` for expensive, rarely used in-memory objects.
**Avoid when:** in web APIs, lazy proxies cause N+1 queries and **synchronous** I/O during serialization. Prefer `Include` or, better, a projection.

```csharp
// Patterns/Behavioral/LazyLoad.cs
namespace Erp.Patterns.LazyLoad;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public virtual ICollection<CatalogItem> Items { get; } = [];     // virtual: needed for lazy proxies
}

public class CatalogItem
{
    public int Id { get; set; }
    public required string Sku { get; set; }
    public int CategoryId { get; set; }
    public virtual Category? Category { get; set; }
}

public class CatalogDb(DbContextOptions<CatalogDb> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CatalogItem> Items => Set<CatalogItem>();
}

public static class LoadingStrategies
{
    // Eager: one round-trip (two with AsSplitQuery), predictable. Default choice.
    public static Task<List<Category>> EagerAsync(CatalogDb db, CancellationToken ct) =>
        db.Categories.Include(c => c.Items).AsSplitQuery().ToListAsync(ct);

    // Explicit: load the collection only when you decide to.
    public static async Task<Category> ExplicitAsync(CatalogDb db, int id, CancellationToken ct)
    {
        var category = await db.Categories.SingleAsync(c => c.Id == id, ct);
        if (category.Name.StartsWith("Spare"))
            await db.Entry(category).Collection(c => c.Items).LoadAsync(ct);
        return category;
    }

    // Lazy (with UseLazyLoadingProxies): looks innocent, runs 1 + N queries, synchronously.
    public static async Task<int> LazyNPlusOneAsync(CatalogDb db, CancellationToken ct)
    {
        var total = 0;
        foreach (var category in await db.Categories.ToListAsync(ct))
            total += category.Items.Count;            // one extra SELECT per category
        return total;
    }

    // Best for APIs: project exactly what the client needs.
    public static Task<List<CategorySummary>> ProjectedAsync(CatalogDb db, CancellationToken ct) =>
        db.Categories.Select(c => new CategorySummary(c.Name, c.Items.Count)).ToListAsync(ct);
}

public sealed record CategorySummary(string Name, int ItemCount);

// Lazy<T> for an expensive in-memory object built on first use, thread-safely.
public sealed class TaxRuleBook(Func<IReadOnlyDictionary<string, decimal>> load)
{
    private readonly Lazy<IReadOnlyDictionary<string, decimal>> _rates =
        new(load, LazyThreadSafetyMode.ExecutionAndPublication);

    public decimal RateFor(string region) => _rates.Value.GetValueOrDefault(region);
}
```

**Pitfalls.** N+1 queries hidden by lazy proxies; `Lazy<T>` caching an exception forever (with `ExecutionAndPublication`, a failed factory is rethrown on every access); returning entities with lazy navigations from an API (serializer walks the graph).

[↑ Back to Table of Contents](#table-of-contents)

### 3.4 Checklist: behavioral

- [ ] One `DbContext` per request/unit of work; one `SaveChangesAsync` per use case where possible
- [ ] Explicit transactions wrapped in `CreateExecutionStrategy().ExecuteAsync` when retries are enabled
- [ ] Read-only queries use `AsNoTracking()` or projections
- [ ] No lazy-loading proxies in the web API; `Include` or projections instead

[↑ Back to Table of Contents](#table-of-contents)

---

## 4. Object-relational structural patterns

How object structures (identity, references, collections, values, inheritance) map to tables. In EF Core each of these is a few lines of model configuration; the decision is *which* mapping to choose.

[↑ Back to Table of Contents](#table-of-contents)

### 4.1 Identity Field

**Overview.** Save a database id field in an object to maintain identity between the in-memory object and its row.

**.NET equivalent.** The entity key (`Id` by convention, or `HasKey`). Options: `int`/`long` identity, a SQL Server `SEQUENCE`, or `Guid`. Strongly-typed ids (`readonly record struct SalesOrderId(Guid Value)`) with a value converter prevent mixing ids of different entities.

**Use when:** always. Choose the key type deliberately.
**Avoid when:** using business data (SKU, tax number) as the primary key. Businesses change those; use a unique index instead.

```csharp
// Patterns/Structural/IdentityField.cs
namespace Erp.Patterns.IdentityField;

// Strongly-typed id: the compiler stops you passing a CustomerId where a SalesOrderId is expected.
public readonly record struct SalesOrderId(Guid Value)
{
    public static SalesOrderId New() => new(Guid.CreateVersion7());   // time-ordered (RFC 9562 v7)
    public override string ToString() => Value.ToString();
}

public sealed class SalesOrder
{
    public SalesOrderId Id { get; private set; } = SalesOrderId.New();   // known before SaveChanges
    public long Number { get; private set; }                             // human-facing: SO-100000
    public required string CustomerName { get; init; }
}

public class SalesDb(DbContextOptions<SalesDb> options) : DbContext(options)
{
    public DbSet<SalesOrder> Orders => Set<SalesOrder>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasSequence<long>("SalesOrderNumbers").StartsAt(100_000);

        b.Entity<SalesOrder>(e =>
        {
            e.Property(o => o.Id)
             .HasConversion(id => id.Value, value => new SalesOrderId(value))
             .ValueGeneratedNever();

            // SQL Server sorts uniqueidentifier by its LAST bytes, so v7 GUIDs are not in index order there.
            // Keep the GUID primary key non-clustered and cluster on the ever-increasing business number.
            e.HasKey(o => o.Id).IsClustered(false);
            e.Property(o => o.Number).HasDefaultValueSql("NEXT VALUE FOR SalesOrderNumbers");
            e.HasIndex(o => o.Number).IsUnique().IsClustered();
            e.Property(o => o.CustomerName).HasMaxLength(200);
        });
    }
}
```

**Pitfalls.** Clustered random GUID keys on SQL Server (page splits and fragmentation): let EF generate its SQL Server-friendly sequential GUIDs (the default for `Guid` keys, as in the shared `Product`), use `int`/`long`, or make the PK non-clustered as above. Exposing sequential ints in public URLs (enumeration).

[↑ Back to Table of Contents](#table-of-contents)

### 4.2 Foreign Key Mapping

**Overview.** Map an association between objects to a foreign key reference between tables.

**.NET equivalent.** Reference navigation + FK property, configured with `HasOne(...).WithMany(...).HasForeignKey(...)`.

**Use when:** one-to-many and many-to-one associations between entities (aggregates or within one).
**Avoid when:** the "child" has no identity of its own and is always saved with its parent; that is Dependent Mapping (4.4).

```csharp
// Patterns/Structural/ForeignKeyMapping.cs
namespace Erp.Patterns.ForeignKeyMapping;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Invoice> Invoices { get; } = [];
}

public class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }                 // the foreign key, explicit
    public Customer Customer { get; set; } = null!;     // required navigation: set by EF when loaded
    public decimal Total { get; set; }
}

public class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Invoice>(e =>
        {
            e.HasOne(i => i.Customer)
             .WithMany(c => c.Invoices)
             .HasForeignKey(i => i.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);         // never cascade-delete financial records
            e.Property(i => i.Total).HasPrecision(18, 2);
        });
}
```

**Pitfalls.** Default cascade delete on business data; no explicit FK property (you then need to load the parent just to set a relation).

[↑ Back to Table of Contents](#table-of-contents)

### 4.3 Association Table Mapping

**Overview.** Save a many-to-many association as a table with foreign keys to both sides.

**.NET equivalent.** Skip navigations (`HasMany().WithMany()`). With `UsingEntity<TJoin>()` you get an explicit join entity that can carry **payload** columns.

**Use when:** many-to-many relations (products ↔ suppliers, users ↔ roles).
**Avoid when:** the association has a life of its own (status, history, its own rules). Model it as a first-class entity with two FKs.

```csharp
// Patterns/Structural/AssociationTableMapping.cs
namespace Erp.Patterns.AssociationTableMapping;

public class Product
{
    public int Id { get; set; }
    public required string Sku { get; set; }
    public List<Supplier> Suppliers { get; } = [];
}

public class Supplier
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Product> Products { get; } = [];
}

// The association table, with payload: what this supplier charges and how long it takes.
public class ProductSupplier
{
    public int ProductId { get; set; }
    public int SupplierId { get; set; }
    public decimal LastCost { get; set; }
    public int LeadTimeDays { get; set; }
}

public class SourcingDb(DbContextOptions<SourcingDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Product>()
         .HasMany(p => p.Suppliers)
         .WithMany(s => s.Products)
         .UsingEntity<ProductSupplier>(
             right => right.HasOne<Supplier>().WithMany().HasForeignKey(x => x.SupplierId),
             left => left.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId),
             join =>
             {
                 join.ToTable("ProductSuppliers");
                 join.HasKey(x => new { x.ProductId, x.SupplierId });
                 join.Property(x => x.LastCost).HasPrecision(18, 4);
             });
}
```

**Pitfalls.** Loading both sides fully to add one link; instead add a `ProductSupplier` row (or use the skip navigation on an already-loaded entity).

[↑ Back to Table of Contents](#table-of-contents)

### 4.4 Dependent Mapping

**Overview.** One class (the owner) performs the database mapping for a child class whose rows only make sense with the owner and are always saved with it.

**.NET equivalent.** **Owned entity types**: `OwnsOne` / `OwnsMany`. The owner's aggregate loads and saves its dependents automatically.

**Use when:** order lines, address history, price breaks: children with no meaning outside the parent.
**Avoid when:** other entities need to reference the child directly, or you query children across all parents a lot.

```csharp
// Patterns/Structural/DependentMapping.cs
namespace Erp.Patterns.DependentMapping;

public sealed class PurchaseOrder
{
    private readonly List<PurchaseOrderLine> _lines = [];

    public int Id { get; private set; }
    public required string SupplierName { get; init; }
    public IReadOnlyList<PurchaseOrderLine> Lines => _lines;
    public decimal Total => _lines.Sum(l => l.Quantity * l.UnitCost);

    public void AddLine(string sku, int quantity, decimal unitCost)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        _lines.Add(new PurchaseOrderLine(sku, quantity, unitCost));
    }

    public void RemoveLine(string sku) => _lines.RemoveAll(l => l.Sku == sku);
}

// Dependent: no DbSet, no identity of its own in the domain, saved only through PurchaseOrder.
public sealed record PurchaseOrderLine(string Sku, int Quantity, decimal UnitCost);

public class OrdersDb(DbContextOptions<OrdersDb> options) : DbContext(options)
{
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<PurchaseOrder>(e =>
        {
            e.Property(o => o.SupplierName).HasMaxLength(200);
            e.OwnsMany(o => o.Lines, l =>
            {
                l.ToTable("PurchaseOrderLines");
                l.WithOwner().HasForeignKey("PurchaseOrderId");
                l.Property(x => x.Sku).HasMaxLength(32);
                l.Property(x => x.UnitCost).HasPrecision(18, 4);
            });
        });
}
```

**Pitfalls.** Owned collections are always loaded with the owner: fine for 20 lines, not for 20,000 ledger entries.

[↑ Back to Table of Contents](#table-of-contents)

### 4.5 Embedded Value

**Overview.** Map an object into several fields of **another object's table** (an `Address` becomes `ShippingAddress_City`, `ShippingAddress_PostalCode`, … in the `Warehouses` table).

**.NET equivalent.** **Complex types** (`ComplexProperty`, EF Core 8+): value semantics, no key, no separate table. Owned `OwnsOne` also works but has entity semantics (identity, shared-instance issues).

**Use when:** Value Objects (section 10.6) such as addresses, date ranges, dimensions, Money.
**Avoid when:** the value is a collection that you need to query relationally (use 4.4), or large and rarely read (see 4.6).

```csharp
// Patterns/Structural/EmbeddedValue.cs
namespace Erp.Patterns.EmbeddedValue;

public sealed record Address(string Line1, string? Line2, string City, string PostalCode, string CountryCode);

public sealed class Warehouse
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required Address ShippingAddress { get; set; }   // replace the whole value to change it
}

public class LogisticsDb(DbContextOptions<LogisticsDb> options) : DbContext(options)
{
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Warehouse>(e =>
        {
            e.Property(w => w.Code).HasMaxLength(10);
            e.ComplexProperty(w => w.ShippingAddress, a =>
            {
                a.Property(x => x.Line1).HasMaxLength(200);
                a.Property(x => x.Line2).HasMaxLength(200);
                a.Property(x => x.City).HasMaxLength(100);
                a.Property(x => x.PostalCode).HasMaxLength(20);
                a.Property(x => x.CountryCode).HasMaxLength(2).IsFixedLength();
            });
        });
}

// Query into the embedded value like any column:
// db.Warehouses.Where(w => w.ShippingAddress.CountryCode == "MX")
```

**Pitfalls.** Mutating a value in place (`w.ShippingAddress.City = ...`) is impossible with records, by design; assign a new value (`w.ShippingAddress = w.ShippingAddress with { City = "Monterrey" }`).

[↑ Back to Table of Contents](#table-of-contents)

### 4.6 Serialized LOB

**Overview.** Save a graph of objects by serializing it into a single large object (LOB) column.

**.NET equivalent.** **JSON columns**: `ComplexProperty(...).ToJson()` (EF Core 10) or `OwnsOne(...).ToJson()`. EF can still query *into* the JSON (`JSON_VALUE`). On SQL Server 2022 the column is `nvarchar(max)`; SQL Server 2025 / Azure SQL get the native `json` type.

**Use when:** semi-structured data read and written as a whole: technical specs, custom attributes per product family, integration payloads, audit snapshots.
**Avoid when:** you join, aggregate or enforce FKs on the content. That belongs in tables.

```csharp
// Patterns/Structural/SerializedLob.cs
namespace Erp.Patterns.SerializedLob;

public sealed record Dimensions(decimal LengthCm, decimal WidthCm, decimal HeightCm);

// A nested complex value can't be bound through a constructor, so this one uses init properties.
public sealed record TechnicalSpec
{
    public decimal WeightKg { get; init; }
    public required Dimensions Size { get; init; }
    public string? HazardClass { get; init; }
}

public sealed class CatalogProduct
{
    public int Id { get; set; }
    public required string Sku { get; set; }
    public required TechnicalSpec Spec { get; set; }      // whole graph -> one JSON column
}

public class SpecsDb(DbContextOptions<SpecsDb> options) : DbContext(options)
{
    public DbSet<CatalogProduct> Products => Set<CatalogProduct>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<CatalogProduct>(e =>
        {
            e.Property(p => p.Sku).HasMaxLength(32);
            e.ComplexProperty(p => p.Spec, s => s.ToJson());
        });

    // Still queryable: translated to JSON_VALUE(Spec, '$.WeightKg') > 25
    public Task<List<string>> HeavyItemsAsync(CancellationToken ct) =>
        Products.Where(p => p.Spec.WeightKg > 25).Select(p => p.Sku).ToListAsync(ct);
}
```

**Pitfalls.** EF Core materializes complex types through constructors only for scalar members; a record whose constructor takes another complex value (like `Size` above) fails at model build with "No suitable constructor was found". Schema evolution: renamed C# properties no longer match old JSON (keep names stable or migrate data). Filtering on JSON values cannot use normal indexes on SQL Server 2022 unless you add a computed column and index it.

[↑ Back to Table of Contents](#table-of-contents)

### 4.7 Single Table Inheritance

**Overview.** Represent a class hierarchy as **one table** with columns for all fields of all subclasses, plus a discriminator.

**.NET equivalent.** **TPH (table-per-hierarchy)**, EF Core's default for inheritance. `HasDiscriminator()` controls the column and values.

**Use when:** default choice: fastest queries (no joins), simple schema; subclasses add a few columns.
**Avoid when:** subclasses have many specific columns (wide, sparse table) or you need `NOT NULL` constraints on subclass columns.

```csharp
// Patterns/Structural/Inheritance.cs: one hierarchy, three mapping strategies (4.7 to 4.9)
namespace Erp.Patterns.Inheritance;

public abstract class Party
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public sealed class CustomerParty : Party
{
    public decimal CreditLimit { get; set; }
}

public sealed class SupplierParty : Party
{
    public int PaymentTermsDays { get; set; }
}

// 4.7 Single Table Inheritance = TPH: one "Parties" table with a PartyType column.
public class TphDb(DbContextOptions<TphDb> options) : DbContext(options)
{
    public DbSet<Party> Parties => Set<Party>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Party>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(200);
            e.HasDiscriminator<string>("PartyType")
             .HasValue<CustomerParty>("C")
             .HasValue<SupplierParty>("S");
            e.Property("PartyType").HasMaxLength(1);
        });
        b.Entity<CustomerParty>().Property(c => c.CreditLimit).HasPrecision(18, 2);
    }
}
```

**Pitfalls.** Subclass columns must be nullable in the table even if required in C#; enforce with check constraints if it matters.

[↑ Back to Table of Contents](#table-of-contents)

### 4.8 Class Table Inheritance

**Overview.** One table **per class** in the hierarchy (base table plus one table per subclass, joined by the primary key).

**.NET equivalent.** **TPT (table-per-type)**: `UseTptMappingStrategy()`.

**Use when:** the schema must look normalized for other consumers (reporting, BI) and subclasses have many distinct columns.
**Avoid when:** performance matters for polymorphic queries: every query of the base type joins all subtype tables. The EF Core team recommends TPH or TPC over TPT in most cases.

```csharp
// Patterns/Structural/InheritanceTpt.cs
namespace Erp.Patterns.Inheritance;

// 4.8 Class Table Inheritance = TPT: Parties + CustomerParties + SupplierParties, joined on Id.
public class TptDb(DbContextOptions<TptDb> options) : DbContext(options)
{
    public DbSet<Party> Parties => Set<Party>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Party>().UseTptMappingStrategy().Property(p => p.Name).HasMaxLength(200);
        b.Entity<CustomerParty>().ToTable("CustomerParties").Property(c => c.CreditLimit).HasPrecision(18, 2);
        b.Entity<SupplierParty>().ToTable("SupplierParties");
    }
}
```

**Pitfalls.** Query cost grows with the number of subclasses; inserts touch two tables.

[↑ Back to Table of Contents](#table-of-contents)

### 4.9 Concrete Table Inheritance

**Overview.** One table per **concrete** class, each containing all columns (inherited ones included). No table for the abstract base.

**.NET equivalent.** **TPC (table-per-concrete-type)**: `UseTpcMappingStrategy()` (EF Core 7+). Keys must be unique across all tables, so EF uses a shared sequence for integer keys.

**Use when:** you mostly query one concrete type at a time, and want no joins and no nullable sparse columns.
**Avoid when:** you often query the base type polymorphically (`UNION ALL` across tables) or need FKs pointing to "any Party".

```csharp
// Patterns/Structural/InheritanceTpc.cs
namespace Erp.Patterns.Inheritance;

// 4.9 Concrete Table Inheritance = TPC: CustomerParties and SupplierParties, each with Id + Name + own columns.
public class TpcDb(DbContextOptions<TpcDb> options) : DbContext(options)
{
    public DbSet<Party> Parties => Set<Party>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Party>().UseTpcMappingStrategy().Property(p => p.Name).HasMaxLength(200);
        b.Entity<CustomerParty>().ToTable("CustomerParties").Property(c => c.CreditLimit).HasPrecision(18, 2);
        b.Entity<SupplierParty>().ToTable("SupplierParties");
    }
}
```

**Pitfalls.** Identity columns per table would collide; keep EF's shared sequence (default) or use GUIDs. A foreign key to the abstract base type cannot be enforced by the database.

[↑ Back to Table of Contents](#table-of-contents)

### 4.10 Inheritance Mappers

**Overview.** A structure of mappers (one per class in the hierarchy, sharing a superclass mapper) that handles loading and saving of the hierarchy, whatever table strategy is used.

**.NET equivalent.** EF Core's model builder is this structure: configuration of the base type is inherited by derived types, and the strategy (TPH/TPT/TPC) is one line. You write it by hand only with Dapper/ADO.NET.

**Use when:** hand-written persistence for a hierarchy (reports, legacy schema).
**Avoid when:** EF Core already maps the hierarchy.

```csharp
// Patterns/Structural/InheritanceMappers.cs
using Dapper;

namespace Erp.Patterns.Inheritance;

internal sealed record PartyRow(int Id, string PartyType, string Name, decimal? CreditLimit, int? PaymentTermsDays);

// The base mapper loads the shared columns; per-type logic picks the concrete class.
public sealed class PartyMapper(IDbConnectionFactory connections)
{
    public async Task<Party?> FindAsync(int id, CancellationToken ct)
    {
        await using var cn = await connections.OpenAsync(ct);
        var row = await cn.QuerySingleOrDefaultAsync<PartyRow>(new CommandDefinition(
            "SELECT Id, PartyType, Name, CreditLimit, PaymentTermsDays FROM Parties WHERE Id = @id",
            new { id }, cancellationToken: ct));
        return row is null ? null : Map(row);
    }

    private static Party Map(PartyRow r) => r.PartyType switch
    {
        "C" => new CustomerParty { Id = r.Id, Name = r.Name, CreditLimit = r.CreditLimit ?? 0m },
        "S" => new SupplierParty { Id = r.Id, Name = r.Name, PaymentTermsDays = r.PaymentTermsDays ?? 30 },
        _ => throw new NotSupportedException($"Unknown party type '{r.PartyType}'."),
    };
}
```

**Pitfalls.** Forgetting to update the switch when a subclass is added: the `_ => throw` arm makes it fail loudly instead of silently.

[↑ Back to Table of Contents](#table-of-contents)

### 4.11 Checklist: structural

- [ ] Key type chosen deliberately; no clustered random GUIDs on SQL Server
- [ ] FKs explicit, cascade delete off for business records
- [ ] Value objects mapped as complex types; dependents as owned types
- [ ] JSON columns only for data read and written as a whole
- [ ] Inheritance: TPH by default, TPC when you query concrete types, TPT only for a normalized schema requirement

[↑ Back to Table of Contents](#table-of-contents)

---

## 5. Object-relational metadata mapping patterns

Describe the mapping as data, then let generic code do the work.

[↑ Back to Table of Contents](#table-of-contents)

### 5.1 Metadata Mapping

**Overview.** Hold details of object-relational mapping in metadata, and use generic code (reflection or code generation) to load and save.

**.NET equivalent.** The **EF Core model** (`IModel`): built from conventions, data annotations and fluent configuration, then used by EF for SQL generation, materialization and migrations. Bulk rules go in `ConfigureConventions`. The model is readable at runtime (`db.Model`).

**Use when:** always with EF Core. Write **conventions** instead of repeating the same configuration on 80 entities.
**Avoid when:** a convention would surprise readers. Explicit configuration is better for one-off mappings.

```csharp
// Patterns/Metadata/MetadataMapping.cs
using Microsoft.EntityFrameworkCore.Metadata;

namespace Erp.Patterns.MetadataMapping;

public interface IAuditable
{
    DateTimeOffset CreatedAt { get; set; }
}

public class Invoice : IAuditable
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public decimal Total { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreditNote : IAuditable
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public decimal Amount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class AccountingDb(DbContextOptions<AccountingDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<CreditNote> CreditNotes => Set<CreditNote>();

    // Metadata rules applied to every property of a type, model-wide.
    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        c.Properties<decimal>().HavePrecision(18, 2);
        c.Properties<string>().HaveMaxLength(256);
    }

    // Metadata-driven configuration: every IAuditable entity gets a database default.
    protected override void OnModelCreating(ModelBuilder b)
    {
        foreach (var type in b.Model.GetEntityTypes().Where(t => typeof(IAuditable).IsAssignableFrom(t.ClrType)))
            b.Entity(type.ClrType).Property(nameof(IAuditable.CreatedAt)).HasDefaultValueSql("SYSUTCDATETIME()");
    }

    // The metadata is available at runtime, e.g. for diagnostics or generic export code.
    public IEnumerable<string> DescribeMapping() =>
        Model.GetEntityTypes().Select(t =>
        {
            var table = StoreObjectIdentifier.Table(t.GetTableName()!, t.GetSchema());
            var columns = t.GetProperties().Select(p => $"{p.Name}->{p.GetColumnName(table)}");
            return $"{t.ClrType.Name} -> {t.GetTableName()} ({string.Join(", ", columns)})";
        });
}
```

**Pitfalls.** "Magic" conventions nobody can find; put them in one place and document them. Forgetting that the model is built once per context type and cached, so it cannot vary per request (use global query filters with context fields for per-tenant behavior).

[↑ Back to Table of Contents](#table-of-contents)

### 5.2 Query Object

**Overview.** An object that represents a database query, built from domain terms, and translated to SQL by generic code.

**.NET equivalent.** **`IQueryable<T>` and LINQ expression trees** are query objects, translated by EF Core. On top of that, a small record that captures *search criteria* (filters, sort, paging) and applies them, plus reusable `Expression<Func<T, bool>>` specifications.

**Use when:** search screens with optional filters, reusable predicates ("needs reorder") shared by queries and reports.
**Avoid when:** a fixed query used once: inline LINQ is clearer.

```csharp
// Patterns/Metadata/QueryObject.cs
using System.Linq.Expressions;

namespace Erp.Patterns.QueryObject;

// Reusable predicates ("specifications"), translated to SQL by EF Core.
public static class ProductSpecs
{
    public static readonly Expression<Func<Product, bool>> NeedsReorder =
        p => p.IsActive && p.QuantityOnHand <= p.ReorderLevel;

    public static Expression<Func<Product, bool>> CheaperThan(decimal max) => p => p.UnitPrice <= max;
}

// Criteria from the UI, bound from the query string with [AsParameters].
public sealed record ProductSearch(
    string? Text = null, bool? NeedsReorder = null, decimal? MaxPrice = null,
    string? SortBy = null, int Page = 1, int PageSize = 50)
{
    public IQueryable<Product> ApplyTo(IQueryable<Product> query)
    {
        if (!string.IsNullOrWhiteSpace(Text))
            query = query.Where(p => p.Sku.StartsWith(Text) || p.Name.Contains(Text));
        if (NeedsReorder is true)
            query = query.Where(ProductSpecs.NeedsReorder);
        if (MaxPrice is { } max)
            query = query.Where(ProductSpecs.CheaperThan(max));

        query = SortBy switch
        {
            "name" => query.OrderBy(p => p.Name),
            "stock" => query.OrderBy(p => p.QuantityOnHand).ThenBy(p => p.Sku),
            _ => query.OrderBy(p => p.Sku),
        };

        var size = Math.Clamp(PageSize, 1, 200);
        return query.Skip((Math.Max(Page, 1) - 1) * size).Take(size);
    }
}

public sealed record ProductListItem(string Sku, string Name, decimal UnitPrice, int OnHand);

public static class ProductSearchEndpoint
{
    public static IEndpointRouteBuilder MapProductSearch(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async ([AsParameters] ProductSearch search, ErpDb db, CancellationToken ct) =>
            TypedResults.Ok(await search.ApplyTo(db.Products.AsNoTracking())
                .Select(p => new ProductListItem(p.Sku, p.Name, p.UnitPrice, p.QuantityOnHand))
                .ToListAsync(ct)));
        return app;
    }
}
```

**Pitfalls.** Calling C# methods inside predicates that EF cannot translate (runtime error); building dynamic SQL strings instead of composing expressions; unbounded page sizes.

[↑ Back to Table of Contents](#table-of-contents)

### 5.3 Repository

**Overview.** Mediates between the domain and data mapping layers using a **collection-like interface** for accessing domain objects. Callers ask for aggregates in domain terms and never see the query mechanics.

**.NET equivalent.** **`DbSet<T>`** is already a generic repository (`Add`, `Remove`, `FindAsync`, LINQ). A custom repository earns its place **per aggregate**, with intention-revealing methods, when the domain layer must not depend on EF Core or when queries for an aggregate need to stay in one place.

**Use when:** Domain Model + Service Layer architecture; aggregates with non-trivial loading (owned collections, filters); you want to swap or decorate data access (see Decorator, 11.8).
**Avoid when:** a generic `IRepository<T>` with `GetAll()`/`Update()` over EF Core. It hides `Include`, projections, tracking and `ExecuteUpdate`, and adds nothing.

```csharp
// Patterns/Metadata/Repository.cs
using Erp.Patterns.DomainModel;

namespace Erp.Patterns.Repository;

// Interface in domain terms, for ONE aggregate. No IQueryable leaks out.
public interface IInventoryItemRepository
{
    Task<InventoryItem?> GetBySkuAsync(string sku, CancellationToken ct);
    Task<IReadOnlyList<InventoryItem>> ListNeedingReorderAsync(CancellationToken ct);
    void Add(InventoryItem item);
}

public sealed class EfInventoryItemRepository(DomainModelDb db) : IInventoryItemRepository
{
    public Task<InventoryItem?> GetBySkuAsync(string sku, CancellationToken ct) =>
        db.Items.SingleOrDefaultAsync(i => i.Sku == sku, ct);          // owned Ledger loads automatically

    public async Task<IReadOnlyList<InventoryItem>> ListNeedingReorderAsync(CancellationToken ct) =>
        await db.Items.Where(i => i.OnHand - i.Reserved <= i.ReorderLevel).OrderBy(i => i.Sku).ToListAsync(ct);

    public void Add(InventoryItem item) => db.Items.Add(item);
    // No Save method: committing is the Unit of Work's job (DbContext.SaveChangesAsync in the service layer).
}
```

**Pitfalls.** Repositories that call `SaveChanges` themselves (breaks the unit of work across repositories); returning `IQueryable<T>` (the abstraction leaks); one repository per *table* instead of per *aggregate*.

[↑ Back to Table of Contents](#table-of-contents)

### 5.4 Checklist: metadata mapping

- [ ] Cross-cutting mapping rules (precision, lengths, audit columns) are conventions, defined once
- [ ] Search criteria are a record + `ApplyTo(IQueryable<T>)`; shared predicates are `Expression<Func<T,bool>>`
- [ ] No generic repository over EF Core; repositories only per aggregate, without `SaveChanges`

[↑ Back to Table of Contents](#table-of-contents)

---

## 6. Web presentation patterns

How HTTP requests become responses. ASP.NET Core implements most of these for you. In an SPA architecture (Angular + API) the "view" side moves to the browser, but the server-side patterns still apply to the API pipeline, server-rendered reports and admin pages.

[↑ Back to Table of Contents](#table-of-contents)

### 6.1 Model View Controller

**Overview.** Split user-interface interaction into three roles: the **model** (domain data and behavior), the **view** (display) and the **controller** (takes input, updates the model, picks the view).

**.NET equivalent.** **ASP.NET Core MVC** (`Controller`, views in `Views/{Controller}/{Action}.cshtml`). In an Angular SPA, MVC lives in the browser: components are view + controller, services and signals hold the model, and the ASP.NET Core API is the model's remote boundary.

**Use when:** server-rendered apps with many screens per resource; teams that already know MVC.
**Avoid when:** a JSON API only: minimal APIs (or `ControllerBase` without views) are lighter.

```csharp
// Patterns/Web/Mvc.cs
using Microsoft.AspNetCore.Mvc;

namespace Erp.Patterns.Mvc;

public sealed record ProductViewModel(string Sku, string Name, int OnHand, bool LowStock);

// Controller: handles input, asks the model, chooses the view.
public sealed class ProductsController(ErpDb db) : Controller
{
    [HttpGet("/products/{sku}")]
    public async Task<IActionResult> Details(string sku, CancellationToken ct)
    {
        var model = await db.Products.AsNoTracking()
            .Where(p => p.Sku == sku)
            .Select(p => new ProductViewModel(p.Sku, p.Name, p.QuantityOnHand, p.QuantityOnHand <= p.ReorderLevel))
            .SingleOrDefaultAsync(ct);

        return model is null ? NotFound() : View(model);     // renders Views/Products/Details.cshtml
    }
}
```

```cshtml
@* Views/Products/Details.cshtml: the view only displays the model *@
@model Erp.Patterns.Mvc.ProductViewModel
@{ ViewData["Title"] = Model.Sku; }

<h1>@Model.Name <small>@Model.Sku</small></h1>
<p class="@(Model.LowStock ? "warning" : null)">On hand: @Model.OnHand</p>
```

**Pitfalls.** Fat controllers with business rules (move them to the Domain Model or Service Layer); passing EF entities to views (use view models).

[↑ Back to Table of Contents](#table-of-contents)

### 6.2 Page Controller

**Overview.** An object that handles a request for **one specific page or action** on a site. One input controller per logical page.

**.NET equivalent.** **Razor Pages**: each `.cshtml` page has its own `PageModel` with `OnGet`/`OnPost` handlers.

**Use when:** form-centric server-rendered screens (back-office admin, stock adjustments, settings pages).
**Avoid when:** many pages share heavy flow logic; consider an Application Controller (6.7).

```csharp
// Patterns/Web/PageController.cs  (code-behind of Pages/Stock/Adjust.cshtml)
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Erp.Patterns.PageController;

public sealed class AdjustInput
{
    [Required, StringLength(32)] public string Sku { get; set; } = "";
    [Range(-10_000, 10_000)] public int Delta { get; set; }
    [Required, StringLength(100)] public string Reason { get; set; } = "";
}

// One controller for one page: GET shows the form, POST processes it.
public sealed class AdjustModel(ErpDb db, TimeProvider clock) : PageModel
{
    [BindProperty] public AdjustInput Input { get; set; } = new();
    [TempData] public string? Message { get; set; }

    public void OnGet(string? sku) => Input.Sku = sku ?? "";

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid) return Page();

        var product = await db.Products.SingleOrDefaultAsync(p => p.Sku == Input.Sku, ct);
        if (product is null)
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Sku)}", "Unknown SKU.");
            return Page();
        }

        product.QuantityOnHand += Input.Delta;
        db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id, Quantity = Input.Delta, Reason = Input.Reason, OccurredAt = clock.GetUtcNow(),
        });
        await db.SaveChangesAsync(ct);

        Message = $"{product.Sku} is now {product.QuantityOnHand}.";
        return RedirectToPage(new { sku = product.Sku });     // Post/Redirect/Get
    }
}
```

```cshtml
@* Pages/Stock/Adjust.cshtml *@
@page
@model Erp.Patterns.PageController.AdjustModel
@{ ViewData["Title"] = "Adjust stock"; }

@if (Model.Message is not null) { <p class="ok">@Model.Message</p> }

<form method="post">
    <label asp-for="Input.Sku"></label> <input asp-for="Input.Sku" />
    <label asp-for="Input.Delta"></label> <input asp-for="Input.Delta" />
    <label asp-for="Input.Reason"></label> <input asp-for="Input.Reason" />
    <span asp-validation-for="Input"></span>
    <button type="submit">Save</button>
</form>
```

**Pitfalls.** Returning `Page()` after a successful POST (refresh re-submits); omit `@addTagHelper` and the `<form>` loses its antiforgery token (see `_ViewImports.cshtml` in 6.6).

[↑ Back to Table of Contents](#table-of-contents)

### 6.3 Front Controller

**Overview.** A single handler for all requests that runs common behavior (auth, logging, i18n) and then dispatches to the specific command.

**.NET equivalent.** **The ASP.NET Core pipeline itself**: Kestrel hands every request to one middleware pipeline; `UseRouting` + endpoint routing dispatch to the handler. Common behavior is middleware (global) or **route groups with endpoint filters** (per area). Middleware and endpoint filters are also the Intercepting Filter / Chain of Responsibility patterns.

**Use when:** always, implicitly. Put cross-cutting concerns in the pipeline, not in each endpoint.
**Avoid when:** don't write your own "dispatcher" endpoint (`/api/execute?command=...`); routing already does it.

```csharp
// Patterns/Web/FrontController.cs
using System.Diagnostics;

namespace Erp.Patterns.FrontController;

public static class ErpApi
{
    // Shared behavior is declared once on the group; routing dispatches to each handler.
    public static IEndpointRouteBuilder MapErpApi(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api/v1")
            .RequireAuthorization()
            .AddEndpointFilter<TimingFilter>()
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        var products = api.MapGroup("/products").WithTags("Products");
        products.MapGet("/{sku}", async Task<Results<Ok<Product>, NotFound>> (string sku, ErpDb db, CancellationToken ct) =>
            await db.Products.AsNoTracking().SingleOrDefaultAsync(p => p.Sku == sku, ct) is { } p
                ? TypedResults.Ok(p)
                : TypedResults.NotFound());

        return app;
    }
}

// Runs around every endpoint of the group (Intercepting Filter / Chain of Responsibility).
public sealed class TimingFilter(ILogger<TimingFilter> log) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext ctx, EndpointFilterDelegate next)
    {
        var start = Stopwatch.GetTimestamp();
        var result = await next(ctx);
        log.LogInformation("{Method} {Path} by {User} took {Elapsed:0.0} ms",
            ctx.HttpContext.Request.Method, ctx.HttpContext.Request.Path,
            ctx.HttpContext.User.Identity?.Name ?? "anonymous",
            Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        return result;
    }
}
```

**Pitfalls.** Middleware order (authentication before authorization, exception handler first). Filters created with `AddEndpointFilter<T>()` are built once per endpoint, so inject only singletons in their constructor and resolve scoped services from `ctx.HttpContext.RequestServices`.

[↑ Back to Table of Contents](#table-of-contents)

### 6.4 Template View

**Overview.** Render information into HTML by embedding markers in an HTML page.

**.NET equivalent.** **Razor**: `.cshtml` views/pages and `.razor` components. A minimal API can render a Razor component directly with `RazorComponentResult<T>` (.NET 8+), useful for server-rendered reports, emails or printable pages next to a JSON API.

**Use when:** HTML output: back-office pages, printable pick lists, HTML emails.
**Avoid when:** the client is an SPA; return JSON and let Angular templates (also Template View) render it.

```razor
@* Components/LowStockReport.razor *@
@using Erp.Patterns.TemplateView

<h1>Low stock (@Items.Count)</h1>
<table>
    <thead><tr><th>SKU</th><th>Name</th><th>On hand</th><th>Reorder at</th></tr></thead>
    <tbody>
        @foreach (var row in Items)
        {
            <tr class="@(row.OnHand == 0 ? "out-of-stock" : null)">
                <td>@row.Sku</td><td>@row.Name</td><td>@row.OnHand</td><td>@row.ReorderLevel</td>
            </tr>
        }
    </tbody>
</table>

@code {
    [Parameter, EditorRequired] public IReadOnlyList<LowStockRow> Items { get; set; } = [];
}
```

```csharp
// Patterns/Web/TemplateView.cs
using Erp.Patterns.Components;

namespace Erp.Patterns.TemplateView;

public sealed record LowStockRow(string Sku, string Name, int OnHand, int ReorderLevel);

public static class ReportEndpoints
{
    // Requires builder.Services.AddRazorComponents().
    public static IEndpointRouteBuilder MapReports(this IEndpointRouteBuilder app)
    {
        app.MapGet("/reports/low-stock", async (ErpDb db, CancellationToken ct) =>
        {
            var rows = await db.Products.AsNoTracking()
                .Where(p => p.IsActive && p.QuantityOnHand <= p.ReorderLevel)
                .OrderBy(p => p.QuantityOnHand)
                .Select(p => new LowStockRow(p.Sku, p.Name, p.QuantityOnHand, p.ReorderLevel))
                .ToListAsync(ct);

            return new RazorComponentResult<LowStockReport>(new { Items = rows });
        });
        return app;
    }
}
```

**Pitfalls.** Logic in templates (queries, calculations); `@Html.Raw` on user data (XSS). Razor HTML-encodes by default: keep it that way.

[↑ Back to Table of Contents](#table-of-contents)

### 6.5 Transform View

**Overview.** A view that processes domain data **element by element** and transforms it into output (HTML, XML, JSON), instead of filling a template.

**.NET equivalent.** XSLT (`XslCompiledTransform`) for XML-to-XML/HTML; LINQ to XML functional construction; `System.Text.Json` serialization with custom converters. In ERP integrations this is how you produce e-invoices (UBL, CFDI), EDI messages and supplier feeds.

**Use when:** output is XML/JSON in a format dictated by someone else; one source must produce several formats.
**Avoid when:** HTML pages for people (Template View is easier to read and design).

```csharp
// Patterns/Web/TransformView.cs
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace Erp.Patterns.TransformView;

public sealed record InvoiceLine(string Sku, int Quantity, decimal UnitPrice);
public sealed record InvoiceData(string Number, DateOnly Date, string CustomerTaxId, IReadOnlyList<InvoiceLine> Lines);

public static class InvoiceTransforms
{
    // Element-by-element transform of domain data into a supplier's XML format.
    public static XDocument ToPartnerXml(InvoiceData invoice) =>
        new(new XElement("Invoice",
            new XAttribute("number", invoice.Number),
            new XAttribute("date", invoice.Date.ToString("yyyy-MM-dd")),
            new XElement("Buyer", new XAttribute("taxId", invoice.CustomerTaxId)),
            new XElement("Lines", invoice.Lines.Select(l =>
                new XElement("Line",
                    new XAttribute("sku", l.Sku),
                    new XAttribute("qty", l.Quantity),
                    new XAttribute("amount", (l.Quantity * l.UnitPrice).ToString("0.00")))))));

    // A second step with XSLT: same XML, different output (e.g. an HTML preview), no C# change.
    public static string ApplyXslt(XDocument source, string xsltPath)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xsltPath);
        using var reader = source.CreateReader();
        using var output = new StringWriter();
        using (var writer = XmlWriter.Create(output, xslt.OutputSettings))
            xslt.Transform(reader, writer);
        return output.ToString();
    }
}
```

**Pitfalls.** Loading an `XslCompiledTransform` per request (compile once, cache as singleton: it is thread-safe after `Load`); culture-dependent number formatting in XML (`ToString` with invariant formats).

[↑ Back to Table of Contents](#table-of-contents)

### 6.6 Two Step View

**Overview.** Turn domain data into HTML in two steps: first a **logical page** (content without global layout), then a second step that renders it into the final HTML with the site-wide layout.

**.NET equivalent.** **Razor layouts**: each view/page renders its content, then `_Layout.cshtml` wraps it (`@RenderBody()`, sections). Blazor uses `@layout` / `MainLayout.razor`. In Angular, the app shell plus `<router-outlet>`.

**Use when:** any multi-page site that needs a consistent look and the ability to change it globally.
**Avoid when:** single-page outputs (one email template) where a layout adds nothing.

```cshtml
@* Views/Shared/_Layout.cshtml: step two, applied to every page *@
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <title>@ViewData["Title"] · ERP</title>
    <link rel="stylesheet" href="~/css/erp.css" asp-append-version="true" />
</head>
<body>
    <header><nav><a href="/">ERP</a> · <a href="/stock/adjust">Adjust stock</a></nav></header>
    <main>@RenderBody()</main>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

```cshtml
@* Views/_ViewImports.cshtml and Pages/_ViewImports.cshtml: enable tag helpers *@
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

```cshtml
@* Views/_ViewStart.cshtml and Pages/_ViewStart.cshtml: every page goes through step two *@
@{ Layout = "_Layout"; }
```

**Pitfalls.** Business data in the layout (query it in a view component, not in `_Layout`); forgetting `_ViewStart` in `Pages/` so Razor Pages render without layout.

[↑ Back to Table of Contents](#table-of-contents)

### 6.7 Application Controller

**Overview.** A centralized point for handling **screen navigation and the flow** of an application: given the current state and input, it decides which command runs and which view comes next.

**.NET equivalent.** No framework type. Typically a state machine class used by endpoints (server-driven wizards) or the Angular router guards/state (client-driven). Workflow engines (Elsa, Temporal) are the heavy version.

**Use when:** multi-step processes whose next step depends on data: goods receipt, returns (RMA), month-end close, onboarding.
**Avoid when:** linear forms: hard-code the next page.

```csharp
// Patterns/Web/ApplicationController.cs
namespace Erp.Patterns.ApplicationController;

public enum ReceiptStep { ScanPurchaseOrder, CountItems, QualityCheck, PutAway, Done }

public sealed record ReceiptState(ReceiptStep Step, bool HasDiscrepancy, bool RequiresInspection);

// The flow rules in one place, unit-testable, independent of HTTP and UI.
public static class GoodsReceiptFlow
{
    public static ReceiptStep Next(ReceiptState s) => s.Step switch
    {
        ReceiptStep.ScanPurchaseOrder => ReceiptStep.CountItems,
        ReceiptStep.CountItems when s.HasDiscrepancy || s.RequiresInspection => ReceiptStep.QualityCheck,
        ReceiptStep.CountItems => ReceiptStep.PutAway,
        ReceiptStep.QualityCheck => ReceiptStep.PutAway,
        _ => ReceiptStep.Done,
    };

    public static string ViewFor(Guid receiptId, ReceiptStep step) => step switch
    {
        ReceiptStep.Done => $"/receipts/{receiptId}/summary",
        _ => $"/receipts/{receiptId}/{step.ToString().ToLowerInvariant()}",
    };
}

public sealed record NextStep(ReceiptStep Step, string View);

public static class ReceiptFlowEndpoints
{
    // The Angular app posts the current state; the server says where to go next.
    public static IEndpointRouteBuilder MapReceiptFlow(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/receipts/{id:guid}/advance", (Guid id, ReceiptState state) =>
        {
            var next = GoodsReceiptFlow.Next(state);
            return TypedResults.Ok(new NextStep(next, GoodsReceiptFlow.ViewFor(id, next)));
        });
        return app;
    }
}
```

**Pitfalls.** Trusting the client's state blindly: in production, load the receipt's state from the database and only accept the user's *input* from the request.

[↑ Back to Table of Contents](#table-of-contents)

### 6.8 Checklist: web presentation

- [ ] Cross-cutting concerns are middleware or group-level endpoint filters, not repeated per endpoint
- [ ] Views receive view models/DTOs, never EF entities
- [ ] Razor pages use Post/Redirect/Get and tag helpers (antiforgery)
- [ ] Data-dependent multi-step flows are in one testable flow class

[↑ Back to Table of Contents](#table-of-contents)

---

## 7. Distribution patterns

What changes when a call crosses a process boundary (Angular → API, API → another service): every call costs a network round-trip, so interfaces must be **coarse-grained** and carry **data, not behavior**.

[↑ Back to Table of Contents](#table-of-contents)

### 7.1 Remote Facade

**Overview.** A coarse-grained facade over fine-grained objects, to make calls across the network efficient. One remote call does what would otherwise be many.

**.NET equivalent.** Task-oriented API endpoints (one call per screen or use case), a **BFF (Backend for Frontend)** for the Angular app, batch endpoints, gRPC services for service-to-service.

**Use when:** a screen needs data from several entities; the client would otherwise make N calls; mobile or high-latency clients.
**Avoid when:** in-process code: fine-grained objects are fine there. Don't put domain logic in the facade; it only aggregates and translates.

```csharp
// Patterns/Distribution/RemoteFacade.cs
namespace Erp.Patterns.RemoteFacade;

public sealed record MovementDto(int Quantity, string Reason, DateTimeOffset At);

public sealed record ProductOverview(
    string Sku, string Name, decimal UnitPrice, int OnHand, bool NeedsReorder,
    IReadOnlyList<MovementDto> RecentMovements);

public sealed record StockAdjustment(string Sku, int Delta, string Reason);
public sealed record AdjustmentResult(string Sku, bool Applied, int? OnHand, string? Error);

public static class InventoryFacade
{
    public static IEndpointRouteBuilder MapInventoryFacade(this IEndpointRouteBuilder app)
    {
        // One call for the whole product screen instead of /products/{sku} + /movements?sku=... + /reorder-status.
        app.MapGet("/api/products/{sku}/overview",
            async Task<Results<Ok<ProductOverview>, NotFound>> (string sku, ErpDb db, CancellationToken ct) =>
            {
                var overview = await db.Products.AsNoTracking()
                    .Where(p => p.Sku == sku)
                    .Select(p => new ProductOverview(
                        p.Sku, p.Name, p.UnitPrice, p.QuantityOnHand, p.QuantityOnHand <= p.ReorderLevel,
                        db.StockMovements.Where(m => m.ProductId == p.Id)
                            .OrderByDescending(m => m.OccurredAt).Take(10)
                            .Select(m => new MovementDto(m.Quantity, m.Reason, m.OccurredAt))
                            .ToList()))
                    .SingleOrDefaultAsync(ct);
                return overview is null ? TypedResults.NotFound() : TypedResults.Ok(overview);
            });

        // One call for a whole stock count sheet instead of one PUT per line.
        app.MapPost("/api/stock/adjustments/batch", async (
            IReadOnlyList<StockAdjustment> batch, ErpDb db, TimeProvider clock, CancellationToken ct) =>
        {
            var skus = batch.Select(a => a.Sku).Distinct().ToList();
            var products = await db.Products.Where(p => skus.Contains(p.Sku)).ToDictionaryAsync(p => p.Sku, ct);
            var now = clock.GetUtcNow();
            var results = new List<AdjustmentResult>(batch.Count);

            foreach (var a in batch)
            {
                if (!products.TryGetValue(a.Sku, out var p))
                {
                    results.Add(new AdjustmentResult(a.Sku, false, null, "Unknown SKU"));
                    continue;
                }
                p.QuantityOnHand += a.Delta;
                db.StockMovements.Add(new StockMovement
                {
                    ProductId = p.Id, Quantity = a.Delta, Reason = a.Reason, OccurredAt = now,
                });
                results.Add(new AdjustmentResult(a.Sku, true, p.QuantityOnHand, null));
            }

            await db.SaveChangesAsync(ct);     // one round-trip to the client, one transaction
            return TypedResults.Ok(results);
        });

        return app;
    }
}
```

**Pitfalls.** "Chatty" APIs that mirror tables one-to-one; facades that grow business rules; unbounded batch sizes (validate a maximum).

[↑ Back to Table of Contents](#table-of-contents)

### 7.2 Data Transfer Object

**Overview.** An object that carries data between processes to reduce the number of calls. It has no behavior and is shaped for the **consumer**, not the domain.

**.NET equivalent.** **`record` types** serialized with `System.Text.Json`, produced by LINQ projections or explicit mapping methods. `JsonSerializerContext` (source generation) for speed and Native AOT. In .NET 10, minimal APIs validate DTOs with Data Annotations after `builder.Services.AddValidation()`.

**Use when:** every API boundary. Never serialize EF entities directly.
**Avoid when:** in-process calls between layers that share the same model; mapping there is pure overhead.

```csharp
// Patterns/Distribution/Dto.cs
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erp.Patterns.Dto;

// Output DTO: shaped for the Angular product list, not for the table.
public sealed record ProductDto(string Sku, string Name, decimal UnitPrice, int Available, bool LowStock);

// Input DTO: only what the client may set. No Id, no RowVersion, no QuantityOnHand.
public sealed record CreateProductDto(
    [Required, StringLength(32)] string Sku,
    [Required, StringLength(200)] string Name,
    [Range(0, 1_000_000)] decimal UnitPrice,
    [Range(0, 100_000)] int ReorderLevel);

public static class ProductMapping
{
    // As an expression: EF translates it, so only these columns are selected.
    public static readonly Expression<Func<Product, ProductDto>> ToDto =
        p => new ProductDto(p.Sku, p.Name, p.UnitPrice, p.QuantityOnHand, p.QuantityOnHand <= p.ReorderLevel);

    // Same mapping for objects already in memory, compiled once.
    private static readonly Func<Product, ProductDto> Compiled = ToDto.Compile();
    public static ProductDto AsDto(this Product p) => Compiled(p);

    public static Product ToEntity(this CreateProductDto dto) => new()
    {
        Sku = dto.Sku.Trim().ToUpperInvariant(),
        Name = dto.Name.Trim(),
        UnitPrice = dto.UnitPrice,
        ReorderLevel = dto.ReorderLevel,
    };
}

// Source-generated serializer metadata: no reflection at runtime, AOT-friendly.
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ProductDto))]
[JsonSerializable(typeof(List<ProductDto>))]
[JsonSerializable(typeof(CreateProductDto))]
public partial class ErpJsonContext : JsonSerializerContext;

public static class ProductDtoEndpoints
{
    public static IEndpointRouteBuilder MapProductDtos(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/catalog", async (ErpDb db, CancellationToken ct) =>
            TypedResults.Ok(await db.Products.AsNoTracking().OrderBy(p => p.Sku)
                .Select(ProductMapping.ToDto).ToListAsync(ct)));

        app.MapPost("/api/catalog", async (CreateProductDto dto, ErpDb db, CancellationToken ct) =>
        {
            var product = dto.ToEntity();
            db.Products.Add(product);
            await db.SaveChangesAsync(ct);
            return TypedResults.Created($"/api/catalog/{product.Sku}", product.AsDto());
        });

        return app;
    }
}
```

**Pitfalls.** Returning entities (over-posting, leaking columns, serializer cycles); one DTO reused for input and output (clients can then "set" server-owned fields); reflection-based mappers hiding mistakes until runtime. If you want a library, prefer a source generator such as Mapperly; AutoMapper moved to a commercial license in 2025.

[↑ Back to Table of Contents](#table-of-contents)

### 7.3 Checklist: distribution

- [ ] Endpoints are designed per screen/use case, not per table
- [ ] Batch endpoints exist where clients would loop, with a maximum size
- [ ] Every boundary uses records as DTOs; separate input and output DTOs
- [ ] DTO mapping is a LINQ projection or an explicit method

[↑ Back to Table of Contents](#table-of-contents)

---

## 8. Offline concurrency patterns

A *business* transaction (open a purchase order, edit it for ten minutes, save) spans several *system* (database) transactions. Database locks cannot be held while a user thinks, so these patterns protect data **between** requests.

| Pattern | Conflict handling | Cost | Typical ERP use |
|---|---|---|---|
| Optimistic Offline Lock | Detect at save, reject the loser | Low | Default for all edits |
| Pessimistic Offline Lock | Prevent: only one editor at a time | Lock table, expiry, UX | Long edits where losing work is expensive (BOMs, price lists) |
| Coarse-Grained Lock | One lock/version for a whole aggregate | Low | Orders + lines, BOM + components |
| Implicit Lock | Framework applies the lock automatically | One-time setup | Enforcing the above consistently |

[↑ Back to Table of Contents](#table-of-contents)

### 8.1 Optimistic Offline Lock

**Overview.** Detect a conflict between concurrent business transactions by checking, at commit time, that the data has not changed since it was read; if it has, roll back.

**.NET equivalent.** EF Core **concurrency tokens**: a SQL Server `rowversion` column (`IsRowVersion()`). EF adds `WHERE RowVersion = @original` to the `UPDATE`/`DELETE` and throws `DbUpdateConcurrencyException` if no row matched. Over HTTP, carry the version as an **ETag** and require **`If-Match`** on writes, answering **412 Precondition Failed** on conflict.

**Use when:** default for every editable entity. Conflicts are rare and cheap to retry.
**Avoid when:** conflicts are frequent and redoing the work is expensive. Use a pessimistic lock then.

```csharp
// Patterns/Concurrency/OptimisticOfflineLock.cs
using Microsoft.AspNetCore.Mvc;

namespace Erp.Patterns.OptimisticLock;

public sealed record ProductEditDto(string Name, decimal UnitPrice);

public static class ProductEditEndpoints
{
    public static IEndpointRouteBuilder MapProductEditing(this IEndpointRouteBuilder app)
    {
        // GET returns the current version as an ETag.
        app.MapGet("/api/products/{sku}/edit",
            async Task<Results<Ok<ProductEditDto>, NotFound>> (string sku, ErpDb db, HttpContext http, CancellationToken ct) =>
            {
                var p = await db.Products.AsNoTracking().SingleOrDefaultAsync(x => x.Sku == sku, ct);
                if (p is null) return TypedResults.NotFound();
                http.Response.Headers.ETag = ETags.From(p.RowVersion);
                return TypedResults.Ok(new ProductEditDto(p.Name, p.UnitPrice));
            });

        // PUT must send back the version it read; EF checks it in the UPDATE's WHERE clause.
        app.MapPut("/api/products/{sku}",
            async Task<Results<NoContent, NotFound, ProblemHttpResult>> (
                string sku, ProductEditDto dto, [FromHeader(Name = "If-Match")] string? ifMatch,
                ErpDb db, CancellationToken ct) =>
            {
                if (ETags.TryParse(ifMatch) is not { } expectedVersion)
                    return TypedResults.Problem(statusCode: StatusCodes.Status428PreconditionRequired,
                        title: "Send the If-Match header with the ETag you received.");

                var p = await db.Products.SingleOrDefaultAsync(x => x.Sku == sku, ct);
                if (p is null) return TypedResults.NotFound();

                db.Entry(p).Property(x => x.RowVersion).OriginalValue = expectedVersion;   // the version the user saw
                p.Name = dto.Name;
                p.UnitPrice = dto.UnitPrice;

                try
                {
                    await db.SaveChangesAsync(ct);   // UPDATE ... WHERE Id = @id AND RowVersion = @expected
                    return TypedResults.NoContent();
                }
                catch (DbUpdateConcurrencyException)
                {
                    return TypedResults.Problem(statusCode: StatusCodes.Status412PreconditionFailed,
                        title: "This product was changed by someone else. Reload it and apply your change again.");
                }
            });

        return app;
    }
}

public static class ETags
{
    public static string From(byte[] version) => $"\"{Convert.ToBase64String(version)}\"";

    public static byte[]? TryParse(string? header)
    {
        if (string.IsNullOrWhiteSpace(header)) return null;
        var value = header.Trim().Trim('"');
        var buffer = new byte[value.Length];
        return Convert.TryFromBase64String(value, buffer, out var written) ? buffer[..written] : null;
    }
}
```

**Pitfalls.** Loading the entity and saving it in the same request *without* setting the original version from the client (you then only detect conflicts within those few milliseconds, not during the user's edit). Swallowing `DbUpdateConcurrencyException` and retrying blindly (that is "last write wins" again). In Angular, store the `ETag` with the form and send it back.

[↑ Back to Table of Contents](#table-of-contents)

### 8.2 Pessimistic Offline Lock

**Overview.** Prevent conflicts by allowing only one business transaction at a time to access data: acquire a lock **before** the user starts editing.

**.NET equivalent.** No built-in type. Implement a **lock table** with an owner and an expiry, acquired atomically through the primary key. (`sp_getapplock` and `UPDLOCK` hints are *database* locks: they only live as long as one transaction, so they don't fit edits that span requests.)

**Use when:** long, expensive edits where a rejected save would lose significant work (a 300-line bill of materials, a yearly price list).
**Avoid when:** short edits: optimistic locking is simpler and has no "stuck lock" problem.

```csharp
// Patterns/Concurrency/PessimisticOfflineLock.cs
namespace Erp.Patterns.PessimisticLock;

public sealed class EditLock
{
    public required string ResourceKey { get; init; }       // e.g. "bom:4711"
    public required string Owner { get; set; }              // user id
    public DateTimeOffset ExpiresAt { get; set; }
}

public class LockDb(DbContextOptions<LockDb> options) : DbContext(options)
{
    public DbSet<EditLock> EditLocks => Set<EditLock>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<EditLock>(e =>
        {
            e.HasKey(l => l.ResourceKey);                    // uniqueness = the lock
            e.Property(l => l.ResourceKey).HasMaxLength(100);
            e.Property(l => l.Owner).HasMaxLength(100);
        });
}

public sealed class EditLockManager(LockDb db, TimeProvider clock)
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(15);

    public async Task<bool> TryAcquireAsync(string resourceKey, string owner, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var expires = now + Ttl;

        // 1. Extend our own lock, or take over an expired one, in one atomic UPDATE.
        var updated = await db.EditLocks
            .Where(l => l.ResourceKey == resourceKey && (l.Owner == owner || l.ExpiresAt < now))
            .ExecuteUpdateAsync(s => s.SetProperty(l => l.Owner, owner).SetProperty(l => l.ExpiresAt, expires), ct);
        if (updated == 1) return true;

        // 2. No row yet: INSERT. If two users race, the primary key lets only one succeed.
        db.EditLocks.Add(new EditLock { ResourceKey = resourceKey, Owner = owner, ExpiresAt = expires });
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return false;                                    // someone else holds a live lock
        }
    }

    public Task<int> ReleaseAsync(string resourceKey, string owner, CancellationToken ct) =>
        db.EditLocks.Where(l => l.ResourceKey == resourceKey && l.Owner == owner).ExecuteDeleteAsync(ct);

    // Writes must check that the caller still holds the lock (it may have expired and been taken).
    public Task<bool> IsHeldByAsync(string resourceKey, string owner, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        return db.EditLocks.AnyAsync(l => l.ResourceKey == resourceKey && l.Owner == owner && l.ExpiresAt >= now, ct);
    }
}
```

**Pitfalls.** Locks without expiry (users close the tab and the record stays locked); not re-checking the lock on save; no "who has it?" information for the UI; no admin override.

[↑ Back to Table of Contents](#table-of-contents)

### 8.3 Coarse-Grained Lock

**Overview.** Lock a set of related objects with **a single lock**, typically the aggregate root's version, so editing any part of the aggregate conflicts with any other edit of it.

**.NET equivalent.** A `rowversion` on the **aggregate root only**, plus a rule that every change inside the aggregate also updates the root row (so the root's version check runs).

**Use when:** aggregates edited as a unit: purchase order + lines, BOM + components, price list + entries.
**Avoid when:** children are edited independently by different people all day (you would create false conflicts); give them their own version.

```csharp
// Patterns/Concurrency/CoarseGrainedLock.cs
namespace Erp.Patterns.CoarseGrainedLock;

public sealed class PoLine
{
    public required string Sku { get; init; }
    public int Quantity { get; internal set; }
}

public sealed class PurchaseOrder
{
    private readonly List<PoLine> _lines = [];

    public int Id { get; private set; }
    public required string SupplierName { get; init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public byte[] Version { get; private set; } = [];       // ONE version for the whole aggregate
    public IReadOnlyList<PoLine> Lines => _lines;

    public void AddLine(string sku, int quantity, DateTimeOffset now)
    {
        _lines.Add(new PoLine { Sku = sku, Quantity = quantity });
        Touch(now);
    }

    public void ChangeQuantity(string sku, int quantity, DateTimeOffset now)
    {
        _lines.Single(l => l.Sku == sku).Quantity = quantity;
        Touch(now);
    }

    // Changing only a line would UPDATE only the line row. Touching the root makes EF also UPDATE
    // the PurchaseOrders row, whose WHERE Version = @original protects the whole aggregate.
    private void Touch(DateTimeOffset now) => UpdatedAt = now;
}

public class PurchasingLockDb(DbContextOptions<PurchasingLockDb> options) : DbContext(options)
{
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<PurchaseOrder>(e =>
        {
            e.Property(o => o.SupplierName).HasMaxLength(200);
            e.Property(o => o.Version).IsRowVersion();
            e.OwnsMany(o => o.Lines, l =>
            {
                l.ToTable("PoLines");
                l.Property(x => x.Sku).HasMaxLength(32);
            });
        });
}
```

**Pitfalls.** A method that changes a child but forgets `Touch` (then nothing protects that change): make child setters `internal`/private so only root methods can change them, or use an Implicit Lock (8.4).

[↑ Back to Table of Contents](#table-of-contents)

### 8.4 Implicit Lock

**Overview.** Let framework or layer-supertype code acquire offline locks automatically, so application developers cannot forget.

**.NET equivalent.** Cross-cutting hooks: an **endpoint filter** that requires `If-Match` on every write in a route group, plus a **`SaveChangesInterceptor`** that applies the client's version to every modified versioned entity. Developers write ordinary handlers; the lock is applied for them.

**Use when:** you adopted optimistic (or pessimistic) locking as a rule and want it enforced everywhere.
**Avoid when:** different endpoints genuinely need different strategies; keep it explicit there.

```csharp
// Patterns/Concurrency/ImplicitLock.cs
using Erp.Patterns.OptimisticLock;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Erp.Patterns.ImplicitLock;

public interface IVersioned
{
    byte[] RowVersion { get; }
}

// Scoped: holds the version the client sent with this request.
public sealed class ClientVersion
{
    public byte[]? Expected { get; set; }
}

// 1. Every write endpoint in the group MUST send If-Match.
public sealed class RequireIfMatchFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext ctx, EndpointFilterDelegate next)
    {
        var http = ctx.HttpContext;
        if (HttpMethods.IsGet(http.Request.Method) || HttpMethods.IsHead(http.Request.Method))
            return await next(ctx);

        if (ETags.TryParse(http.Request.Headers.IfMatch) is not { } version)
            return TypedResults.Problem(statusCode: StatusCodes.Status428PreconditionRequired, title: "If-Match required.");

        http.RequestServices.GetRequiredService<ClientVersion>().Expected = version;   // scoped, per request
        try
        {
            return await next(ctx);
        }
        catch (DbUpdateConcurrencyException)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status412PreconditionFailed, title: "Edited by someone else.");
        }
    }
}

// 2. Before saving, the expected version is applied to every modified versioned entity.
public sealed class ApplyClientVersionInterceptor(ClientVersion version) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        if (version.Expected is { } expected && eventData.Context is { } db)
        {
            foreach (var entry in db.ChangeTracker.Entries<IVersioned>()
                         .Where(e => e.State is EntityState.Modified or EntityState.Deleted))
                entry.Property(e => e.RowVersion).OriginalValue = expected;
        }
        return base.SavingChangesAsync(eventData, result, ct);
    }
}

public static class ImplicitLockSetup
{
    public static IServiceCollection AddImplicitOptimisticLock(this IServiceCollection services)
    {
        services.AddScoped<ClientVersion>();
        services.AddScoped<ApplyClientVersionInterceptor>();
        return services;
    }

    // Usage: app.MapGroup("/api/v2/products").AddEndpointFilter<RequireIfMatchFilter>()
    // and AddDbContext<ErpDb>((sp, o) => o.UseSqlServer(cs)
    //     .AddInterceptors(sp.GetRequiredService<ApplyClientVersionInterceptor>()));
}
```

**Pitfalls.** This simple version assumes **one aggregate per write request** (one expected version). For batch writes, carry a version per item in the DTO. Hidden magic: document the rule in the API's OpenAPI description so client developers know about `If-Match`.

[↑ Back to Table of Contents](#table-of-contents)

### 8.5 Checklist: offline concurrency

- [ ] Every editable entity (or aggregate root) has a `rowversion` concurrency token
- [ ] GET returns an `ETag`; PUT/PATCH/DELETE require `If-Match` and return 412 on conflict
- [ ] Aggregates use one version on the root and touch it on every change
- [ ] Pessimistic locks have expiry, are re-checked on save, and show who holds them
- [ ] The rule is enforced in the pipeline (filter + interceptor), not by memory

[↑ Back to Table of Contents](#table-of-contents)

---

## 9. Session state patterns

Where state that spans several requests of one user lives: the half-filled transfer form, the current picking list, the draft receipt.

| Pattern | Where | Survives server restart / scale-out? | Size | Security |
|---|---|---|---|---|
| Client Session State | Cookie, JWT, URL, browser storage | Yes | Small (cookies ~4 KB) | Must be protected (signed/encrypted) |
| Server Session State | Server memory or distributed cache | Only with a distributed cache | Medium | Server-side |
| Database Session State | Database tables | Yes | Large | Server-side, queryable |

[↑ Back to Table of Contents](#table-of-contents)

### 9.1 Client Session State

**Overview.** Store session state on the client (cookies, hidden fields, URL, tokens).

**.NET equivalent.** Authentication cookies and **JWT claims** (identity, tenant, roles); **Data Protection** (`IDataProtector`) to encrypt and sign anything you put in a cookie; in an SPA, Angular signals/stores and `sessionStorage` for UI state.

**Use when:** small state that the server can always re-validate; stateless, horizontally scaled APIs.
**Avoid when:** large or sensitive data; anything the client must not be able to read (unless encrypted) or change (unless signed).

```csharp
// Patterns/SessionState/ClientSessionState.cs
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace Erp.Patterns.ClientSessionState;

public sealed record DraftLine(string Sku, int Quantity);
public sealed record DraftTransfer(string FromWarehouse, string ToWarehouse, List<DraftLine> Lines);

// Keeps a draft transfer in an encrypted, signed, expiring cookie: the server stays stateless.
public sealed class DraftTransferCookie(IDataProtectionProvider protection)
{
    private const string CookieName = "erp-draft-transfer";
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(8);

    private readonly ITimeLimitedDataProtector _protector =
        protection.CreateProtector("Erp.DraftTransfer.v1").ToTimeLimitedDataProtector();

    public void Save(HttpContext http, DraftTransfer draft) =>
        http.Response.Cookies.Append(CookieName,
            _protector.Protect(JsonSerializer.Serialize(draft), Lifetime),
            new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, MaxAge = Lifetime });

    public DraftTransfer? Load(HttpContext http)
    {
        if (!http.Request.Cookies.TryGetValue(CookieName, out var value)) return null;
        try
        {
            return JsonSerializer.Deserialize<DraftTransfer>(_protector.Unprotect(value));
        }
        catch (CryptographicException)
        {
            return null;          // tampered, expired, or key rotated: treat as no draft
        }
    }

    public void Clear(HttpContext http) => http.Response.Cookies.Delete(CookieName);
}
```

**Pitfalls.** Trusting client state without re-validating it (quantities, prices); cookies over 4 KB; Data Protection keys not persisted/shared across instances (every deploy or extra container invalidates all cookies; use `PersistKeysTo...` in production).

[↑ Back to Table of Contents](#table-of-contents)

### 9.2 Server Session State

**Overview.** Keep session state on the server, keyed by a session id the client holds.

**.NET equivalent.** **`ISession`** (`AddSession` + `UseSession`) on top of `IDistributedCache` (Redis via `AddStackExchangeRedisCache`, or SQL Server). For per-user cached data without a session cookie, `HybridCache` keyed by user id.

**Use when:** server-rendered apps with short-lived, medium-size UI state (a scanning session on a warehouse handheld).
**Avoid when:** a stateless JSON API behind a load balancer (needs a distributed store and sticky behavior); critical data (sessions expire and caches get flushed).

```csharp
// Patterns/SessionState/ServerSessionState.cs
using System.Text.Json;

namespace Erp.Patterns.ServerSessionState;

public sealed record PickingState(Guid OrderId, List<string> ScannedSkus);

// Registration: services.AddDistributedMemoryCache();  // Redis in production
//               services.AddSession(o => { o.IdleTimeout = TimeSpan.FromMinutes(20); o.Cookie.HttpOnly = true; });
//               app.UseSession();   // after UseRouting, before the endpoints
public static class PickingEndpoints
{
    private const string Key = "picking";

    public static IEndpointRouteBuilder MapPicking(this IEndpointRouteBuilder app)
    {
        app.MapPost("/picking/{orderId:guid}/start", async (Guid orderId, HttpContext http) =>
        {
            await http.Session.LoadAsync();                  // async load, avoids blocking on the cache
            Save(http.Session, new PickingState(orderId, []));
            await http.Session.CommitAsync();
            return TypedResults.NoContent();
        });

        app.MapPost("/picking/scan/{sku}", async Task<Results<Ok<PickingState>, Conflict<string>>> (string sku, HttpContext http) =>
        {
            await http.Session.LoadAsync();
            if (Load(http.Session) is not { } state)
                return TypedResults.Conflict("No picking session. Start one first.");

            state.ScannedSkus.Add(sku);
            Save(http.Session, state);
            await http.Session.CommitAsync();
            return TypedResults.Ok(state);
        });

        return app;
    }

    private static PickingState? Load(ISession session) =>
        session.GetString(Key) is { } json ? JsonSerializer.Deserialize<PickingState>(json) : null;

    private static void Save(ISession session, PickingState state) =>
        session.SetString(Key, JsonSerializer.Serialize(state));
}
```

**Pitfalls.** In-memory session with more than one instance (users "lose" state); `ISession` is not locked, so two concurrent requests from the same user overwrite each other; storing large object graphs.

[↑ Back to Table of Contents](#table-of-contents)

### 9.3 Database Session State

**Overview.** Store session data as committed data in the database, often in "pending" or draft tables, separate from the real records until the business transaction completes.

**.NET equivalent.** A **draft entity** (or a `Status = Draft` column) mapped with EF Core, owned by the user, with an expiry and a cleanup job (`BackgroundService` + `ExecuteDeleteAsync`).

**Use when:** long-running or valuable work in progress (a goods receipt counted over an hour, a quote built over days), drafts visible across devices, or anything that must survive restarts.
**Avoid when:** trivial UI state; it adds writes and cleanup work.

```csharp
// Patterns/SessionState/DatabaseSessionState.cs
namespace Erp.Patterns.DatabaseSessionState;

public sealed record DraftReceiptLine(string Sku, int CountedQuantity);

public sealed class DraftGoodsReceipt
{
    public Guid Id { get; set; }
    public required string UserId { get; init; }
    public required string PurchaseOrderNumber { get; init; }
    public List<DraftReceiptLine> Lines { get; set; } = [];
    public DateTimeOffset UpdatedAt { get; set; }
}

public class DraftsDb(DbContextOptions<DraftsDb> options) : DbContext(options)
{
    public DbSet<DraftGoodsReceipt> DraftReceipts => Set<DraftGoodsReceipt>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<DraftGoodsReceipt>(e =>
        {
            e.Property(d => d.UserId).HasMaxLength(100);
            e.Property(d => d.PurchaseOrderNumber).HasMaxLength(20);
            e.HasIndex(d => new { d.UserId, d.PurchaseOrderNumber }).IsUnique();   // one draft per user and PO
            e.HasIndex(d => d.UpdatedAt);
            e.OwnsMany(d => d.Lines, l => l.ToJson());     // draft lines are a blob until posted
        });
}

public sealed class DraftReceiptStore(DraftsDb db, TimeProvider clock)
{
    public async Task SaveAsync(string userId, string poNumber, List<DraftReceiptLine> lines, CancellationToken ct)
    {
        var draft = await db.DraftReceipts.SingleOrDefaultAsync(d => d.UserId == userId && d.PurchaseOrderNumber == poNumber, ct);
        if (draft is null)
        {
            draft = new DraftGoodsReceipt { UserId = userId, PurchaseOrderNumber = poNumber };
            db.DraftReceipts.Add(draft);
        }
        draft.Lines = lines;
        draft.UpdatedAt = clock.GetUtcNow();
        await db.SaveChangesAsync(ct);
    }

    // Called from a BackgroundService once a day.
    public Task<int> PurgeAbandonedAsync(TimeSpan olderThan, CancellationToken ct)
    {
        var cutoff = clock.GetUtcNow() - olderThan;
        return db.DraftReceipts.Where(d => d.UpdatedAt < cutoff).ExecuteDeleteAsync(ct);
    }
}
```

**Pitfalls.** Drafts leaking into real reports (keep them in their own table or filter with a global query filter); no cleanup; posting a draft without re-validating it against current stock.

[↑ Back to Table of Contents](#table-of-contents)

### 9.4 Checklist: session state

- [ ] Identity and small preferences in cookies/JWT; anything stored client-side is signed or encrypted
- [ ] No in-memory session state behind a load balancer; distributed cache if `ISession` is used
- [ ] Valuable work in progress is a draft row with owner, expiry and cleanup
- [ ] All session data is re-validated when the business transaction is committed

[↑ Back to Table of Contents](#table-of-contents)

---

## 10. Base patterns

Small building blocks used by all the patterns above.

[↑ Back to Table of Contents](#table-of-contents)

### 10.1 Gateway

**Overview.** An object that encapsulates access to an **external system or resource** behind an interface in your own terms.

**.NET equivalent.** A **typed `HttpClient`** registered with `AddHttpClient<TInterface, TImplementation>()` plus a resilience handler; SDK wrappers (Azure Blob, SMTP) hidden behind your own interface. Details of `IHttpClientFactory` and Options: [dotnet-backend.md 1.2](dotnet-backend.md#ihttpclientfactory-and-the-options-pattern).

**Use when:** every call to something you don't own: supplier APIs, payment, tax, shipping carriers, e-invoicing.
**Avoid when:** wrapping your own in-process code "just in case".

```csharp
// Patterns/Base/Gateway.cs
using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.Extensions.Options;

namespace Erp.Patterns.Gateway;

public sealed record SupplierQuote(string SupplierSku, decimal UnitCost, string Currency, int LeadTimeDays);

// The interface speaks ERP language; nothing about HTTP leaks out.
public interface ISupplierCatalog
{
    Task<SupplierQuote?> GetQuoteAsync(string supplierSku, int quantity, CancellationToken ct);
}

public sealed class SupplierApiOptions
{
    public const string Section = "SupplierApi";
    [Required, Url] public string BaseUrl { get; set; } = "";
    [Required] public string ApiKey { get; set; } = "";
}

public sealed class SupplierCatalogClient(HttpClient http) : ISupplierCatalog
{
    public async Task<SupplierQuote?> GetQuoteAsync(string supplierSku, int quantity, CancellationToken ct)
    {
        using var response = await http.GetAsync(
            $"v2/quotes?sku={Uri.EscapeDataString(supplierSku)}&qty={quantity}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SupplierQuote>(ct);
    }
}

public static class SupplierGatewaySetup
{
    public static IServiceCollection AddSupplierGateway(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<SupplierApiOptions>()
            .Bind(config.GetSection(SupplierApiOptions.Section))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<ISupplierCatalog, SupplierCatalogClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<SupplierApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.DefaultRequestHeaders.Add("X-Api-Key", options.ApiKey);
            })
            .AddStandardResilienceHandler();      // retries, timeouts, circuit breaker (Microsoft.Extensions.Http.Resilience)

        return services;
    }
}
```

**Pitfalls.** `new HttpClient()` per call (socket exhaustion); typed clients captured in singletons (DNS changes ignored); retrying non-idempotent POSTs.

[↑ Back to Table of Contents](#table-of-contents)

### 10.2 Mapper

**Overview.** An object that sets up communication between two independent objects, so that **neither knows about the other** (and neither knows about the mapper).

**.NET equivalent.** Explicit mapping classes/extension methods between layers: gateway type → domain object, entity → DTO. Source generators (**Mapperly**) produce the same code at compile time. (Data Mapper, 2.4, is the specialized database version.)

**Use when:** two models evolve independently (supplier API model vs your domain; public DTO vs entity).
**Avoid when:** both sides are your own and identical; you are copying fields for nothing.

```csharp
// Patterns/Base/Mapper.cs
using Erp.Patterns.Gateway;

namespace Erp.Patterns.Mapper;

// Domain type: knows nothing about the supplier API.
public sealed record PurchaseSuggestion(string Sku, int Quantity, decimal EstimatedCost, DateOnly ExpectedArrival);

// The mapper is the only place that knows both shapes.
public static class SupplierQuoteMapper
{
    public static PurchaseSuggestion ToSuggestion(this SupplierQuote quote, string ourSku, int quantity, DateOnly today)
    {
        if (quote.Currency != "USD")
            throw new NotSupportedException($"Convert {quote.Currency} with IExchangeRates first (section 10.4).");

        return new PurchaseSuggestion(
            Sku: ourSku,
            Quantity: quantity,
            EstimatedCost: Math.Round(quote.UnitCost * quantity, 2),
            ExpectedArrival: today.AddDays(quote.LeadTimeDays));
    }
}
```

**Pitfalls.** Reflection-based auto-mappers that silently skip renamed properties; mapping logic spread across controllers. One mapper per boundary, covered by a unit test.

[↑ Back to Table of Contents](#table-of-contents)

### 10.3 Layer Supertype

**Overview.** A type that acts as the **supertype for all types in its layer**, holding behavior they all share.

**.NET equivalent.** An abstract `Entity`/`AggregateRoot` base class (id, audit fields, domain events), `ControllerBase`/`PageModel`, a base `DbContext`. EF Core interceptors can then work on "every entity" through the supertype.

**Use when:** genuinely shared behavior: audit stamps, domain events, soft delete.
**Avoid when:** deep hierarchies or base classes full of optional helpers; prefer interfaces (`IAuditable`) and composition.

```csharp
// Patterns/Base/LayerSupertype.cs
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Erp.Patterns.LayerSupertype;

public interface IDomainEvent;

// Supertype of every entity in the domain layer.
public abstract class Entity
{
    private readonly List<IDomainEvent> _events = [];

    public Guid Id { get; protected set; }
    public DateTimeOffset CreatedAt { get; internal set; }
    public DateTimeOffset? UpdatedAt { get; internal set; }
    public IReadOnlyList<IDomainEvent> DomainEvents => _events;

    protected void Raise(IDomainEvent domainEvent) => _events.Add(domainEvent);
    public void ClearDomainEvents() => _events.Clear();
}

public sealed record PriceChanged(Guid ProductId, decimal OldPrice, decimal NewPrice) : IDomainEvent;

public sealed class PricedItem : Entity
{
    public required string Sku { get; init; }
    public decimal Price { get; private set; }

    public void ChangePrice(decimal newPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(newPrice);
        if (newPrice == Price) return;
        Raise(new PriceChanged(Id, Price, newPrice));
        Price = newPrice;
    }
}

// Works for EVERY entity because they share the supertype.
public sealed class AuditInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow();
        foreach (var entry in eventData.Context!.ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedAt = now;
            if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = now;
        }
        return base.SavingChangesAsync(eventData, result, ct);
    }
}

public class PricingDb(DbContextOptions<PricingDb> options) : DbContext(options)
{
    public DbSet<PricedItem> Items => Set<PricedItem>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<PricedItem>(e =>
        {
            e.Ignore(i => i.DomainEvents);
            e.Property(i => i.Sku).HasMaxLength(32);
            e.Property(i => i.Price).HasPrecision(18, 2);
        });
}
```

**Pitfalls.** Mapping the base class as an EF entity by accident (it becomes a TPH root): keep it abstract and not exposed as a `DbSet`. "God" base classes.

[↑ Back to Table of Contents](#table-of-contents)

### 10.4 Separated Interface

**Overview.** Define an interface in one package and its implementation in **another**, so the package that uses it does not depend on the implementation.

**.NET equivalent.** An interface in the Domain/Application project, implemented in an Infrastructure project, wired in the composition root (`Program.cs`). The project references enforce the direction: Infrastructure → Domain, never the reverse. This is the core of Clean/Hexagonal architecture.

**Use when:** the domain needs something from infrastructure (exchange rates, clock, email, file storage) but must not reference it.
**Avoid when:** one project, one implementation, no testing need: an interface per class is noise.

```text
Erp.Domain          (no references)            ← IExchangeRates lives here
Erp.Infrastructure  (references Erp.Domain)    ← EcbExchangeRates implements it
Erp.Api             (references both)          ← Program.cs registers the pair
```

```csharp
// Patterns/Base/SeparatedInterface.cs  (shown in one file; three projects in a real solution)
namespace Erp.Patterns.SeparatedInterface.Domain
{
    // Declared where it is USED.
    public interface IExchangeRates
    {
        Task<decimal> RateAsync(string from, string to, DateOnly on, CancellationToken ct);
    }

    public sealed class InvoiceTotals(IExchangeRates rates)
    {
        public async Task<decimal> InCompanyCurrencyAsync(decimal amount, string currency, DateOnly on, CancellationToken ct) =>
            currency == "USD" ? amount : Math.Round(amount * await rates.RateAsync(currency, "USD", on, ct), 2);
    }
}

namespace Erp.Patterns.SeparatedInterface.Infrastructure
{
    using Erp.Patterns.SeparatedInterface.Domain;

    // Implemented where the technology lives.
    public sealed class FixedRatesForDevelopment : IExchangeRates
    {
        private static readonly Dictionary<(string, string), decimal> Rates = new()
        {
            [("EUR", "USD")] = 1.08m,
            [("MXN", "USD")] = 0.055m,
        };

        public Task<decimal> RateAsync(string from, string to, DateOnly on, CancellationToken ct) =>
            Task.FromResult(Rates[(from, to)]);
    }

    public static class Registration
    {
        public static IServiceCollection AddExchangeRates(this IServiceCollection services) =>
            services.AddSingleton<IExchangeRates, FixedRatesForDevelopment>()
                    .AddScoped<InvoiceTotals>();
    }
}
```

**Pitfalls.** Putting the interface next to its implementation (then the domain must reference infrastructure anyway); "header interfaces" that mirror one class 1:1 without a consumer that needs the separation.

[↑ Back to Table of Contents](#table-of-contents)

### 10.5 Registry

**Overview.** A well-known object that other objects use to find common objects and services.

**.NET equivalent.** **The DI container** (`IServiceProvider`). Prefer constructor injection; when the implementation is chosen at runtime by a key, use **keyed services** (`AddKeyedSingleton`, `[FromKeyedServices]`, `GetKeyedService`). A static global registry (service locator) is an anti-pattern in modern .NET.

**Use when:** runtime selection by key (tax engine per country, notifier per channel, carrier per shipment).
**Avoid when:** `IServiceProvider` injected everywhere "for flexibility": it hides dependencies and defeats `ValidateOnBuild`.

```csharp
// Patterns/Base/Registry.cs
namespace Erp.Patterns.Registry;

public interface ITaxCalculator
{
    decimal TaxFor(decimal net);
}

public sealed class MexicoIva : ITaxCalculator { public decimal TaxFor(decimal net) => Math.Round(net * 0.16m, 2); }
public sealed class SpainIva : ITaxCalculator { public decimal TaxFor(decimal net) => Math.Round(net * 0.21m, 2); }
public sealed class NoTax : ITaxCalculator { public decimal TaxFor(decimal net) => 0m; }   // Special Case (10.8)

public static class TaxRegistry
{
    public static IServiceCollection AddTaxCalculators(this IServiceCollection services) =>
        services.AddKeyedSingleton<ITaxCalculator, MexicoIva>("MX")
                .AddKeyedSingleton<ITaxCalculator, SpainIva>("ES")
                .AddSingleton<NoTax>();
}

// The container is the registry; this class asks it by key at runtime.
public sealed class InvoiceTaxService(IServiceProvider services)
{
    public decimal TaxFor(string countryCode, decimal net) =>
        (services.GetKeyedService<ITaxCalculator>(countryCode) ?? services.GetRequiredService<NoTax>()).TaxFor(net);
}

// When the key is fixed, inject the keyed service directly: no registry lookup in your code.
public sealed class MexicanInvoicePrinter([FromKeyedServices("MX")] ITaxCalculator tax)
{
    public string Line(decimal net) => $"Subtotal {net:0.00} + IVA {tax.TaxFor(net):0.00}";
}
```

**Pitfalls.** Resolving scoped services from the root provider (see [dotnet-backend.md 1.5](dotnet-backend.md#15-common-pitfalls)); static `ServiceLocator.Current` classes.

[↑ Back to Table of Contents](#table-of-contents)

### 10.6 Value Object

**Overview.** A small object whose equality is based on its **value**, not identity (two `Sku("BOLT-M8")` are the same thing). Immutable.

**.NET equivalent.** **`record` / `readonly record struct`**: value equality, `with`-expressions, immutability. Mapped by EF Core as complex types (4.5) or with a value converter.

**Use when:** SKUs, quantities with units, date ranges, addresses, percentages, email addresses: anything with validation rules that would otherwise be a raw `string`/`decimal` ("primitive obsession").
**Avoid when:** the concept has identity and a lifecycle (a Customer is an entity, not a value).

```csharp
// Patterns/Base/ValueObject.cs
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Erp.Patterns.ValueObject;

// Always valid once constructed; compared by value; immutable.
public readonly record struct Sku
{
    public string Value { get; }

    public Sku(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var normalized = value.Trim().ToUpperInvariant();
        if (normalized.Length > 32 || !normalized.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
            throw new ArgumentException($"'{value}' is not a valid SKU.", nameof(value));
        Value = normalized;
    }

    public override string ToString() => Value;
}

public sealed record DateRange(DateOnly From, DateOnly To)
{
    // Validation in the property initializer runs for every construction, including EF materialization.
    public DateOnly To { get; init; } = To >= From ? To : throw new ArgumentException("'To' must be on or after 'From'.");

    public bool Contains(DateOnly day) => day >= From && day <= To;
    public bool Overlaps(DateRange other) => From <= other.To && other.From <= To;
}

public sealed class SkuConverter() : ValueConverter<Sku, string>(sku => sku.Value, value => new Sku(value));

public sealed class PromoItem
{
    public int Id { get; set; }
    public Sku Sku { get; set; }
    public required DateRange ValidDuring { get; set; }
}

public class PromoDb(DbContextOptions<PromoDb> options) : DbContext(options)
{
    public DbSet<PromoItem> Items => Set<PromoItem>();

    protected override void ConfigureConventions(ModelConfigurationBuilder c) =>
        c.Properties<Sku>().HaveConversion<SkuConverter>().HaveMaxLength(32);   // every Sku property, model-wide

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<PromoItem>().ComplexProperty(i => i.ValidDuring);
}
```

`new Sku("bolt-m8") == new Sku("BOLT-M8")` is `true`; `new DateRange(d2, d1)` throws.

**Pitfalls.** `default(Sku)` on a struct bypasses the constructor (`Value` is `null`): validate at the boundary and prefer `record class` when "no value" must be impossible. Mutable "value objects" (`set;`) lose every benefit.

[↑ Back to Table of Contents](#table-of-contents)

### 10.7 Money

**Overview.** Represent a monetary value as an **amount plus a currency**, with arithmetic, rounding and allocation rules that are correct for money.

**.NET equivalent.** No built-in type. A `readonly record struct Money(decimal Amount, string Currency)` with operators. Always `decimal`, never `double`. EF Core maps it as a complex type (two columns).

**Use when:** any ERP that has more than one currency, splits amounts (instalments, cost allocation, tax per line) or must reconcile to the cent.
**Avoid when:** never use bare `double` for money. A bare `decimal` is acceptable only in a strictly single-currency system with no allocation.

```csharp
// Patterns/Base/Money.cs
namespace Erp.Patterns.Money;

public readonly record struct Money(decimal Amount, string Currency)
{
    public string Currency { get; } = Currency is { Length: 3 }
        ? Currency.ToUpperInvariant()
        : throw new ArgumentException("Use an ISO 4217 code such as USD.", nameof(Currency));

    public static Money Zero(string currency) => new(0m, currency);

    public static Money operator +(Money a, Money b) => a with { Amount = a.Amount + SameCurrency(a, b).Amount };
    public static Money operator -(Money a, Money b) => a with { Amount = a.Amount - SameCurrency(a, b).Amount };
    public static Money operator *(Money a, decimal factor) => a with { Amount = a.Amount * factor };

    // Banker's rounding to 2 decimals (adjust per currency: JPY has 0).
    public Money Round() => this with { Amount = Math.Round(Amount, 2, MidpointRounding.ToEven) };

    // Fowler's allocation: split without losing or creating a cent. 100.00 by [1,1,1] -> 33.34, 33.33, 33.33.
    public Money[] Allocate(params ReadOnlySpan<int> ratios)
    {
        if (ratios.IsEmpty) throw new ArgumentException("At least one ratio is required.", nameof(ratios));
        var total = 0;
        foreach (var r in ratios) total += r;
        if (total <= 0) throw new ArgumentException("Ratios must add up to more than zero.", nameof(ratios));

        var cents = (long)Math.Round(Amount * 100m, MidpointRounding.ToEven);
        var results = new Money[ratios.Length];
        var remainder = cents;
        for (var i = 0; i < ratios.Length; i++)
        {
            var share = cents * ratios[i] / total;
            results[i] = this with { Amount = share / 100m };
            remainder -= share;
        }
        for (var i = 0; remainder > 0; i++, remainder--)          // hand out leftover cents, first come first served
            results[i] = results[i] with { Amount = results[i].Amount + 0.01m };
        return results;
    }

    private static Money SameCurrency(Money a, Money b) =>
        a.Currency == b.Currency ? b : throw new InvalidOperationException($"Cannot combine {a.Currency} and {b.Currency}.");

    public override string ToString() => $"{Amount:0.00} {Currency}";
}

public sealed class SupplierInvoice
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public Money Total { get; set; }
}

public class PayablesDb(DbContextOptions<PayablesDb> options) : DbContext(options)
{
    public DbSet<SupplierInvoice> Invoices => Set<SupplierInvoice>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<SupplierInvoice>(e =>
        {
            e.Property(i => i.Number).HasMaxLength(30);
            e.ComplexProperty(i => i.Total, m =>          // Total_Amount decimal(19,4), Total_Currency char(3)
            {
                m.Property(x => x.Amount).HasPrecision(19, 4);
                m.Property(x => x.Currency).HasMaxLength(3).IsFixedLength();
            });
        });
}
```

`new Money(100m, "usd").Allocate(1, 1, 1)` gives `33.34 USD, 33.33 USD, 33.33 USD`, which adds back to exactly `100.00 USD`.

**Pitfalls.** `double`; rounding each line and then the total differently (decide where rounding happens and do it once); adding different currencies; negative-amount allocation (this sample assumes a positive amount; handle refunds explicitly).

[↑ Back to Table of Contents](#table-of-contents)

### 10.8 Special Case

**Overview.** A subclass that provides special behavior for particular cases (missing, unknown, walk-in), so callers don't need `null` checks everywhere. The Null Object pattern is the most common form.

**.NET equivalent.** Framework examples: `NullLogger<T>.Instance`, `Stream.Null`, `CancellationToken.None`, `Array.Empty<T>()`. In your code: a sealed subtype or a static instance, combined with nullable reference types so the compiler shows where `null` is still possible.

**Use when:** a "no value" case has well-defined behavior (walk-in customer: no credit, cash only; unknown warehouse: no stock).
**Avoid when:** absence is an error the caller must handle. Return `null` (nullable) or a result type and let the compiler force the check.

```csharp
// Patterns/Base/SpecialCase.cs
namespace Erp.Patterns.SpecialCase;

public abstract record CustomerAccount(string Name)
{
    public abstract decimal AvailableCredit { get; }
    public virtual bool CanBuyOnCredit(decimal amount) => amount <= AvailableCredit;
}

public sealed record RegisteredCustomer(string Name, decimal CreditLimit, decimal Balance) : CustomerAccount(Name)
{
    public override decimal AvailableCredit => Math.Max(0, CreditLimit - Balance);
}

// Special cases: behavior instead of nulls and flags.
public sealed record WalkInCustomer() : CustomerAccount("Walk-in customer")
{
    public static readonly WalkInCustomer Instance = new();
    public override decimal AvailableCredit => 0m;
}

public sealed record BlockedCustomer(string Name, string Reason) : CustomerAccount(Name)
{
    public override decimal AvailableCredit => 0m;
    public override bool CanBuyOnCredit(decimal amount) => false;
}

public sealed class CustomerLookup(IReadOnlyDictionary<Guid, CustomerAccount> accounts)
{
    // Never returns null: callers just call CanBuyOnCredit.
    public CustomerAccount Find(Guid? customerId) =>
        customerId is { } id && accounts.TryGetValue(id, out var account) ? account : WalkInCustomer.Instance;
}
```

**Pitfalls.** A special case that hides a real error (a typo'd customer id silently becomes "walk-in"); decide per use case whether "not found" is a special case or a 404.

[↑ Back to Table of Contents](#table-of-contents)

### 10.9 Plugin

**Overview.** Link classes during **configuration** rather than compilation: the implementation is chosen by configuration in each environment.

**.NET equivalent.** DI registrations driven by `IConfiguration`/Options; keyed services; assembly scanning (Scrutor `Scan`); for truly external plugins loaded at runtime, `AssemblyLoadContext`.

**Use when:** different implementations per environment or customer (label printer driver, tax engine, storage provider), and a fake for development.
**Avoid when:** only one implementation will ever exist.

```csharp
// Patterns/Base/Plugin.cs
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Options;

namespace Erp.Patterns.Plugin;

public interface ILabelPrinter
{
    Task PrintAsync(string zpl, CancellationToken ct);
}

public sealed class PrintingOptions
{
    public const string Section = "Printing";
    public string Driver { get; set; } = "console";          // "zebra" in production
    public string Host { get; set; } = "";
    public int Port { get; set; } = 9100;
}

public sealed class ZebraNetworkPrinter(IOptions<PrintingOptions> options) : ILabelPrinter
{
    public async Task PrintAsync(string zpl, CancellationToken ct)
    {
        using var tcp = new TcpClient();
        await tcp.ConnectAsync(options.Value.Host, options.Value.Port, ct);
        await tcp.GetStream().WriteAsync(Encoding.ASCII.GetBytes(zpl), ct);
    }
}

public sealed class ConsoleLabelPrinter(ILogger<ConsoleLabelPrinter> log) : ILabelPrinter
{
    public Task PrintAsync(string zpl, CancellationToken ct)
    {
        log.LogInformation("Label:\n{Zpl}", zpl);
        return Task.CompletedTask;
    }
}

public static class PrintingSetup
{
    // The concrete class is picked from appsettings.{Environment}.json, not from code.
    public static IServiceCollection AddLabelPrinting(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(PrintingOptions.Section);
        services.Configure<PrintingOptions>(section);

        return section["Driver"] switch
        {
            "zebra" => services.AddSingleton<ILabelPrinter, ZebraNetworkPrinter>(),
            _ => services.AddSingleton<ILabelPrinter, ConsoleLabelPrinter>(),
        };
    }
}
```

**Pitfalls.** Typos in configuration silently falling back to the default: log the chosen plugin at startup, or throw for unknown values in production.

[↑ Back to Table of Contents](#table-of-contents)

### 10.10 Service Stub

**Overview.** Remove dependence on problematic services (slow, paid, unavailable) during testing by replacing them with an in-process stub.

**.NET equivalent.** A stub class implementing the Gateway's interface, swapped in with `WebApplicationFactory<Program>` + `ConfigureTestServices`. For time, `FakeTimeProvider` (`Microsoft.Extensions.TimeProvider.Testing`). For HTTP-level stubs, a custom `HttpMessageHandler` or WireMock.Net.

**Use when:** integration tests and local development against external systems (supplier API, payment, carrier).
**Avoid when:** testing the gateway itself; test that against a sandbox or recorded responses.

The test code below lives in a separate xUnit project that references the API project (`Tests/` here).

```csharp
// Tests/ServiceStub.cs
using Erp.Patterns.Gateway;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Erp.Tests;

// Deterministic, instant, free: replaces the real supplier API in tests.
public sealed class StubSupplierCatalog : ISupplierCatalog
{
    private readonly Dictionary<string, SupplierQuote> _quotes = new()
    {
        ["SUP-BOLT-M8"] = new("SUP-BOLT-M8", 0.12m, "USD", 5),
    };

    public List<string> Requested { get; } = [];

    public Task<SupplierQuote?> GetQuoteAsync(string supplierSku, int quantity, CancellationToken ct)
    {
        Requested.Add(supplierSku);
        return Task.FromResult(_quotes.GetValueOrDefault(supplierSku));
    }
}

public sealed class ReorderApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Uses_the_stub_instead_of_the_real_supplier()
    {
        var stub = new StubSupplierCatalog();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero));

        using var client = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services =>
        {
            services.RemoveAll<ISupplierCatalog>();
            services.AddSingleton<ISupplierCatalog>(stub);
            services.AddSingleton<TimeProvider>(clock);
        })).CreateClient();

        var response = await client.GetAsync("/api/suppliers/quote/SUP-BOLT-M8?qty=100");

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(["SUP-BOLT-M8"], stub.Requested);
    }
}
```

**Pitfalls.** Stubs drifting from the real service's behavior (add a few contract tests against the sandbox); stubs registered in production by a misconfigured Plugin switch.

[↑ Back to Table of Contents](#table-of-contents)

### 10.11 Record Set

**Overview.** An in-memory representation of tabular data that looks exactly like the result of a SQL query, and can be manipulated and sent back to the database.

**.NET equivalent.** `DataTable`/`DataSet` (ADO.NET, still in .NET 10). In new code their main remaining use is **`SqlBulkCopy`** and table-valued parameters. For reading, `DbDataReader` streaming or `IAsyncEnumerable<T>` replaced them.

**Use when:** bulk inserts (stock count imports, price list loads) with `SqlBulkCopy`; generic tools that work on unknown schemas.
**Avoid when:** passing data between layers or as API results; use typed records instead.

```csharp
// Patterns/Base/RecordSet.cs
using System.Data;
using Microsoft.Data.SqlClient;

namespace Erp.Patterns.RecordSet;

public sealed record CountedStock(string Sku, string WarehouseCode, int Quantity);

public sealed class StockCountImporter(IConfiguration config)
{
    // DataTable = Record Set: tabular, schema-described, understood by SqlBulkCopy.
    public async Task ImportAsync(IEnumerable<CountedStock> counts, CancellationToken ct)
    {
        using var table = new DataTable("StockCountStaging");
        table.Columns.Add("Sku", typeof(string));
        table.Columns.Add("WarehouseCode", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        foreach (var c in counts)
            table.Rows.Add(c.Sku, c.WarehouseCode, c.Quantity);

        await using var connection = new SqlConnection(config.GetConnectionString("Erp"));
        await connection.OpenAsync(ct);
        using var bulk = new SqlBulkCopy(connection) { DestinationTableName = "inventory.StockCountStaging", BatchSize = 5_000 };
        foreach (DataColumn column in table.Columns)
            bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        await bulk.WriteToServerAsync(table, ct);       // 100k rows in seconds instead of 100k INSERTs
    }
}
```

**Pitfalls.** `DataTable` for millions of rows (it all sits in memory; stream with an `IDataReader` instead); untyped `row["Qty"]` access spreading through business code.

[↑ Back to Table of Contents](#table-of-contents)

### 10.12 Checklist: base patterns

- [ ] Every external system sits behind a Gateway interface with a typed `HttpClient` and resilience
- [ ] Money is a value type with currency; amounts are `decimal`; allocation never loses cents
- [ ] Domain primitives with rules (SKU, date range) are value objects
- [ ] The DI container is the only registry; keyed services for runtime choice
- [ ] Interfaces live with their consumer (Separated Interface), implementations in Infrastructure
- [ ] Tests replace gateways and the clock with stubs (`ConfigureTestServices`, `FakeTimeProvider`)

[↑ Back to Table of Contents](#table-of-contents)

---

## 11. Gang of Four (GoF) design patterns

> **Source note:** the patterns in this section are **not** part of PoEAA. They come from *Design Patterns: Elements of Reusable Object-Oriented Software* (Gamma, Helm, Johnson, Vlissides, 1994), the "Gang of Four" (GoF) book. PoEAA builds on them: several PoEAA patterns are GoF patterns applied to enterprise problems, and the table below shows where.

[↑ Back to Table of Contents](#table-of-contents)

### 11.1 Overview

The GoF book catalogs 23 object-oriented design patterns in three groups. This section covers the **18 you meet most often in .NET code**. The other five (Bridge, Flyweight, Interpreter, Memento, Visitor) are less common in business applications and are left out on purpose.

| Group | What it is about | Patterns covered here |
|---|---|---|
| **Creational** | How objects are created | Singleton, Factory Method, Abstract Factory, Builder, Prototype |
| **Structural** | How objects are composed | Adapter, Decorator, Facade, Proxy, Composite |
| **Behavioral** | How objects interact and share work | Strategy, Observer, Command, Template Method, Iterator, State, Chain of Responsibility, Mediator |

**Key concepts: GoF patterns you already met in this file or use in the framework**

| GoF pattern | Related PoEAA pattern / section | Built into .NET as… |
|---|---|---|
| Singleton | Registry (10.5) | `AddSingleton`, `TimeProvider.System`, `NullLogger.Instance` |
| Factory Method | Plugin (10.9) | `IHttpClientFactory.CreateClient`, `IDbContextFactory<T>`, `ILoggerFactory` |
| Abstract Factory | Plugin (10.9) | `DbProviderFactory` (`SqlClientFactory.Instance`) |
| Builder | Metadata Mapping (5.1) | `WebApplicationBuilder`, `ModelBuilder`, `StringBuilder`, `SqlConnectionStringBuilder` |
| Prototype | Value Object (10.6) | `record` + `with`, `ICloneable` (avoid) |
| Adapter | Gateway (10.1), Mapper (10.2) | `StreamReader` over `Stream`, logging providers |
| Decorator | Repository (5.3), Gateway (10.1) | `DelegatingHandler`, `GZipStream`, middleware |
| Facade | Service Layer (1.4), Remote Facade (7.1) | `WebApplication`, `File`, `HttpClient` |
| Proxy | Lazy Load (3.3) | EF Core lazy-loading proxies, `Lazy<T>`, `DispatchProxy`, gRPC client stubs |
| Composite | Dependent Mapping (4.4) | `CompositeFileProvider`, `CompositeChangeToken`, Razor/Blazor render trees |
| Strategy | Registry (10.5), Plugin (10.9) | `IComparer<T>`, `IEqualityComparer<T>`, `Func<T>`, keyed services |
| Observer | Layer Supertype domain events (10.3) | C# `event`, `IObservable<T>`, `IOptionsMonitor<T>.OnChange`, `IChangeToken` |
| Command | Service Layer (1.4), Unit of Work (3.1) | WPF `ICommand`, `Channel<T>` work items |
| Template Method | Layer Supertype (10.3) | `BackgroundService.ExecuteAsync`, `DbContext.OnModelCreating` |
| Iterator | Record Set (10.11) | `IEnumerable<T>`/`yield`, `IAsyncEnumerable<T>`/`await foreach` |
| State | Application Controller (6.7) | (none; usually an enum + `switch` or state objects) |
| Chain of Responsibility | Front Controller (6.3) | Middleware, endpoint filters, `DelegatingHandler` |
| Mediator | Service Layer (1.4) | MediatR-style dispatchers, `Channel<T>`, message brokers |

**When to use this section:** the PoEAA sections tell you how to *structure* an enterprise app (layers, persistence, web, concurrency). GoF patterns are the smaller object-level tools used *inside* those layers. Learn to recognize them in the framework first, then write your own only when the problem clearly matches the pattern's intent.

**Common pitfalls with GoF in .NET:** writing classic 1994 implementations of what the platform gives you (hand-rolled singletons instead of DI, custom iterators instead of `yield`, observer lists instead of events); and adding interfaces and factories with a single implementation "for flexibility".

[↑ Back to Table of Contents](#table-of-contents)

### 11.2 Singleton

**Overview.** Ensure a class has **only one instance** and provide a global point of access to it.

**.NET equivalent.** Register the class with **`AddSingleton`** and inject it: the container guarantees one instance, and dependencies stay visible and replaceable in tests. The classic static `Instance` property is only appropriate for stateless or immutable objects with no dependencies (the framework does this with `TimeProvider.System`, `NullLogger<T>.Instance`, `StringComparer.Ordinal`).

**Use when:** one shared, thread-safe instance is correct for the whole app: caches, configuration snapshots, lookup tables, `HttpClient` handlers (via `IHttpClientFactory`).
**Avoid when:** the object holds per-user or per-request state, or depends on scoped services (`DbContext`). That is a captive dependency (see [dotnet-backend.md 1.2](dotnet-backend.md#captive-dependencies-and-validation)).

```csharp
// Patterns/Gof/Creational/Singleton.cs
using System.Collections.Concurrent;
using System.Collections.Frozen;

namespace Erp.Patterns.Gof.Singleton;

// Classic GoF singleton: fine here because it is immutable and has no dependencies.
public sealed class UnitOfMeasureCatalog
{
    private static readonly Lazy<UnitOfMeasureCatalog> LazyInstance = new(() => new UnitOfMeasureCatalog());
    public static UnitOfMeasureCatalog Instance => LazyInstance.Value;

    private readonly FrozenDictionary<string, int> _eachPerUnit;

    private UnitOfMeasureCatalog() =>
        _eachPerUnit = new Dictionary<string, int> { ["EA"] = 1, ["DZ"] = 12, ["BOX50"] = 50 }.ToFrozenDictionary();

    public int ToEach(int quantity, string unit) =>
        _eachPerUnit.TryGetValue(unit, out var factor)
            ? quantity * factor
            : throw new ArgumentException($"Unknown unit of measure '{unit}'.", nameof(unit));
}

// Modern singleton: the container owns the single instance; the clock is injected (testable with FakeTimeProvider).
// Registration: services.AddSingleton<StockLevelCache>();
public sealed class StockLevelCache(TimeProvider clock)
{
    private static readonly TimeSpan MaxAge = TimeSpan.FromSeconds(30);
    private readonly ConcurrentDictionary<string, (int OnHand, DateTimeOffset At)> _levels = new();

    public void Set(string sku, int onHand) => _levels[sku] = (onHand, clock.GetUtcNow());

    public bool TryGet(string sku, out int onHand)
    {
        onHand = 0;
        if (!_levels.TryGetValue(sku, out var entry) || clock.GetUtcNow() - entry.At > MaxAge) return false;
        onHand = entry.OnHand;
        return true;
    }
}
```

**Pitfalls.** Mutable state in a singleton without thread safety (use `ConcurrentDictionary`, `Interlocked`, immutable snapshots); a static `Instance` that hides dependencies and cannot be replaced in tests; a singleton that captures a scoped `DbContext`.

[↑ Back to Table of Contents](#table-of-contents)

### 11.3 Factory Method

**Overview.** Define a method for creating an object, but let **subclasses (or a supplied function) decide which concrete class** to instantiate.

**.NET equivalent.** Framework factory methods are everywhere: `IHttpClientFactory.CreateClient()`, `IDbContextFactory<T>.CreateDbContextAsync()`, `ILoggerFactory.CreateLogger()`, `Guid.CreateVersion7()`. In your own code: an abstract/virtual creation method, a static factory method on the type (`Money.Zero("USD")`), or a `Func<T>` injected through DI.

**Use when:** the base algorithm is fixed but the concrete object it creates varies (carrier labels, document formats); or creation needs logic a constructor shouldn't have (validation, caching, choosing a subtype).
**Avoid when:** a plain `new` works and there is one implementation.

```csharp
// Patterns/Gof/Creational/FactoryMethod.cs
namespace Erp.Patterns.Gof.FactoryMethod;

public interface IShippingLabel
{
    string Render();
}

public sealed record DhlLabel(string Tracking, string Address) : IShippingLabel
{
    public string Render() => $"^XA^FO50,50^FDDHL {Tracking}^FS^FO50,100^FD{Address}^FS^XZ";
}

public sealed record FedExLabel(string Tracking, string Address) : IShippingLabel
{
    public string Render() => $"^XA^FO40,40^FDFEDEX {Tracking}^FS^FO40,90^FD{Address}^FS^XZ";
}

// The dispatch algorithm is fixed; the factory method lets each carrier create its own label.
public abstract class ShipmentDispatcher
{
    public string Dispatch(string orderNumber, string address)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        var label = CreateLabel($"{CarrierPrefix}-{orderNumber}", address);   // factory method
        return label.Render();
    }

    protected abstract string CarrierPrefix { get; }
    protected abstract IShippingLabel CreateLabel(string tracking, string address);
}

public sealed class DhlDispatcher : ShipmentDispatcher
{
    protected override string CarrierPrefix => "DHL";
    protected override IShippingLabel CreateLabel(string tracking, string address) => new DhlLabel(tracking, address);
}

public sealed class FedExDispatcher : ShipmentDispatcher
{
    protected override string CarrierPrefix => "FDX";
    protected override IShippingLabel CreateLabel(string tracking, string address) => new FedExLabel(tracking, address);
}

// Framework factory method: one DbContext per parallel branch (a single DbContext is not thread-safe).
// Registration: services.AddDbContextFactory<ErpDb>(o => o.UseSqlServer(cs));
public sealed class ParallelStockReader(IDbContextFactory<ErpDb> contexts)
{
    public async Task<int[]> OnHandAsync(IReadOnlyList<string> skus, CancellationToken ct) =>
        await Task.WhenAll(skus.Select(async sku =>
        {
            await using var db = await contexts.CreateDbContextAsync(ct);
            return await db.Products.Where(p => p.Sku == sku).Select(p => p.QuantityOnHand).SingleOrDefaultAsync(ct);
        }));
}
```

**Pitfalls.** Deep subclass hierarchies just to vary one `new`; prefer passing a `Func<string, string, IShippingLabel>` or using keyed services when there are many variants. Factories that return disposable objects must make ownership clear (the caller disposes, as with `CreateDbContextAsync`).

[↑ Back to Table of Contents](#table-of-contents)

### 11.4 Abstract Factory

**Overview.** Provide an interface for creating **families of related objects** without specifying their concrete classes. Swapping the factory swaps the whole family consistently.

**.NET equivalent.** `DbProviderFactory` (`SqlClientFactory.Instance.CreateConnection()`, `.CreateCommand()`, `.CreateParameter()`: a family of ADO.NET objects for one database). In your code: one factory interface per family, one implementation per variant, chosen with keyed services.

**Use when:** objects must be used together and must match: per-country e-invoicing (serializer + tax-authority client + validation rules), per-carrier integration (label + tracking + rate client).
**Avoid when:** there is only one family, or the "family" members are independent (then use separate Strategies).

```csharp
// Patterns/Gof/Creational/AbstractFactory.cs
namespace Erp.Patterns.Gof.AbstractFactory;

public sealed record EInvoice(string Number, string IssuerTaxId, string ReceiverTaxId, decimal Total);

public interface IInvoiceSerializer
{
    string Serialize(EInvoice invoice);
}

public interface ITaxAuthorityClient
{
    Task<string> SubmitAsync(string payload, CancellationToken ct);     // returns the authority's stamp / id
}

// The abstract factory: creates a MATCHING serializer + client pair for one country.
public interface IEInvoicingFactory
{
    IInvoiceSerializer CreateSerializer();
    ITaxAuthorityClient CreateAuthorityClient();
}

// --- Mexico (CFDI) family ---
public sealed class CfdiSerializer : IInvoiceSerializer
{
    public string Serialize(EInvoice i) =>
        $"<cfdi:Comprobante Folio=\"{i.Number}\" Total=\"{i.Total:0.00}\"><cfdi:Emisor Rfc=\"{i.IssuerTaxId}\"/></cfdi:Comprobante>";
}

public sealed class SatClient : ITaxAuthorityClient
{
    public Task<string> SubmitAsync(string payload, CancellationToken ct) => Task.FromResult($"SAT-UUID-{Guid.NewGuid()}");
}

public sealed class MexicoEInvoicingFactory : IEInvoicingFactory
{
    public IInvoiceSerializer CreateSerializer() => new CfdiSerializer();
    public ITaxAuthorityClient CreateAuthorityClient() => new SatClient();
}

// --- Spain (Facturae) family ---
public sealed class FacturaeSerializer : IInvoiceSerializer
{
    public string Serialize(EInvoice i) =>
        $"<fe:Facturae><InvoiceNumber>{i.Number}</InvoiceNumber><InvoiceTotal>{i.Total:0.00}</InvoiceTotal></fe:Facturae>";
}

public sealed class AeatClient : ITaxAuthorityClient
{
    public Task<string> SubmitAsync(string payload, CancellationToken ct) => Task.FromResult($"AEAT-{Guid.NewGuid():N}");
}

public sealed class SpainEInvoicingFactory : IEInvoicingFactory
{
    public IInvoiceSerializer CreateSerializer() => new FacturaeSerializer();
    public ITaxAuthorityClient CreateAuthorityClient() => new AeatClient();
}

// The client code never names a concrete class, so it can't mix a CFDI document with the Spanish authority.
public sealed class EInvoicingService(IServiceProvider services)
{
    public async Task<string> IssueAsync(string countryCode, EInvoice invoice, CancellationToken ct)
    {
        var factory = services.GetRequiredKeyedService<IEInvoicingFactory>(countryCode);
        var payload = factory.CreateSerializer().Serialize(invoice);
        return await factory.CreateAuthorityClient().SubmitAsync(payload, ct);
    }
}

public static class EInvoicingSetup
{
    public static IServiceCollection AddEInvoicing(this IServiceCollection services) =>
        services.AddKeyedSingleton<IEInvoicingFactory, MexicoEInvoicingFactory>("MX")
                .AddKeyedSingleton<IEInvoicingFactory, SpainEInvoicingFactory>("ES")
                .AddScoped<EInvoicingService>();
}
```

**Pitfalls.** Adding a new *product* to the family means changing every factory (that is the pattern's trade-off); real authority clients need `HttpClient`, so in production the factory should get `IHttpClientFactory` injected rather than `new`-ing clients.

[↑ Back to Table of Contents](#table-of-contents)

### 11.5 Builder

**Overview.** Separate the **construction of a complex object** from its representation, so the same step-by-step process can build valid objects with different contents.

**.NET equivalent.** The framework is full of builders: `WebApplication.CreateBuilder()` → `builder.Build()`, EF Core `ModelBuilder`, `StringBuilder`, `UriBuilder`, `SqlConnectionStringBuilder`, `IHostBuilder`. In your code: a fluent builder that validates in `Build()`; very common for **test data**.

**Use when:** objects need many optional parts or several steps before they are valid (purchase orders with lines, complex queries, test fixtures, connection strings).
**Avoid when:** a constructor or object initializer with `required` members is enough. C# `required`/`init` removed most of the need for builders of simple objects.

```csharp
// Patterns/Gof/Creational/Builder.cs
using Erp.Patterns.DependentMapping;
using Microsoft.Data.SqlClient;

namespace Erp.Patterns.Gof.Builder;

// Builds a valid PurchaseOrder (section 4.4) step by step; validation happens once, in Build().
public sealed class PurchaseOrderBuilder
{
    private string? _supplier;
    private readonly List<(string Sku, int Quantity, decimal UnitCost)> _lines = [];

    public PurchaseOrderBuilder ForSupplier(string name)
    {
        _supplier = name;
        return this;
    }

    public PurchaseOrderBuilder WithLine(string sku, int quantity, decimal unitCost)
    {
        _lines.Add((sku, quantity, unitCost));
        return this;
    }

    public PurchaseOrder Build()
    {
        if (string.IsNullOrWhiteSpace(_supplier)) throw new InvalidOperationException("A supplier is required.");
        if (_lines.Count == 0) throw new InvalidOperationException("A purchase order needs at least one line.");

        var order = new PurchaseOrder { SupplierName = _supplier };
        foreach (var (sku, quantity, unitCost) in _lines)
            order.AddLine(sku, quantity, unitCost);
        return order;
    }
}

public static class BuilderExamples
{
    // Test data reads like a sentence.
    public static PurchaseOrder SampleOrder() =>
        new PurchaseOrderBuilder()
            .ForSupplier("Acme Fasteners")
            .WithLine("BOLT-M8", 500, 0.12m)
            .WithLine("NUT-M8", 500, 0.05m)
            .Build();

    // Framework builder: no string concatenation, values are escaped correctly.
    public static string ErpConnectionString(string server, string database) =>
        new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            ApplicationName = "Erp.Api",
        }.ConnectionString;
}
```

**Pitfalls.** Builders that allow `Build()` to produce invalid objects; builders reused after `Build()` (shared mutable lists between built objects); builders for trivial types.

[↑ Back to Table of Contents](#table-of-contents)

### 11.6 Prototype

**Overview.** Create new objects by **copying an existing instance** (the prototype) and then changing what differs.

**.NET equivalent.** **Records**: `var copy = original with { Customer = "..." };` creates a shallow copy with changes. Avoid `ICloneable` (it doesn't say whether the copy is deep or shallow). For mutable classes, write an explicit, intention-named copy method.

**Use when:** new objects are mostly the same as an existing one: a quote from a template, a new BOM revision from the current one, a recurring purchase order.
**Avoid when:** the object has identity or resources (database ids, open connections) that must not be copied blindly.

```csharp
// Patterns/Gof/Creational/Prototype.cs
using System.Collections.Immutable;

namespace Erp.Patterns.Gof.Prototype;

public sealed record QuoteLine(string Sku, int Quantity, decimal UnitPrice);

// Immutable record: "with" gives a safe copy, because the lines collection is immutable too.
public sealed record Quote(string Customer, DateOnly ValidUntil, decimal DiscountPercent, ImmutableArray<QuoteLine> Lines)
{
    public decimal Total => Lines.Sum(l => l.Quantity * l.UnitPrice) * (1 - DiscountPercent / 100m);
}

public sealed record BomComponent(string Sku, decimal Quantity);

// Mutable class: an explicit, deep copy with a name that says what it is for.
public sealed class BillOfMaterials
{
    public required string ProductSku { get; init; }
    public int Revision { get; init; }
    public List<BomComponent> Components { get; init; } = [];

    public BillOfMaterials CloneAsNextRevision() => new()
    {
        ProductSku = ProductSku,
        Revision = Revision + 1,
        Components = [.. Components],          // new list: editing the copy can't change the original
    };
}

public static class PrototypeExamples
{
    public static readonly Quote StandardFastenerQuote = new(
        Customer: "TEMPLATE", ValidUntil: DateOnly.MaxValue, DiscountPercent: 0m,
        Lines: [new("BOLT-M8", 1_000, 0.20m), new("NUT-M8", 1_000, 0.08m)]);

    // Copy the prototype and change only what differs.
    public static Quote ForCustomer(string customer, DateOnly today) =>
        StandardFastenerQuote with { Customer = customer, ValidUntil = today.AddDays(30), DiscountPercent = 5m };
}
```

**Pitfalls.** `with` is a **shallow** copy: a record holding a `List<T>` shares that list with its copy (use immutable collections or copy the list, as above); copying EF entities including their `Id` and then `Add`-ing them (duplicate key).

[↑ Back to Table of Contents](#table-of-contents)

### 11.7 Adapter

**Overview.** Convert the interface of a class into **another interface clients expect**, so classes with incompatible interfaces can work together.

**.NET equivalent.** `StreamReader`/`StreamWriter` adapt a `Stream` to text; logging providers adapt Serilog/NLog to `ILogger`; `Task.Factory.FromAsync` adapted old async APIs. In your code: a class that implements *your* interface by calling a legacy or third-party API. A Gateway (10.1) is usually an adapter over a remote API.

**Use when:** integrating a legacy system, a vendor SDK or a library whose interface you don't control and don't want to spread through your code.
**Avoid when:** you own both sides; change one of them instead.

```csharp
// Patterns/Gof/Structural/Adapter.cs
using System.Globalization;

namespace Erp.Patterns.Gof.Adapter;

public sealed record StockLevel(string Sku, string Warehouse, int OnHand);

// The interface the ERP expects (Target).
public interface IStockLevelSource
{
    Task<IReadOnlyList<StockLevel>> GetLevelsAsync(string warehouse, CancellationToken ct);
}

// A legacy warehouse system with an awkward API we can't change (Adaptee).
public sealed class LegacyWmsClient
{
    // Returns "ITEM;QTY_ON_HAND;UOM" lines, quantities in the legacy unit, synchronous.
    public string ExportInventory(string whsCode) =>
        "BOLT-M8;12;BOX50\nNUT-M8;600;EA";
}

// The adapter: implements our interface by translating calls and data.
public sealed class LegacyWmsStockAdapter(LegacyWmsClient wms) : IStockLevelSource
{
    private static readonly Dictionary<string, int> EachPer = new() { ["EA"] = 1, ["BOX50"] = 50 };

    public Task<IReadOnlyList<StockLevel>> GetLevelsAsync(string warehouse, CancellationToken ct)
    {
        IReadOnlyList<StockLevel> levels = wms.ExportInventory(warehouse)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(';'))
            .Select(f => new StockLevel(f[0], warehouse, int.Parse(f[1], CultureInfo.InvariantCulture) * EachPer[f[2]]))
            .ToList();
        return Task.FromResult(levels);
    }
}

// Registration: services.AddSingleton<LegacyWmsClient>();
//               services.AddSingleton<IStockLevelSource, LegacyWmsStockAdapter>();
```

**Pitfalls.** Leaking the adaptee's types or error codes through the adapter; adapters that also add caching/logging (that is a Decorator's job: keep them separate). If the legacy call is blocking, don't pretend it's async in production: run it on a dedicated worker or accept the sync call.

[↑ Back to Table of Contents](#table-of-contents)

### 11.8 Decorator

**Overview.** Attach additional responsibilities to an object dynamically by wrapping it in another object with the **same interface**. Decorator gets the full treatment below because it is the standard way, in modern .NET, to add caching, logging, retries and metrics to the Gateways (10.1) and Repositories (5.3) of this guide without touching them.

#### 11.8.1 Overview

**Decorator** attaches additional responsibilities to an object **dynamically**, by wrapping it in another object that implements **the same interface**. The caller cannot tell whether it talks to the real object or to a chain of wrappers. Each decorator does one thing (cache, log, time, retry, authorize) and delegates the rest to the object it wraps.

```text
 caller ──▶ IProductReader
               │
               ▼
        LoggingProductReader      (logs + times every call)
               │ inner
               ▼
        CachedProductReader       (returns from HybridCache, or asks inner)
               │ inner
               ▼
        EfProductReader           (the real work: SQL Server through EF Core)
```

Compared with inheritance (`class CachedEfProductReader : EfProductReader`), decorators **compose at runtime**, can be reordered or removed in `Program.cs`, and can wrap *any* implementation of the interface (EF, Dapper, a stub).

#### 11.8.2 Key concepts

| Concept | In .NET |
|---|---|
| Component interface | The abstraction callers depend on (`IProductReader`) |
| Concrete component | The real implementation (`EfProductReader`) |
| Decorator | Implements the interface **and** receives it in its constructor (`inner`) |
| Composition | Done in the DI container: **Scrutor** `Decorate<TService, TDecorator>()`, a manual factory registration, or keyed services |
| Order | Registration order = wrapping order: the **last** `Decorate` call is the **outermost** wrapper |
| Lifetime | With Scrutor, a decorator gets the **same lifetime** as the service it decorates |

**Decorators already in the framework** (you use them daily):

| Framework type | What it decorates |
|---|---|
| `DelegatingHandler` (`AddHttpMessageHandler`, `AddStandardResilienceHandler`) | `HttpMessageHandler`: each handler wraps the next |
| `BufferedStream`, `GZipStream`, `CryptoStream` | `Stream` |
| ASP.NET Core middleware, endpoint filters | The request delegate (`RequestDelegate` / `EndpointFilterDelegate`) |
| `ILogger` providers + scopes, `IDistributedCache` wrappers | Logging and caching abstractions |

**Decorator vs similar patterns:** a **Proxy** controls *access* to an object (lazy creation, remote access, permission) rather than adding behavior; an **Adapter** changes the interface; a decorator keeps the interface identical. Middleware/filters are a **Chain of Responsibility**, a close cousin.

#### 11.8.3 When to use

**Use when:**
- You need cross-cutting behavior (caching, logging, metrics, retries, authorization, auditing, validation) on **some** implementations of an interface, configurable per environment.
- You want to keep the core class focused and testable (the EF reader knows nothing about caching).
- Behavior must be **stacked** in different orders or turned off without code changes.

**Avoid when:**
- The interface is large (20 methods): every decorator must forward all of them. Split the interface first (read vs write, as below).
- The concern is HTTP-wide (use middleware/filters) or HTTP-client-wide (use a `DelegatingHandler`).
- One decorator would always be applied: just put the code in the class.

#### 11.8.4 Practical example: caching and logging decorators over a product reader

We decorate a **read-side** interface that returns DTOs. Caching *entities* tracked by a `DbContext` is a bug (Identity Map, 3.2: the cached object belongs to a context that is disposed after the request), so the cached interface returns immutable records.

```csharp
// Patterns/Decorator/ProductReader.cs
using System.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;

namespace Erp.Patterns.Decorator;

public sealed record ProductSummary(string Sku, string Name, decimal UnitPrice, int OnHand);

// Component interface: small, read-only, returns immutable DTOs.
public interface IProductReader
{
    Task<ProductSummary?> GetBySkuAsync(string sku, CancellationToken ct);
}

// Concrete component: the real work, nothing else.
public sealed class EfProductReader(ErpDb db) : IProductReader
{
    public Task<ProductSummary?> GetBySkuAsync(string sku, CancellationToken ct) =>
        db.Products.AsNoTracking()
            .Where(p => p.Sku == sku && p.IsActive)
            .Select(p => new ProductSummary(p.Sku, p.Name, p.UnitPrice, p.QuantityOnHand))
            .SingleOrDefaultAsync(ct);
}

// Decorator 1: caching. Same interface, wraps "inner".
public sealed class CachedProductReader(IProductReader inner, HybridCache cache) : IProductReader
{
    public const string Tag = "products";

    private static readonly HybridCacheEntryOptions Options = new()
    {
        Expiration = TimeSpan.FromMinutes(5),            // distributed (L2) lifetime, e.g. Redis
        LocalCacheExpiration = TimeSpan.FromMinutes(1),  // in-process (L1) lifetime
    };

    public async Task<ProductSummary?> GetBySkuAsync(string sku, CancellationToken ct) =>
        await cache.GetOrCreateAsync(
            $"product:{sku.ToUpperInvariant()}",
            async token => await inner.GetBySkuAsync(sku, token),   // only on a cache miss; stampede-protected
            Options,
            tags: [Tag],
            cancellationToken: ct);
}

// Decorator 2: logging and timing. Knows nothing about caching or EF.
public sealed class LoggingProductReader(IProductReader inner, ILogger<LoggingProductReader> log) : IProductReader
{
    public async Task<ProductSummary?> GetBySkuAsync(string sku, CancellationToken ct)
    {
        var start = Stopwatch.GetTimestamp();
        try
        {
            var result = await inner.GetBySkuAsync(sku, ct);
            log.LogDebug("GetBySku {Sku} found={Found} in {Elapsed:0.0} ms",
                sku, result is not null, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            return result;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogError(ex, "GetBySku {Sku} failed after {Elapsed:0.0} ms",
                sku, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            throw;
        }
    }
}

// Writes invalidate the cache, so readers never see stale prices for more than one write.
public sealed class ProductPriceWriter(ErpDb db, HybridCache cache)
{
    public async Task<bool> ChangePriceAsync(string sku, decimal newPrice, CancellationToken ct)
    {
        var updated = await db.Products.Where(p => p.Sku == sku)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.UnitPrice, newPrice), ct);
        if (updated == 0) return false;

        await cache.RemoveAsync($"product:{sku.ToUpperInvariant()}", ct);
        return true;
    }
}
```

##### 11.8.4.1 Registration with Scrutor

[Scrutor](https://github.com/khellang/Scrutor) (NuGet `Scrutor`, v7) adds `Decorate` to `IServiceCollection`.

```csharp
// Patterns/Decorator/DecoratorRegistration.cs
using Microsoft.Extensions.Caching.Hybrid;

namespace Erp.Patterns.Decorator;

public static class DecoratorRegistration
{
    // Option A, Scrutor: order of Decorate calls = order of wrapping (last one is outermost).
    public static IServiceCollection AddProductReadingWithScrutor(this IServiceCollection services)
    {
        services.AddHybridCache();
        services.AddScoped<IProductReader, EfProductReader>();       // scoped: it uses ErpDb
        services.Decorate<IProductReader, CachedProductReader>();    // Cached -> Ef
        services.Decorate<IProductReader, LoggingProductReader>();   // Logging -> Cached -> Ef
        services.AddScoped<ProductPriceWriter>();
        return services;
    }

    // Option B, no library: register the concrete component and build the chain in a factory.
    public static IServiceCollection AddProductReadingManually(this IServiceCollection services)
    {
        services.AddHybridCache();
        services.AddScoped<EfProductReader>();
        services.AddScoped<IProductReader>(sp =>
            new LoggingProductReader(
                new CachedProductReader(sp.GetRequiredService<EfProductReader>(), sp.GetRequiredService<HybridCache>()),
                sp.GetRequiredService<ILogger<LoggingProductReader>>()));
        services.AddScoped<ProductPriceWriter>();
        return services;
    }

    // Option C, keyed services (.NET 8+): the inner implementation gets a key, the decorator asks for it.
    public static IServiceCollection AddProductReadingWithKeys(this IServiceCollection services)
    {
        services.AddHybridCache();
        services.AddKeyedScoped<IProductReader, EfProductReader>("inner");
        services.AddScoped<IProductReader>(sp => ActivatorUtilities.CreateInstance<CachedProductReader>(
            sp, sp.GetRequiredKeyedService<IProductReader>("inner")));
        services.AddScoped<ProductPriceWriter>();
        return services;
    }
}

public static class ProductReaderEndpoints
{
    // Callers depend on IProductReader only; they get the whole chain.
    public static IEndpointRouteBuilder MapProductReader(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products/{sku}/summary",
            async Task<Results<Ok<ProductSummary>, NotFound>> (string sku, IProductReader reader, CancellationToken ct) =>
                await reader.GetBySkuAsync(sku, ct) is { } product ? TypedResults.Ok(product) : TypedResults.NotFound());

        app.MapPut("/api/products/{sku}/price",
            async Task<Results<NoContent, NotFound>> (string sku, decimal price, ProductPriceWriter writer, CancellationToken ct) =>
                await writer.ChangePriceAsync(sku, price, ct) ? TypedResults.NoContent() : TypedResults.NotFound());

        return app;
    }
}
```

Scrutor also decorates **open generics**, which is how one decorator covers every handler: `services.Decorate(typeof(ICommandHandler<>), typeof(LoggingCommandHandler<>));`

##### 11.8.4.2 Unit-testing a decorator

A decorator is tested with a stub inner component (Service Stub, 10.10), no database needed:

```csharp
// Tests/CachedProductReaderTests.cs
using Erp.Patterns.Decorator;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Erp.Tests;

public sealed class CountingReader : IProductReader
{
    public int Calls { get; private set; }

    public Task<ProductSummary?> GetBySkuAsync(string sku, CancellationToken ct)
    {
        Calls++;
        return Task.FromResult<ProductSummary?>(new ProductSummary(sku, "Bolt M8", 0.25m, 1_000));
    }
}

public sealed class CachedProductReaderTests
{
    [Fact]
    public async Task Second_call_is_served_from_the_cache()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var inner = new CountingReader();
        var reader = new CachedProductReader(inner, provider.GetRequiredService<HybridCache>());

        var first = await reader.GetBySkuAsync("BOLT-M8", CancellationToken.None);
        var second = await reader.GetBySkuAsync("bolt-m8", CancellationToken.None);

        Assert.Equal(first, second);          // records: value equality
        Assert.Equal(1, inner.Calls);         // the inner reader was called only once
    }
}
```

#### 11.8.5 Common pitfalls

| Pitfall | Why it hurts | Fix |
|---|---|---|
| Caching tracked EF entities | The cached instance belongs to a disposed `DbContext`; edits leak between requests | Decorate a read interface that returns immutable DTOs/records |
| Wrong decoration order | Logging inside the cache logs only misses; cache inside retry retries cache hits | Decide the order explicitly; remember: last `Decorate` call = outermost |
| Lifetime mismatch in a manual factory | A singleton decorator wrapping a scoped inner = captive `DbContext` | Register the decorator with the inner's lifetime (Scrutor does this for you) |
| `Decorate` before the service is registered | Scrutor throws `DecorationException` at startup | Register the component first, then decorate |
| No invalidation | Users see old prices for up to the expiration time | Remove by key or tag (`RemoveByTagAsync`) on every write path |
| Caching "not found" forever | A product created after a miss stays invisible | Short expiration, or remove the key when the product is created |
| Huge interfaces | Every decorator forwards 20 methods; easy to forget one | Split interfaces (read/write), or decorate per use case |
| Decorating what the framework already decorates | A "retry decorator" on top of the resilience handler doubles retries | Use `DelegatingHandler`/middleware for HTTP-wide concerns |

#### 11.8.6 Quick checklist

- [ ] The decorated interface is small and its results are safe to share (immutable DTOs for caching)
- [ ] Each decorator does exactly one thing and forwards everything else to `inner`
- [ ] Wrapping order is deliberate and documented next to the registration
- [ ] Decorator lifetime equals the inner component's lifetime
- [ ] Every write path invalidates the cache entries it affects
- [ ] Each decorator has a unit test with a stub inner component

[↑ Back to Table of Contents](#table-of-contents)

### 11.9 Facade

**Overview.** Provide a **unified, simpler interface** to a set of interfaces in a subsystem, so clients don't need to know how the subsystem's parts work together.

**.NET equivalent.** `WebApplication` (one object over hosting, configuration, DI, routing), `System.IO.File`, `HttpClient` (over handlers, sockets, TLS). In PoEAA terms, a Service Layer (1.4) is a facade over the domain, and a Remote Facade (7.1) is a facade optimized for the network.

**Use when:** a common task needs several services in a fixed order (release an order: reserve stock, print labels, alert purchasing), and you want one call for it.
**Avoid when:** the facade would just forward one call; or it starts accumulating business rules (move those to the domain).

```csharp
// Patterns/Gof/Structural/Facade.cs
using Erp.Patterns.Plugin;
using Erp.Patterns.ServiceLayer;

namespace Erp.Patterns.Gof.Facade;

public sealed record ReleaseLine(string Sku, int Quantity);
public sealed record OrderRelease(Guid SalesOrderId, string ShipTo, IReadOnlyList<ReleaseLine> Lines);
public sealed record ReleaseResult(Guid SalesOrderId, int LinesReleased, IReadOnlyList<string> Problems);

// One simple call over three subsystems: inventory (1.4), label printing (10.9), alerts.
public sealed class OrderFulfillmentFacade(IInventoryService inventory, ILabelPrinter printer, ILogger<OrderFulfillmentFacade> log)
{
    public async Task<ReleaseResult> ReleaseAsync(OrderRelease order, CancellationToken ct)
    {
        var problems = new List<string>();
        var released = 0;

        foreach (var line in order.Lines)
        {
            try
            {
                await inventory.ReserveAsync(new ReserveStockCommand(line.Sku, line.Quantity, order.SalesOrderId), ct);
                await printer.PrintAsync($"^XA^FD{order.SalesOrderId:N} {line.Sku} x{line.Quantity}^FS^XZ", ct);
                released++;
            }
            catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
            {
                problems.Add($"{line.Sku}: {ex.Message}");
            }
        }

        log.LogInformation("Order {OrderId}: {Released}/{Total} lines released", order.SalesOrderId, released, order.Lines.Count);
        return new ReleaseResult(order.SalesOrderId, released, problems);
    }
}
```

**Pitfalls.** A facade that becomes the only way to reach the subsystem *and* a dumping ground for logic ("god facade"); partial failures: decide explicitly whether a facade operation is all-or-nothing (one transaction) or best-effort, as above.

[↑ Back to Table of Contents](#table-of-contents)

### 11.10 Proxy

**Overview.** Provide a **surrogate or placeholder** for another object to control access to it. Variants: *virtual* proxy (create lazily), *protection* proxy (check permissions), *remote* proxy (represent an object in another process).

**.NET equivalent.** EF Core lazy-loading proxies (virtual proxy, 3.3), `Lazy<T>`, gRPC and WCF client stubs (remote proxy), `System.Reflection.DispatchProxy` and Castle DynamicProxy for generated proxies. Difference from Decorator: a proxy *controls access* to the real object; a decorator *adds behavior* and is meant to be stacked.

**Use when:** access to a resource needs permission checks the resource itself shouldn't know about, or creating the real object is expensive and often unnecessary.
**Avoid when:** an authorization policy on the endpoint (`RequireAuthorization("Purchasing")`) already covers it; that is simpler and visible.

```csharp
// Patterns/Gof/Structural/Proxy.cs
using Erp.Patterns.Gateway;

namespace Erp.Patterns.Gof.Proxy;

public interface ISupplierCostReader
{
    Task<decimal?> GetUnitCostAsync(string supplierSku, CancellationToken ct);
}

// Real subject: asks the supplier API (Gateway, 10.1).
public sealed class SupplierCostReader(ISupplierCatalog suppliers) : ISupplierCostReader
{
    public async Task<decimal?> GetUnitCostAsync(string supplierSku, CancellationToken ct) =>
        (await suppliers.GetQuoteAsync(supplierSku, 1, ct))?.UnitCost;
}

// Protection proxy: same interface, controls WHO may reach the real subject.
public sealed class CostVisibilityProxy(SupplierCostReader real, IHttpContextAccessor http) : ISupplierCostReader
{
    public Task<decimal?> GetUnitCostAsync(string supplierSku, CancellationToken ct)
    {
        var user = http.HttpContext?.User;
        if (user is null || !(user.IsInRole("Purchasing") || user.IsInRole("Finance")))
            throw new UnauthorizedAccessException("Supplier costs are visible to Purchasing and Finance only.");
        return real.GetUnitCostAsync(supplierSku, ct);
    }
}

// Virtual proxy: the expensive object is created on first use only.
public sealed class LazyCostReader(Func<ISupplierCostReader> create) : ISupplierCostReader
{
    private readonly Lazy<ISupplierCostReader> _real = new(create);
    public Task<decimal?> GetUnitCostAsync(string supplierSku, CancellationToken ct) => _real.Value.GetUnitCostAsync(supplierSku, ct);
}

// Registration: services.AddHttpContextAccessor();
//               services.AddScoped<SupplierCostReader>();
//               services.AddScoped<ISupplierCostReader, CostVisibilityProxy>();
```

**Pitfalls.** Security that depends on everyone using the proxy (if code can inject `SupplierCostReader` directly, it bypasses the check; keep the real class `internal` in a real solution); `IHttpContextAccessor` used outside a request (it returns `null`, which the proxy above treats as "deny").

[↑ Back to Table of Contents](#table-of-contents)

### 11.11 Composite

**Overview.** Compose objects into **tree structures** and let clients treat individual objects and compositions **uniformly**.

**.NET equivalent.** `CompositeFileProvider`, `CompositeChangeToken`, the Razor/Blazor render tree, `Expression` trees. In an ERP the classic case is the **bill of materials (BOM)**: a finished product is an assembly of sub-assemblies and parts, and "what does it cost?" must work the same at every level.

**Use when:** part-whole hierarchies: BOMs, chart of accounts, organization units, product categories, menu trees, approval groups.
**Avoid when:** the structure is flat or always exactly two levels (order + lines).

```csharp
// Patterns/Gof/Structural/Composite.cs
namespace Erp.Patterns.Gof.Composite;

// Component: what both leaves and composites can do.
public abstract class BomNode(string sku)
{
    public string Sku { get; } = sku;
    public abstract decimal UnitCost();
    public abstract IEnumerable<(string Sku, decimal Quantity)> ExplodeParts(decimal quantity);
}

// Leaf: a purchased part.
public sealed class Part(string sku, decimal purchaseCost) : BomNode(sku)
{
    public override decimal UnitCost() => purchaseCost;
    public override IEnumerable<(string Sku, decimal Quantity)> ExplodeParts(decimal quantity) => [(Sku, quantity)];
}

// Composite: an assembly made of other nodes, plus its own labor cost.
public sealed class Assembly(string sku, decimal laborCost) : BomNode(sku)
{
    private readonly List<(BomNode Node, decimal Quantity)> _children = [];

    public Assembly Add(BomNode node, decimal quantity)
    {
        _children.Add((node, quantity));
        return this;
    }

    // Same call as on a Part; recursion handles any depth.
    public override decimal UnitCost() => laborCost + _children.Sum(c => c.Node.UnitCost() * c.Quantity);

    public override IEnumerable<(string Sku, decimal Quantity)> ExplodeParts(decimal quantity) =>
        _children.SelectMany(c => c.Node.ExplodeParts(c.Quantity * quantity));
}

public static class BomExample
{
    public static (decimal Cost, Dictionary<string, decimal> Requirements) ForTenWorkbenches()
    {
        var bolt = new Part("BOLT-M8", 0.12m);
        var nut = new Part("NUT-M8", 0.05m);
        var frame = new Assembly("FRAME-A", laborCost: 15m).Add(new Part("TUBE-40", 4.10m), 6).Add(bolt, 12).Add(nut, 12);
        var bench = new Assembly("WORKBENCH", laborCost: 25m).Add(frame, 1).Add(new Part("TOP-OAK", 38m), 1).Add(bolt, 8);

        var requirements = bench.ExplodeParts(10)                    // MRP-style explosion
            .GroupBy(p => p.Sku)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Quantity));
        return (bench.UnitCost(), requirements);                  // BOLT-M8: 200 (120 via frame + 80 direct)
    }
}
```

**Pitfalls.** Cycles (an assembly that contains itself through a sub-assembly) cause infinite recursion: validate when adding; very deep or wide BOMs computed on every request (cache rolled-up costs); loading a whole tree with EF (use a recursive CTE via `SqlQuery<T>` or load all nodes of the product and build the tree in memory).

[↑ Back to Table of Contents](#table-of-contents)

### 11.12 Strategy

**Overview.** Define a **family of algorithms**, encapsulate each one, and make them interchangeable; the client picks one without changing its own code.

**.NET equivalent.** `IComparer<T>`, `IEqualityComparer<T>`, `StringComparer.OrdinalIgnoreCase`, any `Func<T, TResult>` parameter, `IPasswordHasher<T>`. In your code: an interface with several implementations, chosen by configuration (Plugin, 10.9) or at runtime by key (Registry/keyed services, 10.5).

**Use when:** the same operation has several valid algorithms: inventory valuation (FIFO, weighted average), pick-location selection, pricing rules, rounding rules, shipping-rate calculation.
**Avoid when:** two variants that will never grow: an `if` is clearer. For one-line algorithms a `Func<>` is a lighter strategy than an interface.

```csharp
// Patterns/Gof/Behavioral/Strategy.cs
namespace Erp.Patterns.Gof.Strategy;

// One receipt of stock at a given cost ("cost layer"), oldest first.
public sealed record CostLayer(DateOnly ReceivedOn, int Quantity, decimal UnitCost);

public interface IInventoryValuation
{
    decimal Value(IReadOnlyList<CostLayer> layers, int onHand);
}

// FIFO: the oldest stock was sold first, so what is left is valued at the NEWEST costs.
public sealed class FifoValuation : IInventoryValuation
{
    public decimal Value(IReadOnlyList<CostLayer> layers, int onHand)
    {
        decimal value = 0;
        var remaining = onHand;
        foreach (var layer in layers.OrderByDescending(l => l.ReceivedOn))
        {
            var take = Math.Min(remaining, layer.Quantity);
            value += take * layer.UnitCost;
            remaining -= take;
            if (remaining == 0) break;
        }
        return Math.Round(value, 2);
    }
}

// Weighted average: every unit is worth the average cost of everything received.
public sealed class WeightedAverageValuation : IInventoryValuation
{
    public decimal Value(IReadOnlyList<CostLayer> layers, int onHand)
    {
        var units = layers.Sum(l => l.Quantity);
        return units == 0 ? 0m : Math.Round(onHand * layers.Sum(l => l.Quantity * l.UnitCost) / units, 2);
    }
}

// The context: works with any strategy. The company's accounting policy picks the key.
public sealed class InventoryValuationReport([FromKeyedServices("valuation")] IInventoryValuation valuation)
{
    public decimal StockValue(IReadOnlyList<CostLayer> layers, int onHand) => valuation.Value(layers, onHand);
}

public static class ValuationSetup
{
    public static IServiceCollection AddInventoryValuation(this IServiceCollection services, IConfiguration config) =>
        (config["Accounting:Valuation"] ?? "FIFO") switch
        {
            "AVERAGE" => services.AddKeyedSingleton<IInventoryValuation, WeightedAverageValuation>("valuation"),
            _ => services.AddKeyedSingleton<IInventoryValuation, FifoValuation>("valuation"),
        };
}
```

With layers `[(Jan, 100 @ 1.00), (Feb, 100 @ 1.20)]` and 150 on hand, FIFO gives `100 × 1.20 + 50 × 1.00 = 170.00` and weighted average gives `150 × 1.10 = 165.00`.

**Pitfalls.** Strategies that need different inputs (the interface grows optional parameters for each one); switching strategy mid-period in accounting (valuation method changes are a business decision, not a config tweak); a `switch` on a "type" string spread across the code instead of one strategy object.

[↑ Back to Table of Contents](#table-of-contents)

### 11.13 Observer

**Overview.** Define a one-to-many dependency so that when one object changes state, **all its dependents are notified** automatically, without the subject knowing who they are.

**.NET equivalent.** C# `event`s, `IObservable<T>`/`IObserver<T>` (and Rx.NET), `IOptionsMonitor<T>.OnChange`, `IChangeToken`, `Channel<T>` consumers. In a domain model: **domain events** raised by entities (Layer Supertype, 10.3) and dispatched to handlers after `SaveChanges`.

**Use when:** several independent reactions to one change: a price change must invalidate caches, write price history and notify sales; a stock level change triggers reorder checks and dashboard updates.
**Avoid when:** there is exactly one reaction that must happen in the same transaction: call it directly. Cross-service notifications need a durable message broker (and an outbox), not in-process events.

```csharp
// Patterns/Gof/Behavioral/Observer.cs
using Erp.Patterns.Decorator;
using Erp.Patterns.LayerSupertype;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;

namespace Erp.Patterns.Gof.Observer;

// Observer interface. Each handler declares the event type it cares about.
public interface IDomainEventHandler
{
    Task HandleAsync(IDomainEvent domainEvent, CancellationToken ct);
}

public abstract class DomainEventHandler<TEvent> : IDomainEventHandler where TEvent : IDomainEvent
{
    public Task HandleAsync(IDomainEvent domainEvent, CancellationToken ct) =>
        domainEvent is TEvent e ? HandleAsync(e, ct) : Task.CompletedTask;

    protected abstract Task HandleAsync(TEvent domainEvent, CancellationToken ct);
}

// Observer 1: invalidate the decorator cache from section 11.8.
public sealed class InvalidateProductCache(HybridCache cache) : DomainEventHandler<PriceChanged>
{
    protected override async Task HandleAsync(PriceChanged e, CancellationToken ct) =>
        await cache.RemoveByTagAsync(CachedProductReader.Tag, ct);
}

// Observer 2: audit trail. Neither observer knows about the other.
public sealed class LogPriceHistory(ILogger<LogPriceHistory> log) : DomainEventHandler<PriceChanged>
{
    protected override Task HandleAsync(PriceChanged e, CancellationToken ct)
    {
        log.LogInformation("Price of {ProductId} changed {Old} -> {New}", e.ProductId, e.OldPrice, e.NewPrice);
        return Task.CompletedTask;
    }
}

// The notification mechanism: after a successful save, publish the events the entities raised (subjects).
public sealed class DomainEventDispatcher(IEnumerable<IDomainEventHandler> handlers) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken ct = default)
    {
        var entities = eventData.Context!.ChangeTracker.Entries<Entity>()
            .Select(e => e.Entity).Where(e => e.DomainEvents.Count > 0).ToList();
        var events = entities.SelectMany(e => e.DomainEvents).ToList();
        entities.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in events)
            foreach (var handler in handlers)
                await handler.HandleAsync(domainEvent, ct);

        return await base.SavedChangesAsync(eventData, result, ct);
    }
}

// Registration:
//   services.AddScoped<IDomainEventHandler, InvalidateProductCache>();
//   services.AddScoped<IDomainEventHandler, LogPriceHistory>();
//   services.AddScoped<DomainEventDispatcher>();
//   services.AddDbContext<PricingDb>((sp, o) => o.UseSqlServer(cs).AddInterceptors(sp.GetRequiredService<DomainEventDispatcher>()));
```

**Pitfalls.** Handlers running *after* commit can fail while the data is already saved (for must-not-lose reactions, use the transactional **outbox** pattern); C# `event` subscriptions on long-lived objects that are never removed (memory leaks); observers that trigger more events in loops.

[↑ Back to Table of Contents](#table-of-contents)

### 11.14 Command

**Overview.** Encapsulate a **request as an object**, so you can queue it, log it, retry it, undo it, or pass it to a handler chosen elsewhere.

**.NET equivalent.** Request records + handler classes (the "command" half of CQRS), `Channel<T>` work queues processed by a `BackgroundService`, WPF/MAUI `ICommand`, message-broker messages. Commands are plain data, so they serialize, log and validate well.

**Use when:** the caller should not wait (bulk adjustments, imports), you need retries or an audit log of requests, or cross-cutting behavior must wrap every operation (one open-generic decorator for all handlers).
**Avoid when:** a simple synchronous method call is enough. Wrapping every CRUD call in command + handler + bus is ceremony.

```csharp
// Patterns/Gof/Behavioral/Command.cs
using System.Threading.Channels;

namespace Erp.Patterns.Gof.Command;

public interface ICommand;

public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    Task HandleAsync(TCommand command, CancellationToken ct);
}

// The command: a request captured as data. Serializable, loggable, queueable.
public sealed record AdjustStockCommand(string Sku, int Delta, string Reason, string RequestedBy) : ICommand;

// The receiver logic lives in the handler.
public sealed class AdjustStockHandler(ErpDb db, TimeProvider clock) : ICommandHandler<AdjustStockCommand>
{
    public async Task HandleAsync(AdjustStockCommand cmd, CancellationToken ct)
    {
        var product = await db.Products.SingleOrDefaultAsync(p => p.Sku == cmd.Sku, ct)
                      ?? throw new KeyNotFoundException($"SKU {cmd.Sku} not found.");
        product.QuantityOnHand += cmd.Delta;
        db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id, Quantity = cmd.Delta, Reason = $"{cmd.Reason} ({cmd.RequestedBy})",
            OccurredAt = clock.GetUtcNow(),
        });
        await db.SaveChangesAsync(ct);
    }
}

// One decorator for EVERY handler: services.Decorate(typeof(ICommandHandler<>), typeof(LoggingCommandHandler<>)).
public sealed class LoggingCommandHandler<TCommand>(ICommandHandler<TCommand> inner, ILogger<LoggingCommandHandler<TCommand>> log)
    : ICommandHandler<TCommand> where TCommand : ICommand
{
    public async Task HandleAsync(TCommand command, CancellationToken ct)
    {
        log.LogInformation("Handling {Command}", command);       // records print all their values
        await inner.HandleAsync(command, ct);
    }
}

// Invoker: a bounded in-memory queue (use a broker such as Azure Service Bus when commands must survive restarts).
public sealed class StockCommandQueue
{
    private readonly Channel<AdjustStockCommand> _channel =
        Channel.CreateBounded<AdjustStockCommand>(new BoundedChannelOptions(10_000) { FullMode = BoundedChannelFullMode.Wait });

    public ValueTask EnqueueAsync(AdjustStockCommand command, CancellationToken ct) => _channel.Writer.WriteAsync(command, ct);
    public IAsyncEnumerable<AdjustStockCommand> ReadAllAsync(CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
}

// Executes queued commands, one DI scope (one DbContext) per command.
public sealed class StockCommandWorker(StockCommandQueue queue, IServiceScopeFactory scopes, ILogger<StockCommandWorker> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var command in queue.ReadAllAsync(stoppingToken))
        {
            await using var scope = scopes.CreateAsyncScope();
            try
            {
                var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<AdjustStockCommand>>();
                await handler.HandleAsync(command, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Command {Command} failed", command);
            }
        }
    }
}

public static class QueuedAdjustmentEndpoints
{
    public static IEndpointRouteBuilder MapQueuedAdjustments(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/stock/adjustments/queued", async (AdjustStockCommand command, StockCommandQueue queue, CancellationToken ct) =>
        {
            await queue.EnqueueAsync(command, ct);
            return TypedResults.Accepted((string?)null);        // 202: accepted, processed later
        });
        return app;
    }
}
```

**Pitfalls.** In-memory queues lose commands on restart or crash; commands carrying entities instead of ids/values; `RequestedBy` taken from the request body instead of the authenticated user in production; one shared scope for the whole worker (see [dotnet-backend.md 1.5](dotnet-backend.md#15-common-pitfalls)).

[↑ Back to Table of Contents](#table-of-contents)

### 11.15 Template Method

**Overview.** Define the **skeleton of an algorithm** in a base class and let subclasses fill in specific steps without changing the overall structure.

**.NET equivalent.** `BackgroundService` (you override `ExecuteAsync`; the base handles start/stop), `DbContext` (`OnModelCreating`, `OnConfiguring`), `Stream`, `JsonConverter<T>`, `ControllerBase`. Template methods are the "hooks" you override all the time.

**Use when:** several processes share the same steps and only some steps differ: imports (read → validate → save → report), period-end jobs, document generation.
**Avoid when:** variants differ in most steps, or you need to combine variations: inheritance only lets you pick one base class. Prefer Strategy (composition) then.

```csharp
// Patterns/Gof/Behavioral/TemplateMethod.cs
using System.Globalization;

namespace Erp.Patterns.Gof.TemplateMethod;

public sealed record ImportReport(int Read, int Imported, IReadOnlyList<string> Errors);

// The template method RunAsync fixes the order of steps; subclasses provide the steps.
public abstract class CsvImportJob<TRow>
{
    public async Task<ImportReport> RunAsync(TextReader csv, CancellationToken ct)
    {
        var errors = new List<string>();
        var valid = new List<TRow>();
        var lineNumber = 0;

        while (await csv.ReadLineAsync(ct) is { } line)
        {
            lineNumber++;
            if (lineNumber == 1 && HasHeader) continue;
            try
            {
                var row = Parse(line.Split(','));                               // step 1 (abstract)
                if (Validate(row) is { } problem) errors.Add($"Line {lineNumber}: {problem}");   // step 2 (hook)
                else valid.Add(row);
            }
            catch (FormatException ex)
            {
                errors.Add($"Line {lineNumber}: {ex.Message}");
            }
        }

        if (valid.Count > 0) await SaveAsync(valid, ct);                        // step 3 (abstract)
        return new ImportReport(lineNumber - (HasHeader ? 1 : 0), valid.Count, errors);
    }

    protected virtual bool HasHeader => true;                                  // hook with a default
    protected abstract TRow Parse(string[] fields);
    protected virtual string? Validate(TRow row) => null;                      // hook with a default
    protected abstract Task SaveAsync(IReadOnlyList<TRow> rows, CancellationToken ct);
}

public sealed record PriceRow(string Sku, decimal NewPrice);

// One concrete job: only the parts that differ.
public sealed class PriceListImport(ErpDb db) : CsvImportJob<PriceRow>
{
    protected override PriceRow Parse(string[] f) =>
        new(f[0].Trim().ToUpperInvariant(), decimal.Parse(f[1], CultureInfo.InvariantCulture));

    protected override string? Validate(PriceRow row) => row.NewPrice <= 0 ? "Price must be positive." : null;

    protected override async Task SaveAsync(IReadOnlyList<PriceRow> rows, CancellationToken ct)
    {
        var prices = rows.ToDictionary(r => r.Sku, r => r.NewPrice);
        var skus = prices.Keys.ToList();
        foreach (var product in await db.Products.Where(p => skus.Contains(p.Sku)).ToListAsync(ct))
            product.UnitPrice = prices[product.Sku];
        await db.SaveChangesAsync(ct);
    }
}
```

**Pitfalls.** Subclasses that override the template method itself (make it non-virtual, as above); too many hooks, so nobody can tell what runs when; forgetting to call `base` in overridden hooks where the base does work.

[↑ Back to Table of Contents](#table-of-contents)

### 11.16 Iterator

**Overview.** Provide a way to access the elements of an aggregate **sequentially without exposing its underlying representation**.

**.NET equivalent.** Built into the language: `IEnumerable<T>`/`IEnumerator<T>` with `foreach` and **`yield return`**; `IAsyncEnumerable<T>` with **`await foreach`** for async streams. EF Core's `AsAsyncEnumerable()` streams rows from the database; minimal APIs stream an `IAsyncEnumerable<T>` result to the client as a JSON array without buffering it.

**Use when:** large result sets (exports, reports) that must not be loaded into memory at once; generated sequences (calendar periods, document numbers); hiding how a collection is stored.
**Avoid when:** you will need the data several times or its count: materialize once with `ToListAsync` instead of enumerating repeatedly.

```csharp
// Patterns/Gof/Behavioral/Iterator.cs
using System.Runtime.CompilerServices;

namespace Erp.Patterns.Gof.Iterator;

public sealed record MovementExportRow(string Sku, int Quantity, string Reason, DateTimeOffset At);

public static class Iterators
{
    // A generated sequence: callers iterate month-ends without knowing how they are computed.
    public static IEnumerable<DateOnly> MonthEnds(DateOnly from, DateOnly to)
    {
        var month = new DateOnly(from.Year, from.Month, 1);
        while (month <= to)
        {
            yield return month.AddMonths(1).AddDays(-1);
            month = month.AddMonths(1);
        }
    }

    // An async stream: rows flow from SQL Server to the HTTP response one by one.
    public static async IAsyncEnumerable<MovementExportRow> StreamMovementsAsync(
        ErpDb db, DateTimeOffset since, [EnumeratorCancellation] CancellationToken ct = default)
    {
        var rows = db.StockMovements.AsNoTracking()
            .Where(m => m.OccurredAt >= since)
            .OrderBy(m => m.OccurredAt)
            .Join(db.Products, m => m.ProductId, p => p.Id, (m, p) => new MovementExportRow(p.Sku, m.Quantity, m.Reason, m.OccurredAt))
            .AsAsyncEnumerable();

        await foreach (var row in rows.WithCancellation(ct))
            yield return row;
    }

    public static IEndpointRouteBuilder MapMovementExport(this IEndpointRouteBuilder app)
    {
        // Returning IAsyncEnumerable<T> streams the JSON array; memory stays flat for millions of rows.
        app.MapGet("/api/exports/movements", (DateTimeOffset since, ErpDb db, CancellationToken ct) =>
            StreamMovementsAsync(db, since, ct));
        return app;
    }
}
```

**Pitfalls.** Enumerating an `IEnumerable<T>` twice runs the query (or generator) twice; disposing the `DbContext` before a lazy sequence is enumerated; forgetting `[EnumeratorCancellation]`, so the caller's token never reaches the async iterator.

[↑ Back to Table of Contents](#table-of-contents)

### 11.17 State

**Overview.** Let an object **change its behavior when its internal state changes**: each state is an object that knows which operations are allowed and what the next state is.

**.NET equivalent.** No framework type. For few states, an `enum` plus a `switch` expression (as in the Application Controller, 6.7) is idiomatic C#. When each state has several behaviors, state classes (below) keep the rules for each state in one place. Libraries such as Stateless offer a configurable state machine.

**Use when:** documents with a lifecycle: purchase orders (Draft → Submitted → Approved → Received → Closed), sales orders, RMAs, invoices, production orders.
**Avoid when:** only one or two operations depend on the state: a guard clause is enough.

```csharp
// Patterns/Gof/Behavioral/State.cs
namespace Erp.Patterns.Gof.State;

// Each state allows only its own transitions. Default: refuse.
public abstract class PoState
{
    public abstract string Name { get; }
    public virtual PoState Submit() => throw Refuse("submit");
    public virtual PoState Approve(decimal total, decimal approvalLimit) => throw Refuse("approve");
    public virtual PoState Receive() => throw Refuse("receive");
    public virtual PoState Cancel() => throw Refuse("cancel");
    public virtual bool CanEditLines => false;

    protected InvalidOperationException Refuse(string action) => new($"Cannot {action} a purchase order that is {Name}.");

    public static PoState FromName(string name) => name switch     // rehydrate from the database column
    {
        "Draft" => Draft.Instance,
        "Submitted" => Submitted.Instance,
        "Approved" => Approved.Instance,
        "Received" => Received.Instance,
        "Cancelled" => Cancelled.Instance,
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown purchase order state."),
    };
}

public sealed class Draft : PoState
{
    public static readonly Draft Instance = new();
    public override string Name => "Draft";
    public override bool CanEditLines => true;
    public override PoState Submit() => Submitted.Instance;
    public override PoState Cancel() => Cancelled.Instance;
}

public sealed class Submitted : PoState
{
    public static readonly Submitted Instance = new();
    public override string Name => "Submitted";
    public override PoState Approve(decimal total, decimal approvalLimit) =>
        total <= approvalLimit ? Approved.Instance : throw new InvalidOperationException($"{total:0.00} exceeds your approval limit.");
    public override PoState Cancel() => Cancelled.Instance;
}

public sealed class Approved : PoState
{
    public static readonly Approved Instance = new();
    public override string Name => "Approved";
    public override PoState Receive() => Received.Instance;
    public override PoState Cancel() => Cancelled.Instance;
}

public sealed class Received : PoState
{
    public static readonly Received Instance = new();
    public override string Name => "Received";
}

public sealed class Cancelled : PoState
{
    public static readonly Cancelled Instance = new();
    public override string Name => "Cancelled";
}

// The context delegates to its current state; there is no big switch on a status string.
public sealed class PurchaseOrderDocument
{
    private PoState _state = Draft.Instance;

    public int Id { get; private set; }
    public decimal Total { get; private set; }
    public string Status { get => _state.Name; private set => _state = PoState.FromName(value); }   // mapped column

    public void SetTotal(decimal total)
    {
        if (!_state.CanEditLines) throw new InvalidOperationException($"Lines are locked once the order is {Status}.");
        Total = total;
    }

    public void Submit() => _state = _state.Submit();
    public void Approve(decimal approvalLimit) => _state = _state.Approve(Total, approvalLimit);
    public void Receive() => _state = _state.Receive();
    public void Cancel() => _state = _state.Cancel();
}
```

**Pitfalls.** Storing state objects instead of a stable name/code in the database; transitions scattered in services (`if (po.Status == "Approved")`) instead of in the state classes; forgetting that concurrent users can change the state, so pair it with an optimistic lock (8.1).

[↑ Back to Table of Contents](#table-of-contents)

### 11.18 Chain of Responsibility

**Overview.** Pass a request along a **chain of handlers**; each handler either handles it or passes it to the next, so the sender doesn't know which one will.

**.NET equivalent.** **ASP.NET Core middleware** (each component calls `next`), **endpoint filters** (6.3), and **`DelegatingHandler`** for outbound `HttpClient` calls. In business code: approval chains, validation pipelines, discount rules.

**Use when:** several handlers can process a request and the set or order should be configurable: approval by amount, outbound HTTP concerns (auth headers, correlation ids, logging).
**Avoid when:** every handler must always run and none can stop the chain; a simple list of steps (or a Template Method) is clearer.

```csharp
// Patterns/Gof/Behavioral/ChainOfResponsibility.cs
namespace Erp.Patterns.Gof.ChainOfResponsibility;

// Business chain: who must approve a purchase of this amount?
public sealed class Approver(string role, decimal limit)
{
    private Approver? _next;

    public Approver Then(Approver next)
    {
        _next = next;
        return next;          // allows a.Then(b).Then(c)
    }

    public string WhoApproves(decimal amount) =>
        amount <= limit ? role : _next?.WhoApproves(amount) ?? "Board of directors";

    public static Approver DefaultChain()
    {
        var supervisor = new Approver("Supervisor", 1_000m);
        supervisor.Then(new Approver("Purchasing manager", 10_000m)).Then(new Approver("CFO", 100_000m));
        return supervisor;
    }
}

// Framework chain: every outbound call to the supplier API gets a correlation id.
public sealed class CorrelationIdHandler(IHttpContextAccessor http) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var id = http.HttpContext?.TraceIdentifier ?? Guid.NewGuid().ToString("N");
        request.Headers.TryAddWithoutValidation("X-Correlation-Id", id);
        return base.SendAsync(request, ct);          // pass to the next handler in the chain
    }
}

// Registration: services.AddTransient<CorrelationIdHandler>();
//               services.AddHttpClient<ISupplierCatalog, SupplierCatalogClient>()
//                       .AddHttpMessageHandler<CorrelationIdHandler>();
```

`Approver.DefaultChain().WhoApproves(7_500m)` returns `"Purchasing manager"`.

**Pitfalls.** A request that falls off the end of the chain unhandled (always define the default, as `"Board of directors"` above); order-dependent handlers registered in the wrong order; long chains that are hard to debug (log which handler handled the request).

[↑ Back to Table of Contents](#table-of-contents)

### 11.19 Mediator

**Overview.** Define an object that **encapsulates how a set of objects interact**, so they don't refer to each other directly. Colleagues talk to the mediator; the mediator routes.

**.NET equivalent.** In ASP.NET Core this usually means an in-process **request dispatcher**: `sender.SendAsync(new GetStockLevel("BOLT-M8"))` finds the one handler for that request type, and pipeline behaviors wrap every call. MediatR popularized this; it moved to a commercial license in 2025, and the core is small enough to write yourself (below). `Channel<T>` and message brokers are the asynchronous version.

**Use when:** many endpoints/components would otherwise depend on many services; you want one place to add behavior around every request (validation, logging, transactions).
**Avoid when:** it only hides a direct dependency. `IInventoryService` injected into an endpoint is easier to navigate ("Go to definition") than `ISender` plus a request type. Use it deliberately, not by default.

```csharp
// Patterns/Gof/Behavioral/Mediator.cs
using System.Collections.Concurrent;

namespace Erp.Patterns.Gof.Mediator;

public interface IRequest<TResponse>;

public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken ct);
}

public interface ISender
{
    Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken ct);
}

// The mediator: callers know only the request; it finds the handler in DI.
public sealed class Mediator(IServiceProvider services) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> Invokers = new();

    public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken ct)
    {
        var invoker = (RequestInvoker<TResponse>)Invokers.GetOrAdd(request.GetType(), type =>
            Activator.CreateInstance(typeof(RequestInvoker<,>).MakeGenericType(type, typeof(TResponse)))!);
        return invoker.InvokeAsync(request, services, ct);
    }
}

// Small generic shims that avoid reflection on every call (created once per request type).
internal abstract class RequestInvoker<TResponse>
{
    public abstract Task<TResponse> InvokeAsync(object request, IServiceProvider services, CancellationToken ct);
}

internal sealed class RequestInvoker<TRequest, TResponse> : RequestInvoker<TResponse> where TRequest : IRequest<TResponse>
{
    public override Task<TResponse> InvokeAsync(object request, IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<IRequestHandler<TRequest, TResponse>>().HandleAsync((TRequest)request, ct);
}

// A colleague: one request and its handler.
public sealed record GetStockLevel(string Sku) : IRequest<int?>;

public sealed class GetStockLevelHandler(ErpDb db) : IRequestHandler<GetStockLevel, int?>
{
    public Task<int?> HandleAsync(GetStockLevel request, CancellationToken ct) =>
        db.Products.Where(p => p.Sku == request.Sku).Select(p => (int?)p.QuantityOnHand).SingleOrDefaultAsync(ct);
}

public static class MediatorSetup
{
    public static IServiceCollection AddMediator(this IServiceCollection services) =>
        services.AddScoped<ISender, Mediator>()
                .AddScoped<IRequestHandler<GetStockLevel, int?>, GetStockLevelHandler>();

    public static IEndpointRouteBuilder MapStockLevel(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stock/{sku}/level", async Task<Results<Ok<int>, NotFound>> (string sku, ISender sender, CancellationToken ct) =>
            await sender.SendAsync(new GetStockLevel(sku), ct) is { } level ? TypedResults.Ok(level) : TypedResults.NotFound());
        return app;
    }
}
```

**Pitfalls.** Handlers that send other requests through the mediator (hidden call graphs); "mediator everywhere" making navigation hard; the mediator registered as singleton while handlers are scoped (keep it scoped, as above, so it resolves from the request's scope).

[↑ Back to Table of Contents](#table-of-contents)

### 11.20 Checklist: GoF patterns

- [ ] I check what the framework already provides before writing a pattern (DI singletons, `IHttpClientFactory`, `yield`, middleware, `DelegatingHandler`)
- [ ] Creational: singletons are DI registrations; factories hide *which* class is created, builders validate in `Build()`, prototypes copy deeply enough
- [ ] Structural: adapters translate, decorators add behavior, proxies control access, facades simplify: each class does one of these, not several
- [ ] Behavioral: strategies are chosen by configuration or key; observers are domain events dispatched after `SaveChanges`; commands are records with handlers; state transitions live in state classes
- [ ] Every pattern used has a concrete reason I can name in a code review

[↑ Back to Table of Contents](#table-of-contents)

---

## 12. Quick-reference summary table

| # | Pattern | Category | Intent in one line | .NET equivalent | Write it yourself? |
|---|---|---|---|---|---|
| 1.1 | Transaction Script | Domain logic | One procedure per business transaction | Minimal API handler / vertical slice | Yes, for simple features |
| 1.2 | Domain Model | Domain logic | Objects with data **and** behavior | POCO entities with private setters, mapped by EF Core | Yes, for rich rules |
| 1.3 | Table Module | Domain logic | One class handles all rows of a table | Set-based `IQueryable` + `ExecuteUpdate/Delete` | Sometimes (batch work) |
| 1.4 | Service Layer | Domain logic | Application boundary that orchestrates use cases | Scoped application services / handlers | Yes |
| 2.1 | Table Data Gateway | Data source | One object per table holding its SQL | Dapper class per table | For hot paths/reports |
| 2.2 | Row Data Gateway | Data source | One object per row with Insert/Update | Dapper-mapped class | Rarely |
| 2.3 | Active Record | Data source | Row object with data access **and** domain logic | None mainstream (EF is Data Mapper) | Rarely |
| 2.4 | Data Mapper | Data source | Mapper layer keeps objects and DB independent | **EF Core**, `IEntityTypeConfiguration<T>` | No (configure EF) |
| 3.1 | Unit of Work | O/R behavioral | Track changes, commit as one unit | **`DbContext`** + `SaveChangesAsync` | No |
| 3.2 | Identity Map | O/R behavioral | One in-memory object per row | **`DbContext` change tracker**, `FindAsync` | No |
| 3.3 | Lazy Load | O/R behavioral | Load data on first access | `Include` / explicit loading / lazy proxies / `Lazy<T>` | No (choose strategy) |
| 4.1 | Identity Field | O/R structural | Keep the DB id in the object | Entity key, sequences, strongly-typed ids | Configure |
| 4.2 | Foreign Key Mapping | O/R structural | Association → FK column | `HasOne().WithMany().HasForeignKey()` | Configure |
| 4.3 | Association Table Mapping | O/R structural | Many-to-many → join table | `HasMany().WithMany().UsingEntity<T>()` | Configure |
| 4.4 | Dependent Mapping | O/R structural | Owner maps and saves its children | Owned types `OwnsMany` | Configure |
| 4.5 | Embedded Value | O/R structural | Value object → columns of owner's table | **Complex types** `ComplexProperty` | Configure |
| 4.6 | Serialized LOB | O/R structural | Object graph → one serialized column | JSON columns `ToJson()` | Configure |
| 4.7 | Single Table Inheritance | O/R structural | Hierarchy → one table + discriminator | **TPH** (default) | Configure |
| 4.8 | Class Table Inheritance | O/R structural | One table per class | **TPT** `UseTptMappingStrategy()` | Configure |
| 4.9 | Concrete Table Inheritance | O/R structural | One table per concrete class | **TPC** `UseTpcMappingStrategy()` | Configure |
| 4.10 | Inheritance Mappers | O/R structural | Mapper hierarchy for a class hierarchy | EF model builder; manual with Dapper | Rarely |
| 5.1 | Metadata Mapping | O/R metadata | Mapping described as data | EF Core model, `ConfigureConventions` | Conventions only |
| 5.2 | Query Object | O/R metadata | Object that represents a query | **`IQueryable<T>`/LINQ**, criteria record, `Expression<Func<T,bool>>` | Criteria objects |
| 5.3 | Repository | O/R metadata | Collection-like access to aggregates | **`DbSet<T>`**; custom repo per aggregate | Only per aggregate |
| 6.1 | Model View Controller | Web presentation | Split model, view, input handling | ASP.NET Core MVC; Angular on the client | No |
| 6.2 | Page Controller | Web presentation | One controller per page | **Razor Pages** `PageModel` | No |
| 6.3 | Front Controller | Web presentation | One entry point dispatches all requests | **Routing + middleware pipeline**, route groups, filters | No |
| 6.4 | Template View | Web presentation | HTML with embedded markers | **Razor** (`.cshtml`, `.razor`), `RazorComponentResult` | No |
| 6.5 | Transform View | Web presentation | Transform data element by element | XSLT, LINQ to XML, `System.Text.Json` | For integrations |
| 6.6 | Two Step View | Web presentation | Logical page, then final layout | **Razor layouts** / Blazor `@layout` | No |
| 6.7 | Application Controller | Web presentation | Central screen-flow logic | State machine class / workflow engine | Yes, for wizards |
| 7.1 | Remote Facade | Distribution | Coarse-grained interface over fine objects | Use-case endpoints, BFF, batch endpoints, gRPC | Yes |
| 7.2 | Data Transfer Object | Distribution | Data carrier across processes | **`record`** + projections + `JsonSerializerContext` | Yes |
| 8.1 | Optimistic Offline Lock | Offline concurrency | Detect conflicts at commit | **`rowversion`** + `DbUpdateConcurrencyException`, ETag/If-Match | Yes (small) |
| 8.2 | Pessimistic Offline Lock | Offline concurrency | Prevent conflicts with a lock | Lock table with expiry | Yes |
| 8.3 | Coarse-Grained Lock | Offline concurrency | One lock for a group of objects | Version on aggregate root + touch | Yes |
| 8.4 | Implicit Lock | Offline concurrency | Framework applies locks automatically | Endpoint filter + `SaveChangesInterceptor` | Yes (once) |
| 9.1 | Client Session State | Session state | State kept on the client | Cookies + **Data Protection**, JWT claims, SPA state | Yes |
| 9.2 | Server Session State | Session state | State kept on the server | `ISession` + `IDistributedCache` (Redis) | Configure |
| 9.3 | Database Session State | Session state | State kept as DB data | Draft tables + cleanup job | Yes |
| 10.1 | Gateway | Base | Wrap an external system | **Typed `HttpClient`** + resilience | Yes |
| 10.2 | Mapper | Base | Connect two independent objects | Mapping methods, Mapperly | Yes |
| 10.3 | Layer Supertype | Base | Shared base type for a layer | Abstract `Entity`, `ControllerBase` | Yes |
| 10.4 | Separated Interface | Base | Interface and implementation in different packages | Domain interface, Infrastructure impl, DI | Yes |
| 10.5 | Registry | Base | Well-known place to find services | **DI container**, keyed services | No |
| 10.6 | Value Object | Base | Equality by value, immutable | **`record` / `readonly record struct`** | Yes |
| 10.7 | Money | Base | Amount + currency with safe arithmetic | `readonly record struct Money` (no built-in) | Yes |
| 10.8 | Special Case | Base | Subclass for special cases instead of null | `NullLogger`, `Stream.Null`, sealed subtypes | Yes |
| 10.9 | Plugin | Base | Choose implementation by configuration | Config-driven DI, keyed services, `AssemblyLoadContext` | Yes |
| 10.10 | Service Stub | Base | Replace a service in tests | `ConfigureTestServices`, `FakeTimeProvider` | Yes |
| 10.11 | Record Set | Base | In-memory tabular data | `DataTable`, `DbDataReader`, `SqlBulkCopy` | For bulk loads |
| 11.2 | Singleton | GoF creational | Exactly one instance, globally reachable | **`AddSingleton`**; static `Instance` only for immutable, dependency-free types | Register, rarely write |
| 11.3 | Factory Method | GoF creational | Subclass/function decides which class to create | `IHttpClientFactory`, `IDbContextFactory<T>`, static factory methods, `Func<T>` | Sometimes |
| 11.4 | Abstract Factory | GoF creational | Create families of matching objects | `DbProviderFactory`; keyed factory per variant | For per-country/per-carrier families |
| 11.5 | Builder | GoF creational | Build complex objects step by step, validate at the end | `WebApplicationBuilder`, `ModelBuilder`, `SqlConnectionStringBuilder` | For test data and complex aggregates |
| 11.6 | Prototype | GoF creational | Create objects by copying a prototype | **`record` + `with`**; explicit deep-copy methods | Yes (copy methods) |
| 11.7 | Adapter | GoF structural | Make an incompatible interface fit yours | `StreamReader`, logging providers; your legacy/vendor adapters | Yes |
| 11.8 | **Decorator** | GoF structural | Wrap an object to add behavior, same interface | **Scrutor `Decorate`**, factory/keyed registration, `DelegatingHandler`, middleware | Yes |
| 11.9 | Facade | GoF structural | One simple interface over a subsystem | `WebApplication`, `File`; Service Layer / Remote Facade | Yes |
| 11.10 | Proxy | GoF structural | Surrogate that controls access to an object | EF lazy proxies, `Lazy<T>`, `DispatchProxy`, gRPC stubs | For access control / lazy creation |
| 11.11 | Composite | GoF structural | Treat leaves and trees uniformly | `CompositeFileProvider`, render trees; BOMs | Yes (hierarchies) |
| 11.12 | Strategy | GoF behavioral | Interchangeable algorithms behind one interface | `IComparer<T>`, `Func<>`, keyed services | Yes |
| 11.13 | Observer | GoF behavioral | Notify dependents of a change | C# `event`, `IObservable<T>`, domain events + interceptor | Yes (domain events) |
| 11.14 | Command | GoF behavioral | A request as an object: queue, log, retry | Request records + handlers, `Channel<T>` + `BackgroundService` | Yes |
| 11.15 | Template Method | GoF behavioral | Fixed algorithm skeleton, overridable steps | `BackgroundService`, `DbContext.OnModelCreating` | Sometimes |
| 11.16 | Iterator | GoF behavioral | Sequential access without exposing structure | **`IEnumerable<T>`/`yield`, `IAsyncEnumerable<T>`** | No (use the language) |
| 11.17 | State | GoF behavioral | Behavior depends on internal state objects | Enum + `switch`, state classes, Stateless library | For document lifecycles |
| 11.18 | Chain of Responsibility | GoF behavioral | Pass a request along handlers until one handles it | **Middleware, endpoint filters, `DelegatingHandler`** | For approval/validation chains |
| 11.19 | Mediator | GoF behavioral | Central object routes interactions between colleagues | In-process request dispatcher, `Channel<T>`, brokers | Deliberately, not by default |

[↑ Back to Table of Contents](#table-of-contents)

---

## 13. Putting it together: recommended defaults for the ERP API

| Concern | Default | Switch to… when |
|---|---|---|
| Domain logic | Transaction Script endpoints | Domain Model + Service Layer when rules repeat or interact |
| Persistence | EF Core (Data Mapper + Unit of Work + Identity Map) | Table Data Gateway (Dapper) for hot reads/reports; Record Set for bulk loads |
| Data access abstraction | `DbContext` injected directly | Repository per aggregate when the domain must not see EF, or to decorate it |
| Values | Value Objects, Money, Embedded Value | Serialized LOB for semi-structured blobs |
| API shape | Remote Facade endpoints + DTO records | gRPC between services |
| Concurrency | Optimistic Offline Lock (`rowversion` + ETag) on aggregate roots | Pessimistic lock for long, expensive edits |
| State between requests | Client (JWT/cookies) + Database (drafts) | Server session only for server-rendered UIs with a distributed cache |
| External systems | Gateway (typed `HttpClient`) + Service Stub in tests | Plugin when implementations vary by environment |
| Cross-cutting behavior | Middleware/filters (HTTP), `DelegatingHandler` (outbound HTTP) | Decorator (11.8) for application interfaces (cache, log, metrics) |
| Variation and workflow | Strategy (11.12) for algorithms, State (11.17) for document lifecycles | Command + queue (11.14) when the caller must not wait |

**Common pitfalls across the catalog**

- Stacking patterns "for clean architecture" on a CRUD feature. Count the forces first.
- Generic repository + unit of work wrappers over EF Core.
- Returning EF entities from endpoints (no DTO), with lazy loading on.
- No concurrency control at all ("last write wins" on stock and prices).
- `double` for money; strings for SKUs; nulls instead of Special Cases.

**Quick checklist for a new ERP feature**

- [ ] Picked domain-logic style on purpose (1.x)
- [ ] Entities mapped with configuration classes, values as complex types (2.4, 4.5)
- [ ] Reads use projections to DTOs; writes go through the domain and one `SaveChangesAsync` (3.1, 7.2)
- [ ] Editable aggregates have a version and the API uses ETag/If-Match (8.1)
- [ ] External calls go through a Gateway with resilience, stubbed in tests (10.1, 10.10)
- [ ] Caching/logging added as decorators, not mixed into the core class (11.8)

[↑ Back to Table of Contents](#table-of-contents)

---

## Appendix A: Composition root (Program.cs)

One `Program.cs` that registers every example above, so the whole file compiles and runs as a lab project. In a real solution you would only register what the app uses.

```csharp
// Program.cs
using Erp.Patterns.ApplicationController;
using Erp.Patterns.DatabaseSessionState;
using Erp.Patterns.Decorator;
using Erp.Patterns.DomainModel;
using Erp.Patterns.Dto;
using Erp.Patterns.FrontController;
using Erp.Patterns.Gof.AbstractFactory;
using Erp.Patterns.Gof.Adapter;
using Erp.Patterns.Gof.ChainOfResponsibility;
using Erp.Patterns.Gof.Command;
using Erp.Patterns.Gof.Facade;
using Erp.Patterns.Gof.Iterator;
using Erp.Patterns.Gof.Mediator;
using Erp.Patterns.Gof.Observer;
using Erp.Patterns.Gof.Proxy;
using Erp.Patterns.Gof.Singleton;
using Erp.Patterns.Gof.Strategy;
using Erp.Patterns.Gof.TemplateMethod;
using Erp.Patterns.Gateway;
using Erp.Patterns.ImplicitLock;
using Erp.Patterns.LayerSupertype;
using Erp.Patterns.OptimisticLock;
using Erp.Patterns.PessimisticLock;
using Erp.Patterns.Plugin;
using Erp.Patterns.QueryObject;
using Erp.Patterns.Registry;
using Erp.Patterns.RemoteFacade;
using Erp.Patterns.Repository;
using Erp.Patterns.SeparatedInterface.Infrastructure;
using Erp.Patterns.ServerSessionState;
using Erp.Patterns.ServiceLayer;
using Erp.Patterns.TableModule;
using Erp.Patterns.TemplateView;
using Erp.Patterns.TransactionScript;
using Erp.Patterns.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);
var erp = builder.Configuration.GetConnectionString("Erp");

builder.Host.UseDefaultServiceProvider(o => { o.ValidateScopes = true; o.ValidateOnBuild = true; });

// --- Base services ---
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();                      // .NET 10: Data Annotations on minimal API parameters
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolverChain.Insert(0, ErpJsonContext.Default));

// --- Data (Unit of Work / Identity Map / Data Mapper) ---
builder.Services.AddImplicitOptimisticLock();
builder.Services.AddDbContext<ErpDb>((sp, o) => o.UseSqlServer(erp)
    .AddInterceptors(sp.GetRequiredService<ApplyClientVersionInterceptor>()));
builder.Services.AddDbContext<DomainModelDb>(o => o.UseSqlServer(erp));
builder.Services.AddDbContext<LockDb>(o => o.UseSqlServer(erp));
builder.Services.AddDbContext<DraftsDb>(o => o.UseSqlServer(erp));

// --- Domain logic / services ---
builder.Services.AddScoped<ProductsModule>();
builder.Services.AddScoped<KitAssemblyService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddSingleton<IStockAlerts, LoggingStockAlerts>();
builder.Services.AddScoped<IInventoryItemRepository, EfInventoryItemRepository>();
builder.Services.AddScoped<EditLockManager>();
builder.Services.AddScoped<DraftReceiptStore>();

// --- Base patterns ---
builder.Services.AddSupplierGateway(builder.Configuration);       // Gateway
builder.Services.AddExchangeRates();                              // Separated Interface
builder.Services.AddTaxCalculators();                             // Registry (keyed services)
builder.Services.AddScoped<InvoiceTaxService>();
builder.Services.AddLabelPrinting(builder.Configuration);         // Plugin

// --- Decorator (section 11.8) ---
builder.Services.AddProductReadingWithScrutor();

// --- Other GoF patterns (section 11) ---
builder.Services.AddSingleton<StockLevelCache>();                               // 11.2 Singleton
builder.Services.AddEInvoicing();                                               // 11.4 Abstract Factory
builder.Services.AddSingleton<LegacyWmsClient>();
builder.Services.AddSingleton<IStockLevelSource, LegacyWmsStockAdapter>();      // 11.7 Adapter
builder.Services.AddScoped<OrderFulfillmentFacade>();                           // 11.9 Facade
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SupplierCostReader>();
builder.Services.AddScoped<ISupplierCostReader, CostVisibilityProxy>();         // 11.10 Proxy
builder.Services.AddInventoryValuation(builder.Configuration);                  // 11.12 Strategy
builder.Services.AddScoped<InventoryValuationReport>();
builder.Services.AddScoped<IDomainEventHandler, InvalidateProductCache>();      // 11.13 Observer
builder.Services.AddScoped<IDomainEventHandler, LogPriceHistory>();
builder.Services.AddScoped<DomainEventDispatcher>();
builder.Services.AddDbContext<PricingDb>((sp, o) => o.UseSqlServer(erp).AddInterceptors(
    sp.GetRequiredService<DomainEventDispatcher>(), new AuditInterceptor(sp.GetRequiredService<TimeProvider>())));
builder.Services.AddScoped<ICommandHandler<AdjustStockCommand>, AdjustStockHandler>();   // 11.14 Command
builder.Services.Decorate(typeof(ICommandHandler<>), typeof(LoggingCommandHandler<>));
builder.Services.AddSingleton<StockCommandQueue>();
builder.Services.AddHostedService<StockCommandWorker>();
builder.Services.AddScoped<PriceListImport>();                                  // 11.15 Template Method
builder.Services.AddTransient<CorrelationIdHandler>();                          // 11.18 Chain of Responsibility
builder.Services.AddHttpClient<ISupplierCatalog, SupplierCatalogClient>().AddHttpMessageHandler<CorrelationIdHandler>();
builder.Services.AddMediator();                                                 // 11.19 Mediator

// --- Web presentation and session state ---
builder.Services.AddControllersWithViews();                       // MVC
builder.Services.AddRazorPages();                                 // Page Controller
builder.Services.AddRazorComponents();                            // Template View via RazorComponentResult
builder.Services.AddDistributedMemoryCache();                     // Redis in production
builder.Services.AddSession(o => { o.IdleTimeout = TimeSpan.FromMinutes(20); o.Cookie.HttpOnly = true; });
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllers();
app.MapRazorPages();
app.MapReceiveStock();             // 1.1
app.MapInventory();                // 1.4
app.MapProductSearch();            // 5.2
app.MapErpApi();                   // 6.3
app.MapReports();                  // 6.4
app.MapReceiptFlow();              // 6.7
app.MapInventoryFacade();          // 7.1
app.MapProductDtos();              // 7.2
app.MapProductEditing();           // 8.1
app.MapPicking();                  // 9.2
app.MapProductReader();            // 11.8
app.MapQueuedAdjustments();        // 11.14
app.MapMovementExport();           // 11.16
app.MapStockLevel();               // 11.19

// 8.4: every write in this group needs If-Match; the interceptor applies it to the UPDATE.
app.MapGroup("/api/v2/products").AddEndpointFilter<RequireIfMatchFilter>()
   .MapPut("/{sku}/name", async Task<Results<NoContent, NotFound>> (string sku, string name, ErpDb db, CancellationToken ct) =>
   {
       var product = await db.Products.SingleOrDefaultAsync(p => p.Sku == sku, ct);
       if (product is null) return TypedResults.NotFound();
       product.Name = name;
       await db.SaveChangesAsync(ct);
       return TypedResults.NoContent();
   });

// 10.10: the endpoint the Service Stub test calls.
app.MapGet("/api/suppliers/quote/{supplierSku}",
    async Task<Results<Ok<SupplierQuote>, NotFound>> (string supplierSku, int qty, ISupplierCatalog suppliers, CancellationToken ct) =>
        await suppliers.GetQuoteAsync(supplierSku, qty, ct) is { } quote ? TypedResults.Ok(quote) : TypedResults.NotFound());

app.Run();
```

```json
// appsettings.json (the keys the examples read)
{
  "ConnectionStrings": { "Erp": "Server=sqlserver,1433;Database=Erp;User Id=sa;Password=<from secrets>;TrustServerCertificate=True" },
  "SupplierApi": { "BaseUrl": "https://suppliers.example/", "ApiKey": "<from secrets>" },
  "Printing": { "Driver": "console" }
}
```

[↑ Back to Table of Contents](#table-of-contents)

---

## References

- Martin Fowler, *Patterns of Enterprise Application Architecture* (Addison-Wesley, 2002) · [online catalog of the patterns](https://martinfowler.com/eaaCatalog/)
- Gamma, Helm, Johnson, Vlissides, *Design Patterns: Elements of Reusable Object-Oriented Software* (Addison-Wesley, 1994), the source of every pattern in section 11
- .NET framework types referenced in section 11: [`DelegatingHandler`](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler) · [`IAsyncEnumerable<T>` and async streams](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/generate-consume-asynchronous-stream) · [`System.Threading.Channels`](https://learn.microsoft.com/dotnet/core/extensions/channels) · [`DbProviderFactory`](https://learn.microsoft.com/dotnet/api/system.data.common.dbproviderfactory) · [`DispatchProxy`](https://learn.microsoft.com/dotnet/api/system.reflection.dispatchproxy) · [`IDbContextFactory<T>`](https://learn.microsoft.com/ef/core/dbcontext-configuration/#use-a-dbcontext-factory)
- EF Core: [Change tracking](https://learn.microsoft.com/ef/core/change-tracking/) · [Loading related data](https://learn.microsoft.com/ef/core/querying/related-data/) · [Owned types](https://learn.microsoft.com/ef/core/modeling/owned-entities) · [Complex types and JSON (What's new in EF Core 10)](https://learn.microsoft.com/ef/core/what-is-new/ef-core-10.0/whatsnew) · [Inheritance (TPH/TPT/TPC)](https://learn.microsoft.com/ef/core/modeling/inheritance) · [Concurrency conflicts](https://learn.microsoft.com/ef/core/saving/concurrency) · [Interceptors](https://learn.microsoft.com/ef/core/logging-events-diagnostics/interceptors) · [ExecuteUpdate/ExecuteDelete](https://learn.microsoft.com/ef/core/saving/execute-insert-update-delete)
- ASP.NET Core: [Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis) · [Endpoint filters](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/min-api-filters) · [Middleware](https://learn.microsoft.com/aspnet/core/fundamentals/middleware/) · [Razor Pages](https://learn.microsoft.com/aspnet/core/razor-pages/) · [Session state](https://learn.microsoft.com/aspnet/core/fundamentals/app-state) · [Data Protection](https://learn.microsoft.com/aspnet/core/security/data-protection/introduction) · [HybridCache](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid) · [Integration tests](https://learn.microsoft.com/aspnet/core/test/integration-tests)
- .NET: [Keyed services](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection#keyed-services) · [IHttpClientFactory](https://learn.microsoft.com/dotnet/core/extensions/httpclient-factory) · [HTTP resilience](https://learn.microsoft.com/dotnet/core/resilience/http-resilience) · [System.Text.Json source generation](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation) · [`TimeProvider` / `FakeTimeProvider`](https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview)
- [Scrutor](https://github.com/khellang/Scrutor) (assembly scanning and decoration for `Microsoft.Extensions.DependencyInjection`)
- Related files in this project: [dotnet-backend.md](dotnet-backend.md) (DI, scopes, Options, `IHttpClientFactory`) · [spa-angular-erp.md](spa-angular-erp.md) (the Angular client of the Inventory API)

[↑ Back to Table of Contents](#table-of-contents)
