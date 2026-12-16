# Choosing a .NET Test Framework for Unit + Integration Testing (.NET / SQL / Kubernetes / Dapr / GitHub Actions) — December 2026

**Recommendation: standardize on xUnit v3 (4.x line, running on Microsoft.Testing.Platform v2), split into two test projects (`*.UnitTests` and `*.IntegrationTests`) plus a shared test-utilities library, and drive SQL and Dapr integration tests with Testcontainers, Respawn and WebApplicationFactory, keeping Kubernetes deployment tests in a separate end-to-end workflow.** xUnit v3 is the best fit for this stack because it has native assembly-wide fixtures for expensive containers, the strongest first-party ecosystem hooks (Testcontainers.XunitV3, Dapr.Testcontainers.Xunit, Aspire templates), is what Microsoft's own Aspire repo uses, and runs cleanly under the .NET 10 `dotnet test` MTP mode in GitHub Actions. MSTest v4 is a close, fully-Microsoft-supported second; TUnit is the performance/Native AOT pick but is still moving fast.

## TL;DR

- **Pick xUnit v3 (xunit.v3 4.0.x, MTP v2) for both unit and integration tests**, with NSubstitute for mocking (including `DaprClient`), Shouldly or AwesomeAssertions (not FluentAssertions v8, which needs a paid commercial license), Testcontainers.MsSql + Respawn + `WebApplicationFactory<Program>` for SQL/API integration tests, and Microsoft.Testing.Extensions.CodeCoverage (or coverlet.MTP) + ReportGenerator for coverage.
- **Use two projects, not one**: `MyService.UnitTests` (no Docker, runs on every push, milliseconds) and `MyService.IntegrationTests` (Docker/Testcontainers, real SQL Server, optional real Dapr sidecar), sharing a `MyService.Testing` library; put Kubernetes/Helm deployment checks (kind) in a separate E2E suite. Separate projects give cleaner GitHub Actions jobs, separate coverage and TRX reports, and no filter mistakes.
- **In GitHub Actions**, opt into MTP via `global.json` (`"test": { "runner": "Microsoft.Testing.Platform" }`) and point `actions/setup-dotnet` at it, run unit and integration tests as separate jobs on `ubuntu-latest` (Docker is available for Testcontainers), publish TRX via `dorny/test-reporter`, upload Cobertura coverage, and make the deploy job `needs:` both test jobs. Choose MSTest instead if your organization requires a Microsoft-owned framework; choose TUnit only if Native AOT test execution or raw speed is a hard requirement.

## Key Findings

### 1. Framework status at a glance (December 2026)

| Dimension | xUnit v3 | MSTest v4 / MSTest.Sdk | NUnit 4 | TUnit |
|---|---|---|---|---|
| Current release | Core Framework v3 **4.0.4 (Dec 4, 2026)**; 4.0.0 shipped Aug 14, 2026 | **MSTest.Sdk 4.5.1** (Oct 7, 2026), bundles MTP 2.5.1 | NUnit 4.6.0 (May 2026); **NUnit3TestAdapter 6.3.1 (Oct 9, 2026)**\[1\]\[2\] | **v1.87.12** (marked "Latest" on the thomhurst/TUnit GitHub Releases page, Nov 19, 2026, after v1.87.0 on Nov 18 and v1.86.6 on Nov 17); v2 in progress |
| Runner model | MTP built in natively; MTP v2 default since 4.0; MTP v1 support removed; "mtp-off" packages to keep VSTest\[3\] | MTP-first; v4 SDK no longer adds Microsoft.NET.Test.Sdk when using MTP\[4\] | VSTest + MTP via adapter (MTP v2 from adapter 6.0)\[5\] | MTP only |
| .NET support | .NET 8+ (and .NET Framework) | .NET 4.6.2+, .NET 8.0+\[6\] | Adapter 6: .NET Framework 4.6.2+, .NET 8+\[5\]\[7\] | 1.x: netstandard2.0/net8.0/net10.0 assets; planned v2 drops net8.0/net9.0 builds\[8\]\[9\] |
| Parallelization | On by default across test collections (classes) | **Sequential by default; opt in** with `[assembly: Parallelize]` (or MSBuild props since 4.3)\[10\]\[11\] | Opt-in via `[Parallelizable]` | Parallel by default\[12\] |
| Shared expensive context | Class, collection and **assembly fixtures** (new in v3) with `IAsyncLifetime` | `[AssemblyInitialize]`/`[ClassInitialize]` (async supported)\[13\] | `[OneTimeSetUp]`, `[SetUpFixture]` | `[ClassDataSource<T>(Shared = PerClass/PerAssembly/PerTestSession/Keyed)]` + `IAsyncInitializer`\[14\] |
| Async / cancellation | `IAsyncLifetime` (ValueTask); `TestContext.Current.CancellationToken`, analyzer xUnit1051 | async lifecycle methods; `TestContext.CancellationToken` (MSTEST0054/0049 analyzers)\[15\] | async tests/setup | async everywhere, async assertions |
| Dependency injection | Fixture constructor injection (no built-in MS.DI container) | No built-in container | No built-in container | `DependencyInjectionDataSourceAttribute<TScope>` / `IClassConstructor`\[16\] |
| Data-driven | `[Theory]` + `InlineData`/`MemberData`/`ClassData`, `TheoryData<T>` | `[DataRow]`, `[DynamicData]` | `[TestCase]`, `[TestCaseSource]` | `[Arguments]`, `[MethodDataSource]`, `[ClassDataSource]` |
| Test ordering | Custom orderers only (deliberately discouraged) | Limited | `[Order]` | `[DependsOn]` |
| Native AOT test execution | No | Trimming/AOT compatibility analysis enabled in framework; not a headline feature\[17\] | No | **Yes** (source-generated discovery)\[18\] |
| Microsoft usage | Aspire repo migrated to xunit.v3 + MTP; dotnet/runtime and dotnet/sdk migrating to v3\[19\]\[20\]\[21\] | Microsoft's own framework (microsoft/testfx) | Aspire template available\[22\] | Not used by Microsoft |

