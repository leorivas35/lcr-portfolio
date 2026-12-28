# Testing (`LCR_Tests/`)

- The test projects use **xUnit v3** (`xunit.v3`) on **Microsoft.Testing.Platform**, with
  NSubstitute for fakes and `Microsoft.Testing.Extensions.CodeCoverage`. `Xunit` and
  `NSubstitute` are global usings. Pass `TestContext.Current.CancellationToken` to async calls.
- Every Account and Archive endpoint has a unit suite
  (`LCR_UnitTests/Api/<Controller>/<Endpoint>Tests.cs`, controller with a fake `ISender`) and an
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
