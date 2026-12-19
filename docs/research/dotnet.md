# C#/.NET backend conventions: research report (December 2026)

Scope: C#/.NET standards checked against current owner sources, compared with an earlier conventions skill (the "Skill" column), with a tooling baseline.

Source levels, used throughout:

- **L1 Microsoft (stack owner)**: Microsoft Learn, analyzer defaults, `dotnet new` templates, dotnet/runtime and dotnet/aspnetcore repo guidelines, eShop.
- **L2 library owner**: the maintainer of the library in question (xUnit, FluentValidation, RabbitMQ, StyleCop, Roslynator and so on).
- **L3 adoption**: what most projects use, with evidence (NuGet downloads, templates, stars).

Strength labels: official-required, official-recommended, community consensus, contested.

How it was checked: Learn sources were read from sparse clones of `dotnet/docs`, `dotnet/AspNetCore.Docs`, `dotnet/EntityFramework.Docs` and `NuGet/docs.microsoft.com-nuget` (commits up to 2026-12-15), plus web fetches. NuGet versions and download counts come from the NuGet search API on 2026-12-16. Snippets were built and formatted on the installed **SDK 10.0.300**. Auto mode blocked the download of the .NET 11 SDK, so no snippet ran on .NET 11.

---

## 1. Versions current this month

| Item | Fact | Source |
|---|---|---|
| .NET 11 | GA 2026-11-10, **STS**, latest patch 11.0.1 (2026-12-08), end of support 2028-11-14 | dotnet.microsoft.com support policy |
| .NET 10 | **LTS**, latest patch 10.0.16 (2026-12-08), end of support 2028-11-14 (the same date as .NET 11) | same |
| .NET 8 and 9 | Out of support since 2026-11-10 | support policy; release coverage |
| C# 15 | Default language version for `net11.0`. Adds unions, `closed` hierarchies, collection-expression arguments `[with(...), ..]`, extension indexers, labeled `break`/`continue`. Memory safety is still preview. | learn: whats-new/csharp-15 (updated 2026-11-19) |
| C# 14 (net10) | Extension blocks (`extension(T x) { }`), the `field` keyword, null-conditional assignment, implicit span conversions | learn: whats-new/csharp-14 |
| C# 13 (net9) | `params` collections, the `Lock` type, `\e`, partial properties | (from memory, not re-fetched) |
| EF Core 11 | Released Nov 2026, requires .NET 11 | EF docs whatsnew 11.0 |
| ASP.NET Core 11 | Native OpenTelemetry HTTP server attributes (no instrumentation package needed), async validation in minimal APIs, unions in JSON, OpenAPI 3.2 by default | aspnetcore-11 release notes |
| .NET 10 SDK | `.slnx` by default from `dotnet new sln` (confirmed in the lab), NuGetAuditMode `all` by default for net10+, package pruning | dotnet-sln docs, NuGet audit docs |
| .NET 11 SDK | `AnalysisLevel=latest` bug fixed (it used the .NET 9 rules), CA1873 less noisy, test templates default to xUnit v3 on MTP, MSBuild server on by default | whats-new/dotnet-11/sdk |

**Recommendation.** Stay on .NET 10 LTS: .NET 11 gives no longer support (same end date). Move to .NET 11 only for C# 15 unions or EF Core 11.

Drop `LangVersion=preview`. On net10 it turns on unfinished C# 15 features that need .NET 11 runtime types (`UnionAttribute`). Use the default, or `latest`.

Bump the Microsoft packages to the 10.0.16 patch, because support requires the latest patch.

---

## 2. Rules by area

Columns: Rule | Why | Level and strength | Enforced by | Source | Skill (has / contradicts / lacks).