What the table means for you: every framework now runs on Microsoft.Testing.Platform, so the old "VSTest vs. modern runner" argument no longer separates them. The real differentiators for an integration-heavy, container-based suite are (a) how cleanly you can share one SQL Server/Dapr container across hundreds of tests, (b) ecosystem helpers, and (c) stability. xUnit v3 wins (a) with assembly fixtures and (b) with first-party Testcontainers and Dapr helpers, and it has a long-stable API surface for (c).

### 2. Why xUnit v3 over the alternatives for this stack

- **Assembly fixtures solve the "expensive container" problem directly.** xUnit's docs describe assembly fixtures as "Newly introduced in Core Framework v3, you can now share a single instance of a fixture among all the test classes in your test assembly," created once before any test and cleaned up after all tests finish, and note that "unlike collection fixtures, there is no change in parallelization when using an assembly fixture."\[23\] That is exactly the shape of a shared SQL Server container.
- **Ecosystem fit.** Testcontainers for .NET ships `Testcontainers.XunitV3`, whose `ContainerFixture<TBuilder, TContainer>` can be shared "across all tests within the same test class, or even within the assembly, if you use xUnit.net v3";\[24\] the Dapr .NET SDK ships `Dapr.Testcontainers.Xunit` helpers (e.g., `[MinimumDaprRuntimeFact("1.17.0")]`). No equivalent first-party helpers exist for MSTest or TUnit in Dapr's packages.
- **Microsoft's own usage.** The Aspire repo moved "from xunit v2 to xunit.v3 as a first step, then afterwards, move from VSTest to … Microsoft.Testing.Platform" (dotnet/aspire issue #8293, PRs #8403/#8498), and dotnet/runtime and dotnet/sdk have xUnit v3 migrations underway.\[19\] (I could not confirm which version dotnet/aspnetcore currently uses; treat that as unverified.)
- **Modern runner support is mature.** xUnit 4.0 made MTP v2 the default and removed MTP v1 support, while continuing "to offer packages to turn off Microsoft Testing Platform support as well (for those who wish to be able to use VSTest on .NET 10+ SDK)."\[3\] Recent releases added a JSON schema for `testconfig.json` (4.0.2) and a Markdown results report (`--report-xunit-markdown`, 4.0.1) useful for GitHub job summaries.\[25\]\[26\]
- **Built-in cancellation.** `TestContext.Current.CancellationToken` is cancelled on timeout or runner stop, and the xUnit1051 analyzer pushes you to flow it into async calls\[27\]\[28\] — valuable when integration tests hit SQL and Dapr over the network.\[29\]

**When an alternative is better:**

