---
name: dotnet
description: C#/.NET standards - hybrid Clean Architecture, DTOs, time, validation, errors, options, resilience, caching, OpenAPI, async, data access, tests and style. Use whenever writing, editing or reviewing .cs, .csproj, .slnx, .props or .targets files.
---

# .NET standards

**Precedence.** The repo's own `AGENTS.md`, its `docs/references/NN-conventions.md` and the shape of its existing code win. This skill is the recommended standard for new code and for repos that have none; it is never a reason to restructure, rename or migrate existing code unasked. A migration happens only when the user asks for one (`references/architecture.md`).

**Tools first.** The analyzers in `../tooling-sync/templates/dotnet/` enforce the mechanical rules: file-scoped namespaces and usings outside them, `var` everywhere, braces, `is null`, collection expressions, `ThrowIfNull`, naming (`_field`, `s_static`, PascalCase constants, `Async` suffix), log message templates, `CancellationToken` forwarding, no `.Result`/`.Wait()`/`async void`, no `DateTime.Now`/`UtcNow` (RS0030), no `null!` (MA0191), blank lines between members (RCS0010/RCS0012), member order (SA1201-SA1204, StyleCop's: constants, fields, constructors, the finalizer, events, properties, methods, nested types; within a kind `public`, `internal`, `protected`, `private`; within an access level `static` before instance). Run `dotnet build` and `dotnet format --verify-no-changes`; fix what they report instead of restating it here. A repo without the templates: follow its `.editorconfig`, then offer the `tooling-sync` skill.

The owner's skills (`dotnet/skills`: `dotnet`, `dotnet-test`, `dotnet-upgrade`, `dotnet-nuget`) cover workflows; where they disagree with this file (an interface for every service, a `Middleware/` folder), this file wins.

## Architecture (recommended, not mandatory)

Layout, references, modules and migration steps: `references/architecture.md`. `ArchitectureTests.cs` in the templates enforces the references.

- `<Product>.Domain`: `Models/` (entities), `Criterias/`, `Enums/`. Models are persistence-ignorant: plain classes with a parameterless constructor and setters, no persistence attributes or driver types. A rule that depends only on the model is a method on it (`order.Cancel()`). No `required` on models (repositories need `new()`). References nothing of the solution and no persistence package.
- `<Product>.Application`, by feature (`Orders/`): `IOrderRepository` with the methods the feature needs (optionally over the repo's own generic `IRepository<T>` in `Common/`), one `OrderService` with several methods, service types `CreateOrderData` and `OrderResult` (`sealed record`, `required`), `OrderExtensions.cs` (`order.ToResult()`). A repository interface lives in the feature of the model it persists; other features use it from there. `Contracts/` only for interfaces of no feature (`ICurrentUser`). `AddApplication()` registers the services, nothing else. References Domain only.
- `<Product>.Persistence` (data access only): `Repositories/` (`OrderRepository : IOrderRepository`, over the repo's persistence package), `Mappings/` (one persistence mapping per model), `AddPersistence(configuration)`, which calls `AddApplication()`.
- External providers: the service's feature declares the port (`Payments/IPaymentGateway`) and a gateway implements it (`Gateways.Alpha`, `internal sealed`), referencing Application and Domain only. Several providers behind one port: one gateway each, a `Provider` property, the service picks from `IEnumerable<IPaymentGateway>`.
- `<Product>.Messaging` (only when needed): implements Application's sender and publisher ports; owns wire contracts, broker configuration and incoming consumers/subscribers. References Application and Domain only. Hosts register only the adapters they need; Application never knows broker or consumer types. Domain events, if needed, describe domain facts, not wire messages.
- Commands and events are apart. A command (`CancelOrderCommand`, imperative) asks one owner to act: sent point-to-point to a queue (`ICommandSender.SendAsync`), read by one consumer (`Consumers/`). An event (`OrderCreatedEvent`, past tense) states a fact: published to a topic (`IEventPublisher.PublishAsync`) for any number of subscribers (`Subscribers/`) the sender does not know. Contracts in `Contracts/Commands/` and `Contracts/Events/`.
- One publisher or several is the repo's choice: one generic `IEventPublisher` in `Common/`, one per feature (`Orders/IOrderEventPublisher`, a method per event), or one per scope (destinations with different guarantees or brokers). Same for senders. Details in `references/architecture.md`.
- Modules (`AI`) stand alone: they own their ports and DTOs and depend only on Domain. Modules and gateways never depend on each other, expose one `AddX()`, and only the host that needs one adds it.
- Hosts own the transport contract per feature. WebAPI `Orders/`: `CreateOrderRequest`, `OrderResponse`, `CreateOrderRequestValidator` (FluentValidation), `OrderEndpoints`, `OrderContractExtensions.cs` (`ToData()`, `ToResponse()`); GraphQL uses `*Input`/`*Payload` the same way. An endpoint validates the contract, converts it, calls the service and converts the result. A Worker composes consumers and jobs; messaging adapters validate and convert incoming messages before calling Application. No business rules in hosts; HTTP/GraphQL contract types stay in hosts; broker contracts stay in Messaging.
- Code only one host uses: a business rule still goes to Application; transport or orchestration stays in that host; a heavy integration becomes a module only that host adds.
- Services hold business rules only: they trust the shape of their input and never validate it. A broken rule throws a business exception with a stable code (`orders.too-many-open`): the repo's own `BusinessException` (in Application's `Common/`), turned into ProblemDetails by the host.

```csharp
public sealed class OrderService(IOrderRepository orders, TimeProvider timeProvider)
{
    private const int MaxOpenOrders = 5;

    private readonly IOrderRepository _orders = orders;

    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<OrderResult> CreateAsync(CreateOrderData data, CancellationToken cancellationToken)
    {
        var openOrders = await _orders.CountOpenByCustomerAsync(data.CustomerId, cancellationToken);

        if (openOrders >= MaxOpenOrders)
        {
            throw new BusinessException("orders.too-many-open");
        }

        var order = new Order { CustomerId = data.CustomerId, CreatedAt = _timeProvider.GetUtcNow() };

        await _orders.CreateAsync(order, cancellationToken);

        return order.ToResult();
    }
}
```

**Deliberate deviations from canonical Clean Architecture; never "fix" them:** (1) one service per feature with several methods, not one class per use case; split a service by feature when it grows; (2) shape validation at the transport boundary, not in Application; (3) `AddPersistence()` calls `AddApplication()`, so a host needs one line; (4) data-only Persistence, separate gateways and optional Messaging instead of an all-purpose Infrastructure project.

- No MediatR, AutoMapper or extra layers unless the repo already uses them. An interface only for a repository, a port (gateway, messaging or module), two implementations or a test seam.
- New HTTP APIs: minimal APIs grouped per resource (`MapGroup` in `OrderEndpoints`) returning `TypedResults` with `Results<...>`. Keep controllers where they exist.

## Contracts and time

- API contracts and service types are `sealed record` with `required` members and `init`; no `= null!` or `= string.Empty` placeholders. Nest a type only one parent uses and drop the prefix (`CreateOrderRequest.Line`).
- `DateTimeOffset` in contracts, not `DateTime`. Inject `TimeProvider`, register `TimeProvider.System`, use `FakeTimeProvider` in tests.

## Validation, errors and logging

- FluentValidation validators validate HTTP/GraphQL contracts, live next to it and are called explicitly by the endpoint (`await validator.ValidateAndThrowAsync(request, cancellationToken)`). No SharpGrip or `FluentValidation.AspNetCore` auto-validation in new code.
- HTTP errors are `ProblemDetails`: `AddProblemDetails()`, `UseExceptionHandler()` and one `IExceptionHandler` that maps validation failures and business exceptions (by code) to status codes and **logs** the exception (since .NET 10 the middleware no longer logs what a handler handled). Never send `exception.Message` or stack traces to clients.
- No `try/catch` at every layer: log an exception once, where it is handled or translated. Catch the specific type (`catch (HttpRequestException)`), not `catch (Exception ex) when (ex is ...)`.

## Configuration and infrastructure

- Options bound and validated at start: `services.AddOptionsWithValidateOnStart<T>().BindConfiguration("Section").ValidateDataAnnotations()` (or a FluentValidation `IValidateOptions<T>`). Never inject `IConfiguration` into application services.
- Constructor injection only; no `BuildServiceProvider()` while registering; never capture a scoped service in a singleton.
- Outgoing HTTP through `IHttpClientFactory` typed clients with `.AddStandardResilienceHandler()` (Microsoft.Extensions.Http.Resilience); never `Microsoft.Extensions.Http.Polly` or `new HttpClient()` per call.
- Caching only with evidence; when caching, `HybridCache` (`AddHybridCache()`), with its owner, expiry, invalidation (tags) and failure behaviour stated.
- OpenAPI: the built-in `AddOpenApi()`/`MapOpenApi()` for new APIs; no Swashbuckle in new projects. Existing Swashbuckle stays until the repo migrates.
- `ConfigureAwait(false)` only in published library packages (see below); never in app code.

## Async

- Async all the way for I/O; accept a `CancellationToken` in every async method that can be cancelled and pass it down.
- Never `Task.Run` around blocking I/O in ASP.NET Core; no fire-and-forget: background work goes in a `BackgroundService` or a queue.
- Run independent operations concurrently only when order, shared state and resource limits make it safe. `ValueTask` only when measured.

## Data access

- The persistence technology is the repo's choice; this standard names none. It lives only in Persistence: repositories behind Application's interfaces, mappings in `Persistence/Mappings/`, never attributes or driver types in Domain, no raw client in Application or hosts.
- Queries with the driver's typed API or parameters; never a query built from strings or user input. Project to the fields needed and page every list.
- Never query in a loop (N+1): batch or join. Create indexes explicitly (startup or migration) for every filter and sort a hot path uses.
- Writes that must succeed together share one transaction; keep transactions short. For reliable database-write-plus-publish flows, use a transactional outbox when needed; design consumers for duplicate delivery.

## Style the tools do not check

- Blank lines inside methods (written, not enforced): a method is blocks of one kind of statement (a run of declarations, a guard `if`, a loop, a run of calls, the `return`). `if`, loops, `switch`, `try` and `using` blocks get a blank line before and after; `return`/`throw` gets one before unless it is the only statement. An `if / else if / else` chain is one block. A declaration that depends on the block above starts a new block. No blank line right after `{` or right before `}`; the same rules apply inside each branch and loop body. `OrderService.CreateAsync` above shows the shape.


- Primary constructors when readable; a parameter used beyond construction is copied to a `private readonly _camelCase` field and only the field is used (`private readonly IPriceClient _client = client;`).
- Guard clauses with early `return`/`throw` instead of wrapping the main path in an `if`.
- Never split a service across `partial` files; extract a collaborator. `partial` only for source generators (`[GeneratedRegex]`, `[LoggerMessage]`).
- Extension methods with receiver syntax when the operation has a natural main input, private helpers included; the receiver is named `source` (`this string source`, or `extension(string source)` blocks on C# 14). One `static class <Type>Extensions` per extended type, in the folder and namespace of the feature it serves (`Orders/OrderExtensions.cs`, `namespace Product.Application.Orders`), never an `Extensions` folder or namespace (Microsoft design guidelines); `AddX()` lives in `ServiceCollectionExtensions` at the project root, in the project's namespace, never `Microsoft.Extensions.DependencyInjection`. Never inside the class that uses it.
- One main type per file unless small related types read better together.

## Doc comments

| Where | What |
|---|---|
| Interface members | Every method: the contract lives here. |
| Implementing members | `/// <inheritdoc />`, unless the implementation does something specific. |
| Endpoints (REST handlers, GraphQL queries and mutations) | One summary each; it flows into OpenAPI. |
| Extension methods and shared helpers | One summary where the name does not say it all. |
| Types; models, DTOs, options, jobs, concrete services without an interface | Nothing. |
| Properties, constants, enum members | Nothing, unless the type documents its members, then all. |

A published package documents its whole public surface. One sentence saying what the member does; no `<remarks>`; `<param>`/`<exception>` only where the signature does not say it. Comments explain why, never what the code says.

## Published packages

A repo that publishes NuGet packages adds `../tooling-sync/templates/dotnet/package/` under `src/` (package validation, symbols, CA2007); the rest of this file still applies. Its public API is a contract with every consumer (Microsoft's library guidance):

- SemVer: a minor or a patch never breaks a consumer. Add an overload instead of a parameter, even an optional one (a binary break, CP0002). Never rename a parameter, remove a member or a setter, change a member's type or seal an unsealed type. On an existing public type, `class` to `record` (changes equality), a new `required` member (initializers stop compiling) and `set` to `init` are breaks too.
- Remove in two steps: `[Obsolete("Use X instead.")]` in a minor, the removal in the next major.
- Package validation compares every pack with the last stable release (`PackageValidationBaselineVersion`, moved up after each release). An intended break, only in a major, goes in `CompatibilitySuppressions.xml`, reviewed in its PR.
- New public types follow the rules above (`sealed record` DTOs, `sealed` unless designed for inheritance): sealing later is a break. Existing ones keep their shape until a major.
- `ConfigureAwait(false)` on every `await` in `src/` (CA2007); never in tests.
- Dependencies: a minimum version only (`Version="1.2.3"`), never an exact `[1.2.3]` or an upper bound; none the package does not need; a stable package never depends on a prerelease.
- No strong naming when every target is modern .NET. Source Link is in the SDK: no package for it.
- Migrating a package repo: `references/packages.md`.

## Tests

- Moq for mocks (decision 9), the xUnit `Assert` already in use, `FakeTimeProvider` for time; xUnit v3 on Microsoft.Testing.Platform for new test projects, never mixed with VSTest projects in one solution.
- Class `<Type>Tests` in a file mirroring the `src` path; method `Method_Scenario_ExpectedBehavior` (`CreateAsync_TooManyOpenOrders_ThrowsBusinessException`). Arrange, Act, Assert with a blank line between them.
- Test behaviour, not implementation. Integration tests (`WebApplicationFactory<Program>`, Testcontainers) for database, serialization, middleware, routing and DI; mocks never replace them. No test-order dependence. A fixed bug gets a regression test.
- Architecture rules are tests too: `../tooling-sync/templates/dotnet/ArchitectureTests.cs`.

## Performance

Clear, correct code until a profile or benchmark (BenchmarkDotNet) shows a bottleneck. No pooling, compiled queries, `Span<T>` tricks or caches without that evidence.

## Common LLM mistakes (old training data)

- `Startup.cs`, `net6.0`/`net8.0`, `.sln`, `LangVersion=preview`: use `WebApplication.CreateBuilder`, `net10.0`, `.slnx`, the default language version.
- `AddSwaggerGen()`, `Microsoft.Extensions.Http.Polly`, `IMemoryCache` plus `IDistributedCache` glue: use `AddOpenApi()`, `AddStandardResilienceHandler()`, `HybridCache`.
- `public string Name { get; set; } = null!;` contracts: `sealed record` with `required`; one DTO shared by the API and the service: two types, converted in the host.
- `DateTime.UtcNow`: `TimeProvider`. `DateTime` in contracts: `DateTimeOffset`.
- `if (x == null) throw new ArgumentNullException(...)`: `ArgumentNullException.ThrowIfNull(x)`.
- `_logger.LogInformation($"...")`: message templates. `catch (Exception) { log; throw; }` at every layer: log once.
- `IConfiguration` injected into services, options never validated: `AddOptionsWithValidateOnStart`.
- `FluentValidation.AspNetCore` auto-validation, or validation inside a service: explicit calls in the host's endpoint.
- Adding MediatR, AutoMapper, MassTransit 9 or FluentAssertions 8 by default: they are commercial now and not used here.
- xUnit v2 with `Microsoft.NET.Test.Sdk` in a new test project; `Results.Ok` instead of `TypedResults`.
- A raw database client in Application or a host: a repository in Persistence.
- `ConfigureAwait(false)` sprinkled through app code; `Task.Run` over blocking I/O.