### 2.1 Solution structure and project files

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Use `.slnx` for new solutions | Default since the .NET 10 SDK; diff-friendly | L1 recommended | `dotnet new sln` | learn: dotnet-sln | lacks |
| Put shared MSBuild settings in `Directory.Build.props` and versions in `Directory.Packages.props` (CPM) | One place for settings | L1 recommended; L3 (eShop and both Clean Architecture templates) | `ManagePackageVersionsCentrally` | NuGet CPM docs | lacks |
| Turn on transitive pinning with CPM | Patches vulnerable transitive packages centrally | L1 documented; L3 (eShop, jasontaylordev and ardalis templates) | `CentralPackageTransitivePinningEnabled` | NuGet CPM docs | lacks |
| Pin the SDK in `global.json` with `rollForward: latestFeature` and set the test runner | Reproducible builds; MTP runner | L1 recommended; eShop does it | global.json | learn: global-json; eShop | lacks |
| Keep the namespace equal to the folder path | Discoverability | L1 (template sets `dotnet_style_namespace_match_folder`) | IDE0130 | style rules | lacks (already enforced) |
| Organise new code by feature when nothing else exists; add no MediatR or repository layers by default | Less ceremony | L3 consensus (Bogard, Jovanović); not an L1 rule. eShop uses minimal API endpoint classes plus services. | none | blogs; eShop | has |
| Interfaces for external services in the core; their implementations outside it | The core never depends on a provider; an implementation is swapped or faked | L1 (Microsoft's guide: "defining abstractions, or interfaces, in the Application Core, which are then implemented by types defined in the Infrastructure layer"); L3 (jasontaylordev `Application/Common/Interfaces/`; ardalis `Core/Interfaces/IEmailSender.cs`, with `FakeEmailSender` and `MimeKitEmailSender` side by side in `Infrastructure/Email/`). eShop splits by service instead. No source gives a rule for choosing among several implementations. | ArchitectureTests (gateways) | learn: common-web-application-architectures (page dated 2026-12-04, read 2026-12-18); both templates' repos (read 2026-12-18) | has (decision 21) |

### 2.2 Naming

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| PascalCase for types, methods, properties, events, constants (including private and local constants) | .NET convention | L1 required by convention | IDE1006 plus naming rules | learn: identifier-names; runtime coding-style #12 | has (constants) |
| `_camelCase` for private and internal fields; `s_` for static, `t_` for thread-static | runtime and docs convention | L1 recommended (not part of the Framework Design Guidelines) | IDE1006 | identifier-names | has |
| Private `static readonly` fields: the `dotnet new editorconfig` template makes them PascalCase, while runtime uses `s_` | **Microsoft is inconsistent here** | contested inside L1 | IDE1006 | template output (lab) vs runtime | skill uses `s_` (matches runtime) |
| Interfaces start with `I`; generic type parameters start with `T` | | L1 | IDE1006 | identifier-names | lacks (trivial) |
| `Async` suffix on methods that return an awaitable; exempt framework-called methods (controller actions, event handlers) | Tells the caller to await | L1 recommended | IDE1006 custom rule (verified in the lab) or VSTHRD200 (pick one) | learn: TAP naming; async-scenarios | has |
| Primary-constructor parameters are camelCase for classes and PascalCase for records | They become properties on records | L1 | IDE1006 (parameters) | coding-conventions; identifier-names | partly |
| Use `nameof(...)` instead of string literals | Refactor-safe | L1 (runtime #14) | CA1507 | runtime coding-style | lacks |

### 2.3 Modern C# features: use and avoid

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| File-scoped namespaces | Less nesting | L1 | IDE0161 (verified) | coding-conventions | has; **can be deleted** |
| `using` directives **outside** the namespace | Inside, name resolution is context-sensitive (Learn shows the failure) | L1 recommended | IDE0065 `csharp_using_directive_placement = outside_namespace` | coding-conventions | lacks |
| Collection expressions `[]`, `[a, ..b]`; on C# 15, `[with(capacity: n), ..]` | Concise; the compiler picks the best type | L1 ("use collection expressions to initialize all collection types") | IDE0028, IDE0300–IDE0305 (`dotnet_style_prefer_collection_expression`) | coding-conventions; csharp-15 | has; **can be deleted** |
| Use `required` and `init` instead of constructors or `= null!` to force initialisation | Honest nullability | L1 recommended | none direct; MA0191 bans `!` | coding-conventions ("Use required properties") | lacks; **pairs with the `null!` ban** |
| Pattern matching: `is null`, `is not null`, switch expressions, property patterns | Clearer, overload-safe | L1 | IDE0041 (ReferenceEquals only), IDE0019/0020/0066/0078/0170; RCS1248 for `== null` (not verified) | style rules | has |
| Use the C# 14 `extension(T source) { }` blocks for extension members, including extension properties | The new syntax; Microsoft docs and the BCL use it | L1 (available, not mandated) | none | csharp-14; extension-methods docs | **lacks** (the skill only knows `this` methods) |
| `field` keyword instead of a backing field just for validation | Less boilerplate | L1 | IDE0032-like | csharp-14 | lacks |
| On net11: C# 15 `union` and `closed` hierarchies for closed result sets; exhaustive switch with no default arm | Compiler-checked exhaustiveness; STJ and ASP.NET Core serialise unions | L1 (new) | CS8509 | csharp-15; aspnetcore-11 unions | lacks (gate on net11) |
| Raw string literals over escapes; interpolation over concatenation | | L1 | IDE0071-ish | coding-conventions | lacks (minor) |
| Primary constructors only for small types; copy parameters used beyond construction into `private readonly _field` | Avoid a mutable captured parameter | L1 (runtime #20, same as the skill) | CS9124 (double capture), MA0143 | runtime coding-style | **has (identical to runtime)** |
| Seal internal or private types unless derived | Perf and intent | L1 (runtime #19) | CA1852 (fires at `latest-recommended`, verified) | runtime coding-style | skill says services "may be sealed" and DTOs "not sealed": **CA1852 flags internal DTO classes** |
| Use the `Lock` type (net9+) instead of `lock(object)` | | L1 | IDE0330 | style rules | lacks |
| `TimeProvider` for time, not `DateTime.Now`/`UtcNow` | Testable time | L1 (TimeProvider docs) | RS0030 with BannedSymbols (verified), MA0167/MA0188 | timeprovider-overview | has; prose alone is not followed, needs RS0030 |
| `DateTimeOffset` instead of `DateTime` in API contracts | Keeps the offset | L1 (dotnet/skills dotnet-webapi) | MA0132/MA0133 partly | dotnet/skills | lacks |

### 2.4 Nullability

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| `<Nullable>enable</Nullable>` everywhere; fix warnings, don't suppress them | | L1 (template default) | props; CS86xx as errors in CI | templates | has (implicitly) |
| Never `null!` or `default!` to silence the compiler | Hides real nulls | L1 spirit (dotnet/skills csharp-expert: "Do not use … null-forgiving operators"); no CA rule | **MA0191** (Meziantou, off by default) | dotnet/skills csharp-expert | has; **widely broken: enforce with MA0191 as a warning first** |
| Validate public inputs with `ArgumentNullException.ThrowIfNull` and `ArgumentException.ThrowIfNullOrWhiteSpace`, `ThrowIfNegative` and so on | | L1 | CA1510–CA1513 (verified; `dotnet format` fixes them) | CA docs | has; **can be deleted** |

### 2.5 Async

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Async all the way; never `.Result`, `.Wait()` or `GetAwaiter().GetResult()` | Thread-pool starvation, deadlocks | L1 (ASP.NET Core best practices); Fowler | VSTHRD002, VSTHRD103 (verified), CA1849 (off by default), MA0042 | aspnetcore best-practices; AsyncGuidance | has |
| Never `async void` except event handlers | It crashes the process | L1 | VSTHRD100 (verified), VSTHRD101 for lambdas | async-scenarios; Fowler | **lacks** |
| Accept and forward `CancellationToken` | Stop work when the client disconnects | L1 | CA2016 (verified, fixable); MA0040 | CA2016; dotnet-webapi skill | has; forwarding **can be deleted** |
| Don't wrap blocking I/O in `Task.Run` in ASP.NET Core | It still blocks a pool thread | L1 + Fowler | none | best-practices; Fowler | lacks |
| Observe every task (no fire-and-forget); run background work in `BackgroundService` or a queue | Lost exceptions | L1 | VSTHRD110, CS4014 | best-practices ("Complete long-running tasks outside HTTP requests") | lacks |
| `ConfigureAwait(false)`: **libraries yes, app code no** (no sync context in ASP.NET Core) | | L1 (aspnetcore repo sets CA2007 to warning; ConfigureAwait FAQ) | CA2007 (library projects only) | aspnetcore .editorconfig; async-scenarios | Published library packages only |
| `ValueTask` only when measured | | L1 | CA2012 | async-scenarios | has |
| Dispose a `CancellationTokenSource` used for a timeout; `TaskCompletionSource` with `RunContinuationsAsynchronously` | | L3 (Fowler) | none | AsyncGuidance | lacks (niche) |

### 2.6 Dependency injection

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Constructor injection; no service locator, no `BuildServiceProvider` while configuring, no static `ApplicationServices` | | L1 | ASP0000 (BuildServiceProvider) | DI guidelines | has |
| No captive dependencies (scoped in singleton); keep scope validation on (`ValidateScopes`/`ValidateOnBuild`; on in Development) | | L1 | runtime check | DI guidelines | has (lifetimes) |
| Keep DI factories fast and synchronous; no async resolution | Deadlocks | L1 | none | DI guidelines | lacks |
| Don't dispose services resolved from the container | | L1 | none | DI guidelines | lacks |
| Interface for every service (dotnet/skills dotnet-webapi) | testability | L1-adjacent skill; contested (L3 Bogard, Jovanović: only when needed) | none | dotnet/skills | skill says no needless abstractions: **contested** |

### 2.7 Configuration

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Use the options pattern, bound with `AddOptionsWithValidateOnStart<T>().Bind(...).ValidateDataAnnotations()` | Fail at startup, not at first use | L1 | none | learn: options (2026-11-01) | has (options) but **lacks validate-on-start** |
| Use the options validation source generator (`[OptionsValidator]`) for AOT and trimming; on .NET 11, async startup validation (`IAsyncStartupValidator`) | | L1 | none | options-validation-generator; .NET 11 libraries | lacks |
| `IOptions` (singleton), `IOptionsSnapshot` (scoped, per request), `IOptionsMonitor` (live changes) | Lifetimes | L1 | none | options | lacks |
| Secrets come from environment, user-secrets or a vault, never from committed appsettings | | L1 | gitleaks (kit) | security docs | covered by the security-rules skill |

### 2.8 Minimal APIs and controllers; validation; errors

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| New HTTP APIs use **minimal APIs**; controllers only for MVC-specific needs | "Minimal APIs are the recommended approach" | L1 recommended (Learn apis.md, 2026-12-03) | none | aspnetcore fundamentals/apis | skill: keep existing (fine); **lacks the default for new APIs** |
| Group endpoints per resource with `MapGroup` and a `Map<Resource>` extension; return `TypedResults` with `Results<T1,T2>` | OpenAPI metadata from types | L1 (eShop, dotnet/skills) | none | eShop CatalogApi; dotnet-webapi skill | lacks |
| Built-in OpenAPI (`AddOpenApi`/`MapOpenApi`); no Swashbuckle on new .NET 9+ projects; XML docs flow into OpenAPI | Owner tooling | L1 (template), dotnet/skills: "Do NOT add any Swashbuckle" | none | openapi overview; webapi template (lab) | lacks; **the repos use Swashbuckle** |
| Validation: `builder.Services.AddValidation()` (DataAnnotations, source-generated, .NET 10+; async in 11) | Built in | L1 | none | learn: validation (2026-10-20) | lacks |
| FluentValidation: the owner deprecated `FluentValidation.AspNetCore` auto-validation (NuGet marks it Legacy) and recommends **manual** validation; auto-validation only through third parties (such as SharpGrip) | | L2 | none | FV docs; NuGet deprecation | skill says "project's mechanism": fine; **contested** |
| Errors: `AddProblemDetails()` + `UseExceptionHandler()` + `IExceptionHandler` that maps exceptions to status codes; never send `exception.Message` to clients | RFC 9457 ProblemDetails | L1 | none | error-handling-api (2026-11-19) | has (ProblemDetails) |
| Since .NET 10 the exception middleware **no longer logs** exceptions that an `IExceptionHandler` handled, so log them in the handler | Behaviour change | L1 | none | aspnetcore-10 release notes | consistent ("log once where handled"); **add the fact** |
| Catch specific types. Learn's docs code still allows `catch (Exception)` **with a filter**; the skill bans `catch (Exception ex) when (ex is X)` | | L1 nuance | CA1031 (off by default), CA2200 (warning by default) | coding-conventions | stricter than L1: fine |
| Expected failures: a result type or (net11) unions; exceptions for the unexpected; avoid exceptions on hot paths; `Try*` methods | | L1 (exceptions best practices); contested (Result libraries) | none | best-practices-for-exceptions | has |
| Enums as strings in JSON (`JsonStringEnumConverter`); reject unknown members when strictness is wanted (`UnmappedMemberHandling.Disallow`) | | L1 (dotnet/skills); validation docs | none | dotnet-webapi; validation | lacks |

### 2.9 Data access

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Read-only queries use `AsNoTracking`; project only the needed columns; avoid cartesian explosion (`AsSplitQuery`); page large sets | Perf | L1 | none | EF efficient-querying | lacks |
| No records for EF entities | EF needs reference identity | L1 | none | learn: records | lacks |
| `DbContext` is scoped; pooled factory for perf | | L1 | none | EF docs | lacks |
| RabbitMQ: long-lived connection; never share a channel between threads that publish; automatic recovery | Frame interleaving | L2 (RabbitMQ docs) | none | rabbitmq dotnet-api-guide | lacks |
| Parameterised SQL only | Injection | L1 | CA2100, CA3001 (off by default) | CA docs | covered by the security-rules skill |
| `Microsoft.Data.SqlClient`, not `System.Data.SqlClient` | The old one is deprecated (announced 2024; not re-verified) | L1 | NuGet deprecation | | lacks |

### 2.10 HTTP clients and resilience

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Use `IHttpClientFactory` typed or named clients, or one static `HttpClient` with `PooledConnectionLifetime`; never `new HttpClient()` per call | Socket exhaustion, DNS changes | L1 | none | httpclient-guidelines | has |
| Resilience with `Microsoft.Extensions.Http.Resilience` `.AddStandardResilienceHandler()` (11.1.0); not `Microsoft.Extensions.Http.Polly` | The current owner API | L1 | none | learn: http-resilience | Use the current resilience API for new code |
| Polly licence: a $20/month maintenance fee from 2026-11-16 for companies earning at least $20k from a product, **only for the next major version and only for direct references**; using it through Microsoft.Extensions.Resilience is exempt | Cost | L2 | none | Polly README | lacks |

### 2.11 Logging and telemetry

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Message templates with named placeholders, never interpolation | Structured logs | L1 | CA2254 (verified), CA2017, CA2023 (warnings by default) | logging overview | has; **can be deleted** |
| Hot paths: `[LoggerMessage]` source-generated methods | No boxing or parsing | L1 recommended | CA1848 (off by default), CA1873 | high-performance-logging | lacks |
| Pass the exception as the first argument (`LogError(ex, ...)`) | | L1 | none | logging overview | has (implicitly) |
| Don't log secrets or PII; use data classification and redaction (`Microsoft.Extensions.Compliance`) | | L1 | MA0153 | | security-rules skill |
| OpenTelemetry through `AddOpenTelemetry().WithTracing/WithMetrics` and OTLP. On .NET 11 subscribe to the `"Microsoft.AspNetCore"` source; `OpenTelemetry.Instrumentation.AspNetCore` is no longer needed | Native semantic conventions | L1 | none | aspnetcore-11 native-otel-tracing | lacks |
| Custom metrics with `IMeterFactory`; activities with `ActivitySource` | | L1 | none | learn diagnostics | lacks |

### 2.12 Caching

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| `HybridCache` (Microsoft.Extensions.Caching.Hybrid 11.1.0) instead of hand-rolled `IMemoryCache` + `IDistributedCache` | L1+L2 cache, stampede protection, tags | L1 recommended | none | learn: caching (2026-07-28) | skill says cache only with evidence (good); **add HybridCache as the default when caching** |
| Output caching or response caching for HTTP | | L1 | none | aspnetcore caching | lacks |

### 2.13 Messaging

Microsoft's [Clean Architecture guide](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures) groups data access and other external implementations under Infrastructure. Its [domain events guidance](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation) separates domain facts from integration events for committed changes; its [integration-event communication guidance](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/multi-container-microservice-net-applications/integration-event-based-microservice-communications) discusses the bus abstraction, subscription handlers, persistence consistency and idempotence (checked 2026-12-19). These support dependency inversion and distinct transport responsibilities, not a prescribed project name or a project per adapter. Decision 25 deliberately chooses Persistence and optional Messaging as separate projects, with per-host registration, without requiring any messaging library.

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Commands point-to-point to one consumer (queue), events publish/subscribe to any number of subscribers (topic); name and channel agree | One owner acts on a command; a fact can interest many | L1 | ArchitectureTests (`*Command`/`*Event` suffixes) | [async message-based communication](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/architect-microservice-container-applications/asynchronous-message-based-communication) ("especially well suited for sending asynchronous commands"); [Service Bus queues, topics and subscriptions](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-queues-topics-subscriptions) (queues "Point-to-point", topics "Publish/subscribe (one-to-many)"), checked 2026-12-19 | has (decision 25) |
| One event publisher or several (generic, per feature, per scope) | Depends on the project | L3 | none | The guide's event bus is an optional abstraction ("can be designed as an abstraction or interface") | has: the repo's choice (decision 25) |
| Idempotent consumers; outbox when a DB write and a publish must agree | At-least-once delivery | L1 and L3 | none | Microsoft integration-event guidance; MassTransit and Wolverine docs | has (decision 25) |
| MassTransit v9 is commercial (Massient); v8 stays Apache-2.0 | Licence | L2 | none | masstransit.io | lacks |

### 2.14 Security (short; the kit has a security-rules skill)

The rules here:

- HTTPS and HSTS.
- Authentication and authorization by policy.
- Rate limiting (`AddRateLimiter`).
- Antiforgery for forms.
- No secrets in code.
- `CA5350`/`CA5351`/`CA5359`/`CA5394` as warnings.
- NuGet audit as an error for high and critical advisories.

Source: L1 Learn security. The skill lacks all of them, which is fine: they belong in security-rules.

### 2.15 Tests

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| xUnit v3 (`xunit.v3` 4.0.4) on Microsoft.Testing.Platform; v2 is in maintenance mode ("upgrade at your earliest convenience") | The owner says so; .NET 11 test templates default to it | L1 + L2 | `global.json` `"test": {"runner": "Microsoft.Testing.Platform"}` | xunit.net; .NET 11 SDK notes; eShop | skill: "use the libraries already referenced" (fine); **lacks the v3 default for new projects** |
| Don't mix VSTest and MTP projects in one solution | Unsupported | L1 | none | test-platforms-overview (2026-11-05) | lacks |
| Name tests `Method_Scenario_ExpectedBehavior`; classes `<Type>Tests` (plural) | | L1 docs convention | none (CA1707 is off by default) | unit-testing-best-practices | **differs** (see section 3) |
| Arrange–Act–Assert, no logic in tests, no test-order dependence | | L1 | none | best practices | has AAA; lacks "no order dependence" (no `Xunit.Priority`) |
| Integration tests with `WebApplicationFactory<Program>`, real dependencies through Testcontainers (`Testcontainers.XunitV3`) | | L1 + L2 | none | Learn integration tests; Testcontainers docs | has (integration over mocks) |
| `FakeTimeProvider` (Microsoft.Extensions.TimeProvider.Testing); `FakeLogger` (Microsoft.Extensions.Diagnostics.Testing) | First-party fakes | L1 | none | NuGet | lacks |
| Coverage: `Microsoft.Testing.Extensions.CodeCoverage` (MTP) or `coverlet.MTP`; `coverlet.collector` only on VSTest | | L1 + L2 | none | NuGet | lacks |

### 2.16 Performance

The skill already matches L1 ("Clear, correct code until profiling shows a significant bottleneck"). Add:

- Use the `CA18xx` performance rules (on at `latest-recommended`) instead of prose.
- Measure with BenchmarkDotNet.
- Cache `JsonSerializerOptions` (CA1869).
- Use `SearchValues` (CA1870).
- `[GeneratedRegex]` (SYSLIB1045): keep it on, as L1 does.

---

### 2.17 Published packages (read 2026-12-18)

| Rule | Why | Level | Enforced by | Source | Skill |
|---|---|---|---|---|---|
| Add an overload instead of a parameter, even an optional one | An added parameter is a binary break: "assemblies compiled against the older version of your library ... throw a MissingMethodException" | L1 | package validation (CP0002) | library-guidance/breaking-changes (2023-03-14); apicompat baseline-version-validator (2025-08-21) | has |
| Never sealing an unsealed type, renaming a parameter or member, removing a getter or setter, changing a member's type, sync to async | Breaks compiled or recompiled consumers | L1 | package validation (partly) | core/compatibility/library-change-rules (2026-04-14) | has |
| `[Obsolete]` with the replacement before removing; removing is a break | "Removing APIs is a binary breaking change" | L1 Consider | none | breaking-changes | has |
| Package validation with a baseline (`EnablePackageValidation`, `PackageValidationBaselineVersion`); intended breaks in `CompatibilitySuppressions.xml` | "Validates that there are no breaking changes across versions" | L1 | the SDK | apicompat package-validation overview (2025-08-21) | has (template) |
| `ConfigureAwait(false)` in libraries, CA2007 off in apps | "intended for libraries, where the code may be executed in arbitrary environments" | L1 | CA2007 (off by default) | quality-rules/ca2007 (2026-12-04) | has (template) |
| SemVer; a prerelease suffix on unstable builds; never a fixed AssemblyVersion; Consider AssemblyVersion with the major only | | L1 Consider/Do | none | library-guidance/versioning (2026-12-11) | partly (major-only not adopted) |
| Minimum-version dependencies only; no exact versions or upper bounds; no unneeded dependencies | NuGet's lowest applicable version rule | L1 | none | library-guidance/dependencies (2025-12-04) | has |
| Symbols as `.snupkg` (`IncludeSymbols`, `SymbolPackageFormat`) | "NuGet.org's symbol server only accepts the new symbol package format" | L1 Consider | the template | library-guidance/nuget (2026-11-26); nuget symbol-packages-snupkg (2026-05-05) | has (template) |
| Source Link; deterministic builds with `ContinuousIntegrationBuild` in CI | "Source Link is now included in the .NET SDK" (.NET 8) | L1 Consider | the SDK; the root template sets `ContinuousIntegrationBuild` | library-guidance/sourcelink (2025-07-31); whats-new dotnet-8 sdk; msbuild-props | has |
| No strong naming for .NET Core/5+ only | "Strong naming is not required for libraries that target .NET Core/5+ only" | L1 | none | library-guidance/strong-naming (2026-03-24) | has |
| Public API analyzers (RS0016/RS0017, `PublicAPI.*.txt`) | Every API change visible in review | L1 tool, optional | the analyzer | dotnet/roslyn-analyzers help (repo archived 2026-11-12; 5.6.0 now from dotnet/roslyn) | not adopted: package validation covers breaks |

Not on Microsoft's pages: `class` to `record`, a new `required` member and `set` to `init` on a public type. They break consumers by the language rules (record equality by value; "The compiler issues an error if the member isn't initialized at all").

## 3. The skill's personal choices compared with Microsoft (not errors)

| Personal choice | Microsoft (L1) | Adoption (L3) | Tool that can enforce it | Keep or move |
|---|---|---|---|---|
| **One blank line between all members, including consecutive constants, fields and auto-properties** | Docs: "Add at least one blank line between method definitions and property definitions". Runtime: no double blank lines, and its example file has **fields back to back**. Nothing asks for blanks between fields. | Most Microsoft and OSS code groups fields with no blank line. StyleCop SA1516 wants blanks between elements (field handling not verified). | **Roslynator.Formatting.Analyzers 5.1.0: RCS0010 + RCS0012** with `roslynator_blank_line_between_single_line_declarations_of_same_kind = true`. Verified: `dotnet format` inserts them (one or two passes; RCS0013 is deprecated, don't use it). | Personal; fully enforceable. **Delete the prose and the BAD/GOOD example; keep one line.** |
| **Blank-line "statement blocks" inside methods** | Only IDE2003 (experimental): a blank line after a block before the next statement. IDE2000: no double blanks. IDE2002: no blank between consecutive braces. Nothing about a blank before an `if` or before `return`. | Rare as a rule. ReSharper and Rider users can set it. | IDE2003/IDE2000/IDE2002 (verified, `dotnet format` fixes them). **ReSharper CleanupCode** (free `JetBrains.ReSharper.GlobalTools` 2026.3.1) with `resharper_csharp_blank_lines_before_block_statements = 1`, `..._after_block_statements = 1`, `..._before_control_transfer_statements = 1`, `remove_blank_lines_near_braces_in_code = true` adds blanks before and after `if`/`foreach` and before `return` (verified on macOS arm64). No tool knows "a declaration that depends on the block above". | Personal. The mechanical parts are enforceable. Keep only the semantic part (grouping by kind and by dependency) as one sentence plus one example. |
| **Always `var`** | Split. Learn docs and runtime: `var` only when the type is apparent. The `dotnet new editorconfig` template has all three options `false:silent`. **But the dotnet/aspnetcore repo uses `var` everywhere** (`csharp_style_var_* = true:suggestion`). | Widespread in app code (ASP.NET Core repo, many OSS projects). | IDE0007 with the three options `true:warning` (verified, auto-fixed). | Keep (an L1 repo does the same). **Delete the prose**; the analyzer owns it. |
| **DTOs as plain mutable classes, not sealed, not records** | Learn: "Choose a record class when the type's main purpose is to store data"; "Use required properties". The dotnet/skills `dotnet-webapi`: **"Use sealed record for all DTOs … Do not use mutable classes"**. Runtime #19: seal internal types (CA1852 flags internal DTOs). | Records are common for DTOs in new code. Mutable classes stay common with controllers, AutoMapper and HotChocolate inputs. | CA1852 (internal types only). Nothing enforces "class". | **Differs from L1.** If kept, disable CA1852 for DTO folders or keep DTOs public. Recommendation (owner): `sealed record` with `required init` for new request and response contracts. Your choice. |
| **`source` as the name of the `this`/receiver parameter** | No guideline. The BCL LINQ uses `source`. C# 14 docs examples use descriptive names (`extension(IEnumerable<int> sequence)`). | `source` is common (LINQ precedent). | None (IDE1006 can't target the receiver). | Keep; consistent with the BCL. Extend the rule to `extension(T source)` blocks. |
| **Test class `<Type>Test` (singular); method `Subject_Outcome[WhenCondition]`** | Learn: three parts, `Method_Scenario_Expected` (`Add_SingleNumber_ReturnsSameNumber`); classes `StringCalculatorTests` (plural). | `Tests` plural dominates (templates, eShop). | None. | Personal. A small difference; moving to `Tests` and three-part names follows the owner. |
| **Member order with static methods after instance methods, and events grouped with properties** | Runtime: fields at the top. StyleCop SA1201 (the de-facto encoding): fields, constructors, finalizers, delegates, events, enums, interfaces, extension blocks, properties, indexers, operators, methods, nested types. SA1202: public first. **SA1204: static before instance.** | StyleCop.Analyzers is the most-downloaded third-party analyzer (300.9M). | SA1201/SA1202/SA1203 (and `stylecop.ordering.memberKindOrder` to customise the kind order, new in 1.3.x). **Turn SA1204 off** to keep statics last. `Dispose` placement can't be enforced. | Decided: StyleCop's order, SA1201-SA1204 on (decision 20, 2026-12-18). |
| One extensions class per extended type in `Extensions/<Type>Extensions.cs` | No L1 rule (Learn: extension methods are brought into scope per namespace). | Common. | MA0048 (file name equals type name) partly. | Keep. |
| Never `partial` for services | No L1 rule. | L3 consensus (`partial` is for generators). | MA0204 removes needless `partial`. | Keep. |
| Doc comments only on interfaces, endpoints and helpers | L1: docs samples use XML comments for all public members; ASP.NET Core feeds XML docs into OpenAPI (so endpoints and DTOs **benefit** from summaries). | Mixed. | CS1591 when `GenerateDocumentationFile` is on (the user suppresses it with NoWarn). | Keep for services. Consider summaries on API DTOs if using built-in OpenAPI. |

---

## 4. Contested points (both sides and a recommendation)

1. **`var` everywhere or only when the type is apparent.** Microsoft is split: aspnetcore on one side, runtime, docs and the template on the other. *Recommendation:* keep `var` everywhere (an owner repo does it) and enforce IDE0007.
2. **DTOs as mutable classes or as records.** L1 Learn and dotnet/skills favour (sealed) records; mutable classes are needed by some binders and mappers. *Recommendation (owner):* records with `required`/`init` for new contracts; keep classes where a framework needs setters.
3. **Minimal APIs or controllers.** L1 recommends minimal APIs for new APIs; controllers remain for MVC features. *Recommendation:* keep what exists; minimal APIs for new services.
4. **Validation.** Built-in `AddValidation` (L1, minimal APIs, .NET 10+) or FluentValidation. The FV owner deprecated its ASP.NET Core auto-validation and recommends manual calls. *Recommendation:* built-in DataAnnotations for simple rules; FluentValidation invoked manually (the owner's way) for complex rules. SharpGrip auto-validation is a third-party shim.
5. **Swashbuckle or built-in OpenAPI.** L1 template plus dotnet/skills: built-in. Swashbuckle is still maintained (11.0.1). *Recommendation:* built-in for new projects (owner); migrate existing ones only when touched.
6. **Formatter: `dotnet format`, CSharpier or ReSharper CleanupCode.**
   - `dotnet format` is the owner tool and reads `.editorconfig`.
   - CSharpier 1.4.3 (24.9M downloads) is opinionated, needs IDE0055 and many SA rules off, and does not add the user's blank lines. It **preserves** existing blank lines (verified), so it doesn't fight Roslynator or ReSharper blank-line fixes.
   - ReSharper CleanupCode is the only tool that adds blank lines before blocks and before `return`.
   - *Recommendation:* `dotnet format` as the single formatter, Roslynator formatting rules for member blank lines, IDE2000/2002/2003 for statements. Add ReSharper CleanupCode (blank-line settings only) only if the user wants "blank before `if` and `return`" enforced; otherwise drop that sub-rule from the skill.
7. **Test framework.** xUnit v3 (the template default on .NET 11, the most-used framework) vs MSTest 4 (Microsoft-owned) vs TUnit (fast, MTP-only, 10M downloads). *Recommendation:* xUnit v3 on MTP (the owner's template default and the most popular).
8. **Mocking.** Moq (1.36B downloads, the SponsorLink episode in 2023) vs NSubstitute (359M, BSD) vs FakeItEasy. *Recommendation:* keep Moq where it exists; NSubstitute for new test projects. Popularity favours Moq; trust and history favour NSubstitute.
9. **Assertions.** FluentAssertions 8 is commercial (Xceed; free only for non-commercial and OSS use). Alternatives: AwesomeAssertions 9.6.0 (an Apache fork), Shouldly 4.3.0, or the built-in `Assert`. *Recommendation:* the built-in xUnit `Assert`; Shouldly if fluent assertions are wanted.
10. **Result types, exceptions or unions.** *Recommendation:* keep the project's model. On net11 prefer C# 15 `union` over OneOf/ErrorOr for new code. Microsoft's union blog says existing libraries don't need to switch.
11. **`TreatWarningsAsErrors` locally or in CI.** *Recommendation:* CI only (`Condition="'$(CI)' == 'true'"`), so local work isn't blocked. eShop and the Clean Architecture templates set it everywhere; this is contested.
12. **`ConfigureAwait(false)`.** Libraries yes (aspnetcore sets CA2007 to warning), apps no. *Recommendation:* CA2007 as a warning in the published packages only.
13. **Service interfaces always (dotnet/skills) or only when needed (the skill).** *Recommendation:* keep the skill's position; it is a design choice, and the L1 skill's rule is advice for generated samples.
14. **Member order.** StyleCop's SA1201–SA1204 order vs the user's order (statics last). *Decided (2026-12-18):* SA1201–SA1204 on, statics before instance members, the most common encoding (decision 20).
15. **Static readonly field naming.** Runtime `s_` vs the template's PascalCase. *Recommendation:* keep `s_` (runtime, the owner's own code).
16. **Where an external provider's implementation lives.** Microsoft's guide and both templates: Infrastructure. A project per provider lets each host add only the providers it uses. *Recommendation:* a gateway project per provider that references Application (decision 21); keep Persistence data-only (decision 25).
17. **Sealing new public types in a package.** The Framework Design Guidelines (a 2008 reprint, marked possibly out of date): "DO NOT seal classes without having a good reason". Sealing later is a break (library change rules), unsealing is not listed as one. *Recommendation:* seal new public types unless designed for inheritance (decision 22).

---

## 5. Licence changes that affect defaults

| Package | Status | Last free version | Source |
|---|---|---|---|
| MediatR | v13+ dual RPL-1.5 or commercial (Lucky Penny). Free for companies under $5M revenue, non-profits, education and non-production; a licence key is needed (audit only). Current: 15.0.0. | 12.5.0 (Apache-2.0) | jimmybogard.com (2025-07-02); codewithmukesh (2026-09-07, secondary) |
| AutoMapper | v15+ same model. Current: 17.0.0. A DoS CVE (CVE-2026-32933) is reportedly fixed only in commercial lines (secondary source, not verified on GHSA). | 14.0.0 (MIT) | same |
| MassTransit | v9 commercial (Massient). v8 Apache-2.0, said to get security patches through at least the end of 2026. Pricing not confirmed on an official page. | v8 | masstransit.io (redirects to massient); secondary |
| FluentAssertions | v8 commercial Xceed licence. 8.11.0. | 7.x (Apache-2.0) | secondary; AwesomeAssertions fork 9.6.0 |
| Moq | MIT. In 2023 v4.20.0 shipped SponsorLink (it hashed emails), which was removed in 4.20.2. Trust concerns persist. | n/a | changelog; secondary |
| Polly | BSD-3, plus a maintenance fee for the next major after 2026-11-16 (direct references, companies earning at least $20k) | current 8.x unaffected | Polly README |
| SixLabors.ImageSharp | Six Labors Split License: free under $1M revenue (community licence) and for non-profits; the current pricing page says a licence key is required to build. Whether that applies to 3.x was not verified. Current: 4.1.4. | | sixlabors.com/pricing |

The standard adds none of MediatR, AutoMapper, MassTransit or FluentAssertions. Moq, Polly (through Http.Polly) and ImageSharp need checking before use.

---

## 6. Tooling baseline

**One owner per job.**

| Job | Owner | Microsoft default? | Package and version | Adoption |
|---|---|---|---|---|
| Whitespace, indentation, braces, spacing | `dotnet format` (IDE0055) from `.editorconfig` | yes (SDK) | in-box | universal |
| Code style (var, namespaces, collection expressions, throw helpers, `is null`) | IDE rules with `EnforceCodeStyleInBuild` | yes | in-box | |
| Quality and performance (CA) | .NET analyzers at `AnalysisLevel=latest-recommended` | yes | in-box (NetAnalyzers 11.0.101 ships with the 11 SDK) | |
| Naming | IDE1006 rules (severity through `dotnet_diagnostic.IDE1006.severity`; a naming rule's own severity is IDE-only) | yes | in-box | |
| Blank lines between members | Roslynator.Formatting.Analyzers RCS0010 + RCS0012 | no (now under the dotnet GitHub org) | 5.1.0 (22.1M) | medium |
| Blank lines in statements | IDE2000/IDE2002/IDE2003 (experimental); optionally ReSharper CleanupCode | IDE yes; ReSharper no | JetBrains.ReSharper.GlobalTools 2026.3.1 (free) | |
| Member order | StyleCop SA1201/SA1202/SA1203 only | no | StyleCop.Analyzers 1.3.180 (300.9M; C# 15 support stated) | highest third-party |
| Async and threading | CA2016 + Microsoft.VisualStudio.Threading.Analyzers (VSTHRD002/100/101/103/110; VSTHRD200 **off**, IDE1006 owns naming) | Microsoft-made, not default | 18.13.4 (158M) | high |
| Banned APIs (`DateTime.Now`/`UtcNow`, `DateTimeOffset.Now`/`UtcNow`, `Task.Wait`) | BannedApiAnalyzers RS0030 | Microsoft-made | 5.6.0 (71.9M) | high |
| `null!` ban | Meziantou MA0191 only (set every other MA rule to none, or accept the overlap list) | no | Meziantou.Analyzer 3.0.357 (34.5M) | medium |
| Vulnerable packages | NuGet audit (NU1901–NU1904), mode `all` by default on net10+ | yes | in-box | |
| Coverage | Microsoft.Testing.Extensions.CodeCoverage (MTP) | yes (Microsoft) | 18.12.0 | |
| Formatting check in hooks and CI | `dotnet format --verify-no-changes` | yes | in-box | |

**Analyzer overlap, and what to skip.**

- **SonarAnalyzer.CSharp** (128.7M downloads) duplicates much of CA and Meziantou. Use it only with a SonarQube server.
- **Full Meziantou** duplicates more than 30 CA rules (its own comparison page: MA0001≈CA1307, MA0004≈CA2007, MA0040≈CA2016, MA0053≈CA1852 and others). If adopted, enable only the rules CA doesn't have: MA0191, MA0155, MA0048, MA0143, MA0153.
- **Full StyleCop** conflicts with IDE0055 and with CSharpier. Enable only the ordering rules.
- **Roslynator.Analyzers** (not the Formatting package) overlaps IDE rules; skip it.

**Verified `Directory.Build.props`** (built on SDK 10.0.300; on .NET 11, `latest` now really means 11):

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AnalysisLevel>latest-recommended</AnalysisLevel>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <GenerateDocumentationFile>true</GenerateDocumentationFile> <!-- needed for IDE0005 on build and for OpenAPI XML docs -->
    <NoWarn>$(NoWarn);CS1591</NoWarn>
    <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile> <!-- apps; libraries need not commit the lock -->
  </PropertyGroup>
  <PropertyGroup Condition="'$(CI)' == 'true'">
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <WarningsNotAsErrors>$(WarningsNotAsErrors);NU1901;NU1902</WarningsNotAsErrors> <!-- high/critical stay errors -->
    <RestoreLockedMode>true</RestoreLockedMode>
    <ContinuousIntegrationBuild>true</ContinuousIntegrationBuild>
  </PropertyGroup>
  <ItemGroup>
    <AdditionalFiles Include="$(MSBuildThisFileDirectory)BannedSymbols.txt" />
  </ItemGroup>
</Project>
```

**Verified `Directory.Packages.props`** (analyzers through `GlobalPackageReference`, applied to every project):

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
    <CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>
  </PropertyGroup>
  <ItemGroup>
    <GlobalPackageReference Include="Microsoft.CodeAnalysis.BannedApiAnalyzers" Version="5.6.0" />
    <GlobalPackageReference Include="Microsoft.VisualStudio.Threading.Analyzers" Version="18.13.4" />
    <GlobalPackageReference Include="Roslynator.Formatting.Analyzers" Version="5.1.0" />
  </ItemGroup>
</Project>
```

`BannedSymbols.txt`:

```
P:System.DateTime.Now;Inject TimeProvider
P:System.DateTime.UtcNow;Inject TimeProvider
P:System.DateTimeOffset.Now;Inject TimeProvider
P:System.DateTimeOffset.UtcNow;Inject TimeProvider
```

**Found in the lab: NU1507.** With CPM and two package sources, CI with warnings-as-errors failed on `NU1507`. Add `<packageSourceMapping>` to `nuget.config`, or use a single source.

**Verified `.editorconfig` additions.** Start from `dotnet new editorconfig`, then add the following. Note that the template output has a bug: `dotnet_naming_symbols.type_parameters.applicable_kinds = namespace`.

```ini
[*.cs]
csharp_style_namespace_declarations = file_scoped:warning
csharp_using_directive_placement = outside_namespace:warning
csharp_style_var_for_built_in_types = true:warning
csharp_style_var_when_type_is_apparent = true:warning
csharp_style_var_elsewhere = true:warning
csharp_prefer_braces = true:warning
dotnet_style_require_accessibility_modifiers = for_non_interface_members:warning
dotnet_style_prefer_collection_expression = when_types_loosely_match:warning
dotnet_diagnostic.IDE0005.severity = warning
dotnet_diagnostic.IDE0055.severity = warning
dotnet_diagnostic.IDE1006.severity = warning
dotnet_diagnostic.CA1510.severity = warning
dotnet_diagnostic.CA2016.severity = warning
dotnet_diagnostic.CA2254.severity = warning
dotnet_diagnostic.VSTHRD200.severity = none
# blank lines
dotnet_style_allow_multiple_blank_lines_experimental = false
dotnet_style_allow_statement_immediately_after_block_experimental = false
csharp_style_allow_blank_lines_between_consecutive_braces_experimental = false
dotnet_diagnostic.IDE2000.severity = warning
dotnet_diagnostic.IDE2002.severity = warning
dotnet_diagnostic.IDE2003.severity = warning
roslynator_blank_line_between_single_line_declarations_of_same_kind = true
dotnet_diagnostic.RCS0010.severity = warning
dotnet_diagnostic.RCS0012.severity = warning
# naming: Async suffix, PascalCase consts, _field, s_static (full rules are in the lab file)
dotnet_naming_style.async_suffix.capitalization = pascal_case
dotnet_naming_style.async_suffix.required_suffix = Async
dotnet_naming_symbols.async_methods.applicable_kinds = method, local_function
dotnet_naming_symbols.async_methods.applicable_accessibilities = *
dotnet_naming_symbols.async_methods.required_modifiers = async
dotnet_naming_rule.async_methods.symbols = async_methods
dotnet_naming_rule.async_methods.style = async_suffix
dotnet_naming_rule.async_methods.severity = warning
[tests/**.cs]
dotnet_naming_rule.async_methods.severity = none
```

The lab build flagged a deliberately bad file with IDE0005, IDE1006 (×5), CA1510, IDE2003, IDE0007, RS0030, IDE0028, CA2016, CA2254, IDE0011, VSTHRD103, VSTHRD100, IDE0040, IDE0161, CA1852 and RCS0012.

`dotnet format` then fixed these automatically:

- the namespace, the throw helper, `var`, braces and the CT forwarding;
- `.Result` to `await`, the blank lines, and the `async void`'s accessibility.

It left these for a human: naming, the banned API, and the log template.

**Repos with existing violations** (`null!`, `DateTime.UtcNow`): bring MA0191 and RS0030 in as `warning` (not error), fix them gradually, then raise them to error. The same staging applies to `TreatWarningsAsErrors`: turn it on in CI after a clean-up PR.

**Other settings.**

- `global.json`: `{"sdk":{"version":"10.0.300","rollForward":"latestFeature"},"test":{"runner":"Microsoft.Testing.Platform"}}`.
- Lock files: commit `packages.lock.json` for apps, not for shared libraries (NuGet docs). With `global.json`, rollForward and pruning, implicit-package churn can break locked mode; the NuGet docs suggest pinning the SDK.
- Pre-commit: a plain git hook or Husky.Net 0.9.1 that runs `dotnet format --verify-no-changes` (only `whitespace` for speed, since the full check builds). Keep it fast; CI does the full check.
- CI order:
  1. `dotnet restore --locked-mode` (NuGet audit runs here)
  2. `dotnet format --verify-no-changes`
  3. `dotnet build -c Release` with `CI=true` (warnings as errors)
  4. `dotnet test` on MTP with `--coverage`
  5. publish

**Prose in the existing skill that tools make unnecessary:**

- File-scoped namespaces (IDE0161).
- `is null` (IDE0041, and RCS1248 not verified).
- Collection expressions (IDE0028/IDE0300–IDE0305).
- `var` (IDE0007).
- `Async` suffix (IDE1006).
- `ThrowIfNull` (CA1510/CA1511).
- Message templates (CA2254).
- Never `null!` (MA0191).
- `TimeProvider` (RS0030; keep one line saying why).
- `CancellationToken` forwarding (CA2016; keep "accept a token").
- `.Result`/`.Wait()` (VSTHRD002/103).
- "One blank line between members" with its BAD/GOOD example (RCS0010/0012).
- In the statement-block bullets: the blank line after `if`/loops (IDE2003), "no blank line before `}`" (IDE2002), and the blank before `return` and before blocks (ReSharper, if adopted). Keep the grouping idea and one example.
- Member order, if StyleCop ordering is adopted.
- "Follow `.editorconfig`, analyzers …" becomes redundant once they are enforced.

---

## 7. Existing agent skills for .NET

| Skill set | Repo | Licence | Activity | Covers | Quality and fit |
|---|---|---|---|---|---|
| **.NET Agent Skills (official)** | `dotnet/skills`; marketplace `dotnet-agent-skills` | MIT | 6.6k stars; last commit 2026-12-15; 99 SKILL.md files in about 17 plugins | `dotnet` (csharp-expert router, csharp-refactoring, msbuild, breaking-changes, setup-local-sdk), `dotnet-aspnetcore` (dotnet-webapi), `dotnet-data` (EF query optimisation), `dotnet-test` (authoring, review, runner, testability), `dotnet-test-migration` (xUnit v2→v3, VSTest→MTP), `dotnet-upgrade` (10→11, nullable migration), `dotnet-nuget` (convert-to-cpm), `dotnet-msbuild`, `dotnet-diag`, `dotnet11`, Blazor, MAUI, WinForms | Owner-written, with an evals dashboard. Workflow skills, **not a style guide** (dotnet-webapi says "DO NOT USE FOR general C# coding style"). Some opinions clash with the user: sealed-record DTOs, an interface for every service, a `Middleware/` folder. **Install:** `/plugin marketplace add dotnet/skills`, then `dotnet`, `dotnet-test`, `dotnet-test-migration`, `dotnet-upgrade`, `dotnet-nuget`; `dotnet-aspnetcore` with care. |
| Aaronontheweb/dotnet-skills | GitHub | MIT | 1.3k stars; no releases | Akka.NET-heavy; coding standards, EF, Testcontainers, package management, Aspire | Community, one author's opinions. Optional for Testcontainers and packages. |
| richlander/dotnet-skills, dotnet-artisan, managedcode/dotnet-skills | GitHub | various | small | mixed | Not evaluated in depth; skip. |

**Implication.** Installing dotnet/skills covers workflows: tests, migrations, upgrades, CPM, MSBuild, EF and the web API shape. A small conventions skill is still needed for the conventions and the tooling baseline. That skill can shrink a lot once the analyzers above enforce the mechanical rules.

---

## 8. Common LLM mistakes from old training data

1. `Startup.cs` with `ConfigureServices`/`Configure` instead of `WebApplication.CreateBuilder` and top-level statements.
2. Targeting `net6.0`/`net8.0` (out of support) and `.sln` instead of `.slnx`.
3. `AddEndpointsApiExplorer()` plus `AddSwaggerGen()` (Swashbuckle) instead of `AddOpenApi()`.
4. `Microsoft.Extensions.Http.Polly` / `AddTransientHttpErrorPolicy` instead of `AddStandardResilienceHandler()`.
5. `new HttpClient()` per call.
6. `if (x == null) throw new ArgumentNullException(nameof(x));` instead of `ArgumentNullException.ThrowIfNull(x)`.
7. Block-scoped namespaces, `new List<T>()`/`Array.Empty<T>()` instead of `[]`, `public string Name { get; set; } = null!;` instead of `required`.
8. `DateTime.Now`/`UtcNow` instead of `TimeProvider`; `DateTime` in API contracts.
9. `.Result`, `.Wait()`, `Task.Run` over blocking I/O, `async void`, not forwarding `CancellationToken`.
10. `_logger.LogInformation($"...")`; no `[LoggerMessage]`.
11. `IMemoryCache` plus `IDistributedCache` glue instead of `HybridCache`.
12. Injecting `IConfiguration` into services; no `ValidateOnStart`.
13. `services.BuildServiceProvider()` during registration; scoped services captured in singletons.
14. `FluentValidation.AspNetCore` auto-validation (deprecated); no `AddValidation()`.
15. Adding MediatR, AutoMapper or FluentAssertions by default, with no awareness of their licences.
16. xUnit v2 (`xunit`) with `Microsoft.NET.Test.Sdk` instead of `xunit.v3` on MTP; `IAsyncLifetime` with `Task` instead of `ValueTask`.
17. `OpenTelemetry.Instrumentation.AspNetCore` on .NET 11, where the tracing is native.
18. `Newtonsoft.Json` by default; `System.Data.SqlClient`.
19. Tracking EF queries for reads, `Include` chains that cause cartesian explosion, records as EF entities.
20. Ignoring C# 14 extension blocks and the `field` keyword, and C# 15 unions on net11.
21. `ConfigureAwait(false)` sprinkled through app code, or missing from library code.
22. `catch (Exception ex) { _logger.LogError(ex, ...); throw; }` at every layer (logs the same error many times).
23. `Results.Ok(...)` instead of `TypedResults` with `Results<...>` return types.

---

## 9. Not verified or blocked

- The .NET 11 SDK download was blocked by auto mode, so every snippet ran on SDK 10.0.300. Microsoft says `AnalysisLevel=latest` behaves differently (correctly) on the 11 SDK.
- No Andrew Lock, Milan Jovanović, Steve Smith or Stephen Toub article was fetched directly (searches didn't surface them). Fowler's AsyncGuidance and Bogard's licence post were fetched.
- Not confirmed on official pages: MassTransit v9 pricing and the end date of v8 patches; the AutoMapper CVE id; whether ImageSharp 3.x needs a licence key.
- Not confirmed: the `System.Data.SqlClient` deprecation flag on NuGet (the search API showed none); the Roslynator RCS1248 option; SA1516's handling of fields; HotChocolate DataLoader guidance (the page didn't load).
- Moq: the 2026 status is unclear beyond 4.21.0 being the latest.