- **MSTest v4 (MSTest.Sdk)** — choose it if your organization wants a framework owned and supported by Microsoft, or you like the single-line SDK project (`<Project Sdk="MSTest.Sdk/4.5.1">`) with switches such as `<EnableAspireTesting>true</EnableAspireTesting>` and built-in code coverage.\[30\]\[31\] Remember MSTest "runs tests sequentially within each test assembly by default," so you must opt into parallelism for unit tests (`[assembly: Parallelize]`, or `MSTestParallelizeScope`/`MSTestParallelizeWorkers` MSBuild properties from 4.3).\[10\]\[11\]
- **TUnit** — choose it if you need Native AOT test execution (TUnit "discovers tests at compile time through source generation… you can build test projects as Native AOT or single-file applications — something NUnit and xUnit don't currently support"), want parallel-by-default with fine-grained sharing scopes (`SharedType.PerTestSession` is documented as "best for expensive resources like containers"), or want built-in DI.\[18\]\[32\] Downsides: no Microsoft adoption, a very rapid release cadence, open issues around DI scope disposal (#7205/#7381), and a planned v2 (PR #7705) that drops dedicated net8.0/net9.0 builds — a breaking change you would absorb soon after adopting.\[9\]\[33\]
- **NUnit 4** — reasonable if the team already knows it; it is well-maintained (adapter 6.3.1, MTP v2 support)\[1\]\[5\] but offers nothing specific to this stack that xUnit v3 lacks.

### 3. Target framework note: standardize on .NET 10

The Dapr .NET SDK docs state ".NET 8 and .NET 9 reach end of support in November 2026. Support for both will be dropped in Dapr v1.20; only .NET 10 and .NET 11 will be supported through the end of 2027," and the dapr/dotnet-sdk README already says "The library packages target .NET 10 and .NET 11."\[34\]\[35\] As of December 2026, test projects should target `net10.0` (LTS). A .NET-version matrix in CI is only worth it if you ship multi-targeted libraries.

## Details

### Integration testing for SQL

- **Do not use the EF Core in-memory provider for integration tests.** Microsoft's EF Core docs say "using the in-memory provider for testing is strongly discouraged," and "The in-memory provider will not behave like your real database in many important ways."\[36\]\[37\]\[38\] SQLite in-memory is better but still a different engine; EF Core guidance recommends giving testing against the production database system "a chance."\[37\]\[39\]
- **Use Testcontainers for .NET with your real engine** (`Testcontainers.MsSql` for SQL Server, `Testcontainers.PostgreSql` for Postgres). Docker's official guide demonstrates exactly this combination: "Customize WebApplicationFactory to configure test dependencies with Testcontainers" and "Manage container lifecycle with xUnit's IAsyncLifetime."\[40\]
- **Start one container per test run, reset state between tests with Respawn.** Paul McIlreavy's "Part III: SQL Server Integration Testing with Testcontainers" (m7y.me, January 7, 2026) measures a container per test at 15–30 s per test, versus a shared container plus Respawn at a single 15–30 s startup plus about 50 ms per reset, noting "A reset typically takes around 50ms - much faster than restarting a container." Respawn 7+ takes an open `DbConnection`. Exclude `__EFMigrationsHistory` from resets.
- **Transaction rollback** (begin a transaction per test, roll back at the end) is faster than Respawn but breaks down once the code under test opens its own connections/transactions or when you go through `WebApplicationFactory` and HTTP. Use it for repository-level tests only; use Respawn for API-level tests.
- **Parallelism caveat:** a shared database + Respawn means integration tests that touch the DB must not run concurrently. Either disable parallelization in the integration project (keep it on in the unit project) or give each test collection its own database on the shared container.

### Integration testing for ASP.NET Core

`Microsoft.AspNetCore.Mvc.Testing` provides `WebApplicationFactory<TEntryPoint>`, which boots your real DI container and HTTP pipeline on an in-memory `TestServer`.\[41\] Override registrations in `ConfigureWebHost` / `ConfigureTestServices` to point EF Core at the container connection string and to swap `DaprClient` for a substitute when the test does not need a real sidecar. `factory.Services` also gives you the application's own DI container, which largely removes the need for DI support in the test framework itself.

### Testing Dapr-enabled services (three tiers)

1. **Unit tests — mock `DaprClient`.** `DaprClient` is an abstract class, so NSubstitute/Moq/FakeItEasy can substitute it directly; Diagrid's guidance is that "Mocking the Dapr client is the best approach here, allowing you to validate business logic without interacting with real databases, message brokers, or other external systems."\[42\]\[43\] For cleaner tests, wrap Dapr calls behind your own small interface (e.g., `IOrderEvents`) and mock that.
2. **Integration tests with a real sidecar — Dapr.Testcontainers.** The official Dapr docs describe `Dapr.Testcontainers` as "a helper package for writing integration tests against real Dapr runtime components using containers. It wraps the Testcontainers library to spin up Dapr sidecars, control plane services (placement and scheduler), and the infrastructure needed by specific Dapr building blocks," built around `DaprTestEnvironment`, `DaprHarnessBuilder` (workflow, jobs, distributed locks, conversation harnesses) and `DaprTestApplicationBuilder`. **Caveat:** the docs warn it "is an initial release. The API is still evolving and may change in future versions."\[44\] Use it, but pin the version and isolate it behind your own fixture.
3. **Dapr CLI in CI (alternative).** `dapr/setup-dapr@v1` installs the CLI on GitHub runners; `dapr init --slim` installs Dapr without Docker, writes a SQLite state store with `actorStateStore: "true"`, and "writes no pub/sub component"\[45\]\[46\] — so you must supply component YAML via `--resources-path`.\[47\] This is useful for running `dapr run -- dotnet test` style smoke tests, but Testcontainers gives better isolation and parity with local dev.
4. **Aspire orchestration (system-level).** If you already have an Aspire AppHost, `CommunityToolkit.Aspire.Hosting.Dapr` (`.WithDaprSidecar(...)`) adds sidecars (the older `Aspire.Hosting.Dapr` is deprecated),\[48\]\[49\] and `Aspire.Hosting.Testing` (13.6.1) lets a test start the whole AppHost via `DistributedApplicationTestingBuilder.CreateAsync<Projects.AppHost>()`, wait for resources to be healthy, and call services with `app.CreateHttpClient("api")`.\[50\] Aspire provides `aspire-xunit`, `aspire-mstest` and `aspire-nunit` templates.\[22\] Note that the Dapr toolkit integration launches sidecars from the locally installed Dapr CLI (`dapr init` is a prerequisite), so CI needs the Dapr CLI too.\[49\] Treat Aspire tests as a third, slower tier ("AppHost tests"), not a replacement for WebApplicationFactory tests.

### Kubernetes: keep it out of the main test projects

Kubernetes concerns (manifests, Helm values, Dapr annotations, sidecar injection, probes) are deployment concerns, and testing them requires a cluster, image builds and minutes of setup. Keep them in a separate E2E/smoke suite:

- **kind in GitHub Actions:** `helm/kind-action` (v1.15.x, kind v0.33.0 by default) creates a cluster on `ubuntu-latest`; pair it with `helm/chart-testing-action` for `ct lint`/`ct install`,\[51\] `dapr init --kubernetes --wait`, then `helm install` your chart and run a small smoke-test project against it.
- **Testcontainers.K3s** (`new K3sBuilder("rancher/k3s:…")`) is suitable when code talks to the Kubernetes API (operators, controllers)\[52\]\[53\] — not for testing your Dapr-enabled app deployment.
- Run this suite on main/release branches or nightly, not on every PR, and gate production deploys on it if your risk profile requires it.

### Supporting libraries

- **Assertions:** FluentAssertions 8+ is under the Xceed Community License; "Versions 8 and beyond are free for open-source projects and non-commercial use, but commercial use requires a paid license" (InfoQ reports "The license for a single developer seat is stated to be $129.95 USD per year"; Xceed also lists a $14.95 Basic License without support and a $49.95 Small Business License). v7 remains Apache 2.0. For a commercial team, use **Shouldly** (simple, readable) or **AwesomeAssertions** (Apache 2.0 community fork, 9.6.0 released Aug 2026, same syntax as FluentAssertions — easiest migration).\[54\] xUnit's built-in `Assert` (including `Assert.Equivalent`) is also sufficient for many teams. (Sources disagree on Shouldly's exact license — BSD-3-Clause vs. MIT — both are permissive.)\[54\]\[55\]
- **Mocking:** GitHub Advisory GHSA-6r78-m64m-qwcf states that Moq 4.20.0-rc through 4.20.1 included SponsorLink, which "runs an obfuscated DLL at build time that scans local git config data and shares the user's hashed email address with SponsorLink's remote servers"; Moq 4.20.2 removed it, but the episode pushed many teams to **NSubstitute** (recommended here: concise syntax, substitutes abstract classes like `DaprClient`) or **FakeItEasy**. Existing Moq code bases have no urgent technical reason to migrate.
- **Test data:** **Bogus** for realistic fake entities (good for seeding SQL); **AutoFixture** for anonymous values in unit tests. Use one, not both, per project.
- **Coverage:** `coverlet.collector` is VSTest-only and does not work under MTP. Use **Microsoft.Testing.Extensions.CodeCoverage** (`--coverage --coverage-output-format cobertura`) or **coverlet.MTP** (`--coverlet --coverlet-output-format cobertura`; v10.1.1).\[56\]\[57\]\[58\]\[59\] Neither merges reports across test apps; **ReportGenerator** does merging and HTML/Markdown summaries (`-reporttypes:"Html;MarkdownSummaryGithub;Cobertura"`).\[60\]\[61\]\[62\]

### GitHub Actions specifics

- **Runner selection:** With the .NET 10 SDK, `dotnet test` defaults to VSTest unless `global.json` sets `"test": { "runner": "Microsoft.Testing.Platform" }`; in MTP mode "every test project must use Microsoft.Testing.Platform." Use `actions/setup-dotnet` with `global-json-file` so the runner's SDK matches. (.NET 11 adds a `DOTNET_TEST_RUNNER` environment variable override.)\[63\]\[64\]\[65\] MTP-mode syntax is `dotnet test --project <path>`, and options such as `--report-xunit-trx` or `--coverage` are passed straight through.
- **Separation:** separate projects are the most robust split. If you must keep one project, xUnit v3 traits (`[Trait("Category","Integration")]`) with MTP trait filters work, but a missed attribute silently moves a Docker test into the unit job.
- **Docker:** GitHub-hosted `ubuntu-latest` runners include Docker, so Testcontainers works with no extra setup; Windows/macOS hosted runners are not suitable for Linux containers. Prefer Testcontainers over workflow `services:` containers: the same tests then run identically on developer laptops, ports are randomized, and the lifecycle is controlled by the test fixture.
- **Reporting:** xUnit v3 has an in-box TRX report;\[66\] `dorny/test-reporter` (v3 as of November 2026) renders TRX as a check run and needs `checks: write` permission.\[67\]\[68\]\[69\] For fork PRs, use the documented two-workflow `workflow_run` pattern.\[70\]
- **Caching:** `actions/setup-dotnet` with `cache: true` caches NuGet packages keyed on `packages.lock.json` (enable `RestorePackagesWithLockFile`).
- **Gating deployment:** make the deploy job `needs: [unit-tests, integration-tests]` and protect it with a GitHub Environment; failed tests then block artifact deployment automatically.

## Recommendations

### Recommended package list (Central Package Management)

| Purpose | Package | Notes |
|---|---|---|
| Framework | `xunit.v3` 4.0.x | MTP v2 by default |
| Assertions | `Shouldly` or `AwesomeAssertions` | Avoid FluentAssertions v8+ unless licensed |
| Mocking | `NSubstitute` (+ `NSubstitute.Analyzers.CSharp`) | Substitutes abstract `DaprClient` |
| Test data | `Bogus` (integration seeding), optionally `AutoFixture` | |
| ASP.NET Core | `Microsoft.AspNetCore.Mvc.Testing` 10.0.x | `WebApplicationFactory<Program>` |
| SQL | `Testcontainers.MsSql` (or `.PostgreSql`), `Testcontainers.XunitV3`, `Respawn` | One container per run |
| Dapr | `Dapr.Client`/`Dapr.AspNetCore`; `Dapr.Testcontainers` + `Dapr.Testcontainers.Xunit` (pin; API evolving) | Integration tier only |
| Aspire (optional) | `Aspire.Hosting.Testing` 13.6.x, `CommunityToolkit.Aspire.Hosting.Dapr` | AppHost-level tests |
| Kubernetes (E2E only) | `helm/kind-action`, `helm/chart-testing-action`; `Testcontainers.K3s` for K8s-API code | Separate suite |
| Coverage | `Microsoft.Testing.Extensions.CodeCoverage` (or `coverlet.MTP`) + `dotnet-reportgenerator-globaltool` | Not `coverlet.collector` under MTP |

### Sample layout

```text
/
├─ global.json                      # SDK 10 + "test.runner": "Microsoft.Testing.Platform"
├─ Directory.Build.props            # Nullable, TreatWarningsAsErrors, lock files
├─ Directory.Packages.props         # Central Package Management versions
├─ src/
│  ├─ OrderService.Api/             # ASP.NET Core + Dapr (public partial class Program)
│  ├─ OrderService.Application/
│  └─ OrderService.Infrastructure/  # EF Core DbContext, migrations
├─ tests/
│  ├─ OrderService.UnitTests/       # no Docker, no network; parallel
│  ├─ OrderService.IntegrationTests/# Testcontainers SQL (+ optional Dapr); serialized DB tests
│  ├─ OrderService.Testing/         # shared builders (Bogus), fakes, fixtures, helpers
│  └─ OrderService.E2E/             # kind/Helm smoke tests, separate workflow
├─ deploy/helm/order-service/
└─ dapr/components/                 # component YAML reused by tests/Aspire
```

Conventions: name tests `Method_Scenario_ExpectedResult`; mark the API `public partial class Program { }` so `WebApplicationFactory<Program>` can see it; keep `OrderService.Testing` free of test-framework attributes so both projects can use it; set `<IsTestProject>false</IsTestProject>` there.

`global.json`:

```json
{
  "sdk": { "version": "10.0.100", "rollForward": "latestFeature" },
  "test": { "runner": "Microsoft.Testing.Platform" }
}
```

`tests/OrderService.UnitTests/OrderService.UnitTests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="xunit.v3" />
    <PackageReference Include="NSubstitute" />
    <PackageReference Include="Shouldly" />
    <PackageReference Include="Microsoft.Testing.Extensions.CodeCoverage" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\..\src\OrderService.Application\OrderService.Application.csproj" />
    <ProjectReference Include="..\OrderService.Testing\OrderService.Testing.csproj" />
  </ItemGroup>
</Project>
```

### Sample 1 — unit test with a mocked `DaprClient` (xUnit v3 + NSubstitute + Shouldly)

```csharp
using Dapr.Client;
using NSubstitute;
using Shouldly;
using Xunit;

public sealed class OrderServiceTests
{
    private readonly DaprClient _dapr = Substitute.For<DaprClient>();
    private readonly OrderService _sut;

    public OrderServiceTests() => _sut = new OrderService(_dapr);

    [Fact]
    public async Task PlaceOrder_ValidOrder_PublishesOrderPlacedEvent()
    {
        var ct = TestContext.Current.CancellationToken;
        var request = new PlaceOrderRequest(CustomerId: "c-42", Total: 99.95m);

        var orderId = await _sut.PlaceOrderAsync(request, ct);

        orderId.ShouldNotBe(Guid.Empty);
        await _dapr.Received(1).PublishEventAsync(
            "pubsub",
            "orders.placed",
            Arg.Is<OrderPlaced>(e => e.OrderId == orderId && e.Total == 99.95m),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PlaceOrder_NonPositiveTotal_Throws_AndPublishesNothing(decimal total)
    {
        var ct = TestContext.Current.CancellationToken;

        await Should.ThrowAsync<ArgumentOutOfRangeException>(
            () => _sut.PlaceOrderAsync(new PlaceOrderRequest("c-42", total), ct));

        await _dapr.DidNotReceiveWithAnyArgs()
            .PublishEventAsync<OrderPlaced>(default!, default!, default!, default);
    }

    [Fact]
    public async Task GetCart_ReadsFromStateStore()
    {
        var ct = TestContext.Current.CancellationToken;
        _dapr.GetStateAsync<Cart>("statestore", "cart-c-42", cancellationToken: Arg.Any<CancellationToken>())
             .Returns(new Cart("c-42", Items: 3));

        var cart = await _sut.GetCartAsync("c-42", ct);

        cart.Items.ShouldBe(3);
    }
}
```

### Sample 2 — assembly-wide fixture for shared containers (SQL Server + Respawn + WebApplicationFactory)

```csharp
// tests/OrderService.IntegrationTests/Infrastructure/IntegrationEnvironment.cs
using System.Data.Common;
using Dapr.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using Respawn;
using Testcontainers.MsSql;
using Xunit;

[assembly: AssemblyFixture(typeof(IntegrationEnvironment))]
// Shared DB + Respawn => run DB tests serially in this project (unit tests stay parallel).
[assembly: CollectionBehavior(DisableTestParallelization = true)]

public sealed class IntegrationEnvironment : IAsyncLifetime
{
    private readonly MsSqlContainer _sql =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    private DbConnection _connection = default!;
    private Respawner _respawner = default!;

    public ApiFactory Factory { get; private set; } = default!;
    public DaprClient Dapr { get; } = Substitute.For<DaprClient>();

    public async ValueTask InitializeAsync()
    {
        await _sql.StartAsync();

        Factory = new ApiFactory(_sql.GetConnectionString(), Dapr);

        // Apply EF Core migrations once against the real engine.
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
            await db.Database.MigrateAsync();
        }

        _connection = new SqlConnection(_sql.GetConnectionString());
        await _connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = ["__EFMigrationsHistory"]
        });
    }

    public async Task ResetAsync()
    {
        await _respawner.ResetAsync(_connection);
        Dapr.ClearReceivedCalls();
    }

    public async ValueTask DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _connection.DisposeAsync();
        await _sql.DisposeAsync();
    }
}

public sealed class ApiFactory(string connectionString, DaprClient dapr)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTest");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<OrdersDbContext>>();
            services.AddDbContext<OrdersDbContext>(o => o.UseSqlServer(connectionString));

            // No sidecar at this tier: replace DaprClient with a substitute.
            services.RemoveAll<DaprClient>();
            services.AddSingleton(dapr);
        });
    }
}
```

### Sample 3 — integration test using the shared SQL container + WebApplicationFactory

```csharp
using System.Net;
using System.Net.Http.Json;
using Dapr.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using Xunit;

public sealed class OrdersApiTests(IntegrationEnvironment env) : IAsyncLifetime
{
    private readonly HttpClient _client = env.Factory.CreateClient();

    public async ValueTask InitializeAsync() => await env.ResetAsync();
    public ValueTask DisposeAsync() { _client.Dispose(); return ValueTask.CompletedTask; }

    [Fact]
    public async Task PostOrder_PersistsToSqlServer_AndPublishesEvent()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _client.PostAsJsonAsync(
            "/orders", new { customerId = "c-42", total = 25.00m }, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        using var scope = env.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
        var saved = await db.Orders.SingleAsync(ct);
        saved.CustomerId.ShouldBe("c-42");

        await env.Dapr.Received(1).PublishEventAsync(
            "pubsub", "orders.placed", Arg.Any<OrderPlaced>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostOrder_DuplicateNumber_Returns409_FromRealUniqueIndex()
    {
        var ct = TestContext.Current.CancellationToken;
        var body = new { customerId = "c-1", total = 10m, orderNumber = "ORD-1" };

        (await _client.PostAsJsonAsync("/orders", body, ct)).EnsureSuccessStatusCode();
        var second = await _client.PostAsJsonAsync("/orders", body, ct);

        // This only works because we test against real SQL Server, not the EF in-memory provider.
        second.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }
}
```

For tests that need a **real Dapr sidecar** (pub/sub routing, workflows, actors), add a second fixture built on `Dapr.Testcontainers` (`DaprTestEnvironment.CreateWithPooledNetworkAsync(...)`, `DaprHarnessBuilder(componentsDir)…`, `DaprHarnessBuilder.ForHarness(harness).ConfigureServices(...).BuildAndStartAsync()`), put those tests in a dedicated collection or a `Category=DaprSidecar` trait, and pin the package version because its API is still evolving.

### Sample 4 — GitHub Actions workflow (unit and integration separated, results + coverage published, deploy gated)

```yaml
name: ci

on:
  push:
    branches: [main]
  pull_request:

permissions:
  contents: read
  checks: write          # dorny/test-reporter creates check runs
  pull-requests: write

env:
  DOTNET_NOLOGO: true
  DOTNET_CLI_TELEMETRY_OPTOUT: true

jobs:
  unit-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v5
        with:
          global-json-file: ./global.json   # SDK + MTP runner selection
          cache: true                        # NuGet cache keyed on packages.lock.json
          cache-dependency-path: '**/packages.lock.json'
      - run: dotnet restore --locked-mode
      - run: dotnet build -c Release --no-restore
      - name: Unit tests
        run: >
          dotnet test --project tests/OrderService.UnitTests -c Release --no-build
          --results-directory ${{ github.workspace }}/TestResults/unit
          --report-xunit-trx
          --coverage --coverage-output-format cobertura
      - name: Publish unit test results
        if: ${{ !cancelled() }}
        uses: dorny/test-reporter@v3
        with:
          name: Unit tests
          path: TestResults/unit/**/*.trx
          reporter: dotnet-trx
          fail-on-error: true
      - uses: actions/upload-artifact@v4
        if: ${{ !cancelled() }}
        with:
          name: coverage-unit
          path: TestResults/unit/**/*.cobertura.xml

  integration-tests:
    runs-on: ubuntu-latest           # Docker is available for Testcontainers
    needs: unit-tests                # fail fast before pulling SQL Server images
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v5
        with:
          global-json-file: ./global.json
          cache: true
          cache-dependency-path: '**/packages.lock.json'
      - run: dotnet restore --locked-mode
      - run: dotnet build -c Release --no-restore
      - name: Integration tests (Testcontainers SQL Server [+ Dapr])
        run: >
          dotnet test --project tests/OrderService.IntegrationTests -c Release --no-build
          --results-directory ${{ github.workspace }}/TestResults/integration
          --report-xunit-trx
          --coverage --coverage-output-format cobertura
      - name: Publish integration test results
        if: ${{ !cancelled() }}
        uses: dorny/test-reporter@v3
        with:
          name: Integration tests
          path: TestResults/integration/**/*.trx
          reporter: dotnet-trx
          fail-on-error: true
      - uses: actions/upload-artifact@v4
        if: ${{ !cancelled() }}
        with:
          name: coverage-integration
          path: TestResults/integration/**/*.cobertura.xml

  coverage-report:
    runs-on: ubuntu-latest
    needs: [unit-tests, integration-tests]
    if: ${{ !cancelled() }}
    steps:
      - uses: actions/download-artifact@v4
        with:
          pattern: coverage-*
          path: coverage
      - run: dotnet tool install --global dotnet-reportgenerator-globaltool
      - name: Merge + summarize coverage
        run: >
          reportgenerator -reports:"coverage/**/*.cobertura.xml"
          -targetdir:coverage/report
          -reporttypes:"Html;MarkdownSummaryGithub;Cobertura"
      - run: cat coverage/report/SummaryGithub.md >> "$GITHUB_STEP_SUMMARY"
      - uses: actions/upload-artifact@v4
        with:
          name: coverage-report
          path: coverage/report

  deploy:
    if: github.ref == 'refs/heads/main'
    needs: [unit-tests, integration-tests]   # tests gate deployment
    runs-on: ubuntu-latest
    environment: production                  # add required reviewers if desired
    steps:
      - uses: actions/checkout@v7
      - run: echo "build/push image, helm upgrade --install ... (your existing deploy steps)"
```

Optional separate workflow for Kubernetes E2E (nightly or on release branches):

```yaml
name: e2e-kubernetes
on:
  schedule: [{ cron: '0 3 * * *' }]
  workflow_dispatch:
jobs:
  e2e:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: helm/kind-action@v1.15.1
      - uses: dapr/setup-dapr@v1
      - run: dapr init --kubernetes --wait
      - run: |
          docker build -t order-service:e2e -f src/OrderService.Api/Dockerfile .
          kind load docker-image order-service:e2e
          helm upgrade --install order-service deploy/helm/order-service \
            --set image.tag=e2e --wait --timeout 5m
      - uses: actions/setup-dotnet@v5
        with: { global-json-file: ./global.json }
      - run: dotnet test --project tests/OrderService.E2E -c Release --report-xunit-trx
```

### Decision guide

- **Default (this team):** xUnit v3 + NSubstitute + Shouldly/AwesomeAssertions + Testcontainers + Respawn + WebApplicationFactory; Dapr.Testcontainers for sidecar-level tests; kind E2E separately.
- **Switch to MSTest v4** if Microsoft-owned support, MSTest.Sdk one-line projects, or existing MSTest skills matter more than the xUnit ecosystem helpers. Remember to opt into parallelism.
- **Switch to TUnit** if you need Native AOT test execution or the fastest possible large unit suites, and accept a fast-moving 1.x→2.x API.
- **Add Aspire AppHost tests** only if you already use Aspire for local orchestration; they complement, not replace, the WebApplicationFactory tier.

## Caveats

- **Dapr.Testcontainers is an initial release** whose API "may change in future versions"; pin it and wrap it in your own fixture so changes stay localized.
- **TUnit's target-framework story is in flux**: 1.x (latest v1.87.12, Nov 19, 2026) ships net8.0/net10.0 builds, while the planned v2 (PR #7705) drops net8.0/net9.0 builds; I could not confirm whether that PR has merged.
- **Microsoft's internal framework usage is partly unverified**: Aspire's move to xUnit v3 + MTP is documented in its issues/PRs, but I could not confirm which framework/version dotnet/aspnetcore uses today, or any default framework for plain `dotnet new`.
- **NUnit's 4.6.0 date comes from a secondary source**; adapter dates come from NUnit's own release notes.\[1\]
- **Command-line switches differ by framework and runner mode** (e.g., `--report-xunit-trx` is xUnit-specific; MSTest/NUnit use `--report-trx` via Microsoft.Testing.Extensions.TrxReport).\[71\] Verify switches with `dotnet test --project <proj> -- --help` (or run the test executable with `--help`) after upgrading packages.
- **Shared-database integration tests trade parallelism for speed of setup**; if the integration suite grows large, move to one database per test collection on the same container rather than serializing everything.
- Several Dapr testing how-tos found during research (e.g., oneuptime.com articles) are secondary blog content;\[72\]\[73\]\[74\] the recommendations above rely on the official Dapr, Microsoft, Testcontainers and xUnit documentation wherever possible.

## Sources

1. [Adapter Release Notes](https://docs.nunit.org/articles/vs-test-adapter/AdapterV4-Release-Notes.html)
2. [NUnit](https://en.wikipedia.org/wiki/NUnit)
3. [Core Framework v3 4.0.0 \[2026 August 14\]](https://xunit.net/releases/v3/4.0.0)
4. [MSTest migration from v3 to v4 - .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-migration-v3-v4)
5. [Visual Studio Test Adapter](https://docs.nunit.org/articles/vs-test-adapter/Index.html)
6. [NuGet Gallery](https://www.nuget.org/packages/MSTest.Sdk/4.0.0-preview.25358.7)
7. [NuGet Gallery](https://www.nuget.org/packages/NUnit3TestAdapter/6.0.0)
8. [\[v2\] Decide whether netstandard2.0 (.NET Framework) stays supported · Issue #7866 · thomhurst/TUnit · GitHub](https://github.com/thomhurst/TUnit/issues/7866)
9. [feat!: drop net8.0 and net9.0, add net11.0 and enable runtime async by thomhurst · Pull Request #7705 · thomhurst/TUnit · GitHub](https://github.com/thomhurst/TUnit/pull/7705)
10. [Test execution and control in MSTest - .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-writing-tests-controlling-execution)
11. [Configure MSTest - .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-configure)
12. [TUnit: Modern .NET Testing Framework with AOT Support](https://dev.co/testing/open-source/tunit)
13. [docs/docs/core/testing/unit-testing-mstest-writing-tests-lifecycle.md at main · dotnet/docs · GitHub](https://github.com/dotnet/docs/blob/main/docs/core/testing/unit-testing-mstest-writing-tests-lifecycle.md)
14. [GitHub - thomhurst/TUnit: A modern, fast and flexible .NET testing framework · GitHub](https://github.com/thomhurst/TUnit)
15. [MSTest Usage rules (code analysis) - .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/mstest-analyzers/usage-rules)
16. [Dependency Injection](https://tunit.dev/docs/writing-tests/dependency-injection/)
17. [testfx/docs/Changelog.md at main · microsoft/testfx · GitHub](https://github.com/microsoft/testfx/blob/main/docs/Changelog.md)
18. [Framework Differences](https://tunit.dev/docs/comparison/framework-differences/)
19. [Migrating to xunit.v3 and to Microsoft.Testing.Platform · Issue #8293 · dotnet/aspire · GitHub](https://github.com/dotnet/aspire/issues/8293)
20. [Migrate test infrastructure from xUnit v2 to xUnit v3 · Issue #52914 · dotnet/sdk · GitHub](https://github.com/dotnet/sdk/issues/52914)
21. [Move libraries tests to xunit3 by Copilot · Pull Request #126277 · dotnet/runtime · GitHub](https://github.com/dotnet/runtime/pull/126277)
22. [Write your first Aspire integration test with xUnit](https://aspire.dev/testing/write-your-first-test/)
23. [Sharing Context between Tests](https://xunit.net/docs/shared-context)
24. [Testing with xUnit.net - Testcontainers for .NET](https://dotnet.testcontainers.org/test_frameworks/xunit_net/)
25. [Core Framework v3 4.0.2 \[2026 October 9\]](https://xunit.net/releases/v3/4.0.2)
26. [Core Framework v3 4.0.1 \[2026 September 12\]](https://xunit.net/releases/v3/4.0.1)
27. [Expose \`CancellationToken\` as passed-in argument to tests · Issue #3069 · xunit/xunit · GitHub](https://github.com/xunit/xunit/issues/3069)
28. [xUnit v3 best improvements!](https://codesimple.dev/blogPost/843bf684-aeb4-4868-bfd1-2b63257ce7ab)
29. [Migrate test projects to xUnit v3 by christopherread · Pull Request #101 · christopherread/Obvs · GitHub](https://github.com/christopherread/Obvs/pull/101)
30. [NuGet Gallery](https://packages.nuget.org/packages/MSTest.Sdk/)
31. [docs/docs/core/testing/unit-testing-mstest-sdk.md at main · dotnet/docs · GitHub](https://github.com/dotnet/docs/blob/main/docs/core/testing/unit-testing-mstest-sdk.md)
32. [Injectable Class Data Source](https://tunit.dev/docs/writing-tests/class-data-source/)
33. [DI scope disposal (#7205) part 1: deliver row builder-context events to the test and raise OnDispose once per test · Issue #7381 · thomhurst/TUnit · GitHub](https://github.com/thomhurst/TUnit/issues/7381)
34. [Dapr .NET SDK](https://docs.dapr.io/developing-applications/sdks/dotnet/)
35. [GitHub - dapr/dotnet-sdk: Dapr SDK for .NET · GitHub](https://github.com/dapr/dotnet-sdk)
36. [Testing without your Production Database System - EF Core](https://learn.microsoft.com/en-us/ef/core/testing/testing-without-the-database)
37. [Overview of testing applications that use EF Core - EF Core](https://learn.microsoft.com/en-us/ef/core/testing/)
38. [In-memory Database Provider - EF Core](https://learn.microsoft.com/en-us/ef/core/providers/in-memory/)
39. [EF Core InMemory Provider Pitfalls: False Green Tests & How to Fix Them With SQLite In-Memory](https://www.dotnet-guide.com/articles/ef-core-inmemory-provider-pitfalls/)
40. [Testing an ASP.NET Core web app with Testcontainers](https://docs.docker.com/guides/testcontainers-dotnet-aspnet-core/)
41. [How to write integration tests against a real SQL Server with Testcontainers - Start Debugging](https://startdebugging.net/2026/05/how-to-write-integration-tests-against-real-sql-server-with-testcontainers/)
42. [Dapr Inner Dev Loop Part 1: Code & Unit Test](https://www.diagrid.io/blog/mastering-the-dapr-inner-development-loop-part-1-code-unit-test)
43. [How to Unit Test Dapr Applications](https://oneuptime.com/blog/post/2026-03-31-dapr-unit-test-applications/view)
44. [Integration testing with Dapr.Testcontainers](https://docs.dapr.io/developing-applications/sdks/dotnet/dotnet-guidance/dotnet-guidance-testcontainers/)
45. [GitHub - dapr/cli: Command-line tools for Dapr. · GitHub](https://github.com/dapr/cli)
46. [How to: Use the Dapr CLI in a GitHub Actions workflow](https://docs.dapr.io/integrations/github_actions/)
47. [cli command - github.com/dapr/cli - Go Packages](https://pkg.go.dev/github.com/dapr/cli)
48. [Introduction to Dapr for .NET Developers](https://milanjovanovic.tech/blog/introduction-to-dapr-for-dotnet-developers)
49. [Building Dapr Workflows in .NET With Aspire](https://milanjovanovic.tech/blog/building-dapr-workflows-in-dotnet-with-aspire)
50. [NuGet Gallery](https://www.nuget.org/packages/Aspire.Hosting.Testing/13.6.1)
51. [GitHub - helm/kind-action: A GitHub Action for Kubernetes IN Docker - local clusters for testing Kubernetes · GitHub](https://github.com/helm/kind-action)
52. [Testcontainers K3S Module](https://testcontainers.com/modules/k3s/)
53. [K3s Module - Testcontainers for Java](https://java.testcontainers.org/modules/k3s/)
54. [⚠️ Fluent Assertions - Warn that v8+ needs a paid commercial licence by danielmackay · Pull Request #13770 · SSWConsulting/SSW.Rules.Content · GitHub](https://github.com/SSWConsulting/SSW.Rules.Content/pull/13770)
55. [FluentAssertions vs Shouldly vs AwesomeAssertions in .NET 2026](https://codingdroplets.com/fluentassertions-vs-shouldly-vs-awesomeassertions-dotnet-2026)
56. [gate: code coverage with Coverlet, ReportGenerator, threshold and strict ratchet · Issue #18 · schubergphilis/mcvs-dotnet-action · GitHub](https://github.com/schubergphilis/mcvs-dotnet-action/issues/18)
57. [Deep dive: code coverage on .NET Framework 4.8.1 with Coverlet](https://rogerkeizer.medium.com/deep-dive-code-coverage-on-net-framework-4-8-1-with-coverlet-0b3c6e941275)
58. [NuGet Gallery](https://www.nuget.org/packages/coverlet.MTP/8.0.0)
59. [NuGet Gallery](https://www.nuget.org/packages/coverlet.MTP/)
60. [Add Stryker.NET mutation testing and an MTP branch-coverage report in CI · Issue #24 · Atypical-Consulting/x402-dotnet · GitHub](https://github.com/Atypical-Consulting/x402-dotnet/issues/24)
61. [Add support for merging coverage results from multiple test assemblies · Issue #234 · microsoft/codecoverage · GitHub](https://github.com/microsoft/codecoverage/issues/234)
62. [coverlet/Documentation/Coverlet.MTP.Integration.md at master · coverlet-coverage/coverlet · GitHub](https://github.com/coverlet-coverage/coverlet/blob/master/Documentation/Coverlet.MTP.Integration.md)
63. [docs/docs/core/tools/dotnet-test.md at main · dotnet/docs · GitHub](https://github.com/dotnet/docs/blob/main/docs/core/tools/dotnet-test.md)
64. [Enhance your CLI testing workflow with the new dotnet test - .NET Blog](https://devblogs.microsoft.com/dotnet/dotnet-test-with-mtp/)
65. [.NET 10 Testing: Microsoft Finally Fixed the Test Runner (Mostly ...](https://daily-devops.net/posts/dotnet-10-testing/)
66. [Core Framework v3 4.0.4 \[2026 December 4\]](https://xunit.net/releases/v3/4.0.4)
67. [GitHub Actions for .NET: Build, Test, and Deploy Your API](https://medium.com/@adrianbailador/github-actions-for-net-build-test-and-deploy-your-api-e1109906497f)
68. [GitHub Actions Test Report: dorny, EnricoMi, mikepenz, CTRF](https://mergify.com/learn/github-actions/test-report)
69. [test reporter](https://github.com/dorny/test-reporter)
70. [How to Display Test Results in GitHub Actions - Workflow Hub - CI Cube](https://cicube.io/workflow-hub/dorny-test-reporter/)
71. [Migration guide from VSTest to Microsoft.Testing.Platform (MTP) - .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/migrating-vstest-microsoft-testing-platform)
72. [How to Configure Dapr for CI/CD Pipeline Environment](https://oneuptime.com/blog/post/2026-03-31-dapr-configure-cicd-pipeline-environment/view)
73. [How to Use GitHub Actions with Dapr CLI](https://oneuptime.com/blog/post/2026-03-31-dapr-github-actions-cli/view)
74. [How to Use Dapr with GitHub Actions for CI/CD](https://oneuptime.com/blog/post/2026-03-31-dapr-github-actions-cicd/view)
