# .NET architecture: hybrid Clean Architecture

**Recommended, not mandatory** (decision 4). A repo's own `AGENTS.md`, its conventions reference and its existing shape win. Existing code keeps its shape until the user asks for a migration plan; then follow "Migrate an existing repo" below.

## Target layout

```
<product>-services/
├── <Product>.slnx
├── Directory.Build.props, Directory.Packages.props, BannedSymbols.txt, .editorconfig   # tooling-sync templates
├── src/
│   ├── <Product>.Domain/
│   │   ├── Models/Order.cs                    # entity, persistence-ignorant; order.Cancel()
│   │   ├── Criterias/OrderCriteria.cs
│   │   └── Enums/OrderStatus.cs
│   ├── <Product>.Application/
│   │   ├── Orders/
│   │   │   ├── IOrderRepository.cs            # what the feature needs from storage
│   │   │   ├── IOrderEventPublisher.cs        # optional outbound messaging port
│   │   │   ├── OrderService.cs                # business rules, several methods
│   │   │   ├── CreateOrderData.cs             # service input, sealed record
│   │   │   ├── OrderResult.cs                 # service output, sealed record
│   │   │   └── OrderExtensions.cs             # Order -> OrderResult
│   │   ├── Common/IRepository.cs, BusinessException.cs   # optional generic base; stable error codes
│   │   ├── Contracts/ICurrentUser.cs          # only interfaces of no feature
│   │   └── ServiceCollectionExtensions.cs     # AddApplication(): the services
│   ├── <Product>.Persistence/
│   │   ├── Repositories/OrderRepository.cs    # : IOrderRepository, over the persistence package
│   │   ├── Mappings/OrderMapping.cs           # how Order is stored
│   │   └── ServiceCollectionExtensions.cs     # AddPersistence(configuration) -> AddApplication()
│   ├── <Product>.Messaging/                   # optional: wire contracts, senders/publishers and consumers/subscribers
│   ├── <Product>.AI/                          # module: stands alone (see below)
│   ├── <Product>.Gateways.<Provider>/         # gateway: implements a port of Application (see below)
│   ├── <Product>.WebAPI/
│   │   ├── Orders/
│   │   │   ├── CreateOrderRequest.cs, OrderResponse.cs   # the API contract
│   │   │   ├── CreateOrderRequestValidator.cs            # FluentValidation
│   │   │   ├── OrderEndpoints.cs                         # MapGroup("/orders")
│   │   │   └── OrderContractExtensions.cs                # ToData(), ToResponse()
│   │   ├── ExceptionHandling/BusinessExceptionHandler.cs # IExceptionHandler -> ProblemDetails
│   │   └── Program.cs
│   └── <Product>.Worker/                      # composition: selects consumers/subscribers and runs jobs
└── tests/
    ├── <Product>.Application.Tests/           # OrderServiceTests with Moq and FakeTimeProvider
    ├── <Product>.WebAPI.Tests/                # WebApplicationFactory integration tests
    └── <Product>.ArchitectureTests/           # the rules below as tests
```

Group the `.slnx` in solution folders (`/Apps/`, `/Core/`, `/Infrastructure/` for Persistence, Messaging and gateways, `/Modules/` for standalone modules, `/Tests/`) as useful. Microsoft and popular Clean Architecture templates use Infrastructure for data access and other external implementations. This standard deliberately uses the narrower Persistence project plus separate optional messaging, gateway and module projects; the dependency direction, not the project names, is the architectural principle.

## What goes where

| Project | Holds | Never holds |
|---|---|---|
| Domain | Models (classes with a parameterless constructor and setters, rules that depend only on the model), criterias, enums, optional domain events. | Persistence packages and attributes, framework packages, transport types, I/O. |
| Application | Per feature: the repository interface of the feature's model, the outbound ports its service needs (`IPaymentGateway`, `IOrderEventPublisher`) with their types, one service with the business rules, service types (`*Data`, `*Result`), their conversions. `Contracts/` for interfaces of no feature. `AddApplication()`. | Validation of input shape, HTTP/GraphQL/queue types, `*Request`/`*Response`/`*Input`/`*Payload`, persistence packages, a provider's SDK, a module or a gateway. |
| Persistence | Repositories over the persistence package, mappings, database setup/migrations, `AddPersistence(configuration)`, which calls `AddApplication()`. | Business rules, messaging adapters, external-provider gateways. |
| Messaging (optional) | Outbound port implementations, wire contracts, senders/publishers, consumers/subscribers, broker options and DI registration. Incoming adapters validate, map and delegate to Application. | Business rules, repositories, dependencies on Persistence, gateways, modules or hosts. |
| Module (`AI`, `Notifications`) | Its own ports (`Contracts/`), DTOs (`DataTypes/`), implementations, options, `AddX()`. | References to Application, Persistence, Messaging, a gateway or another module. |
| Gateway (`Gateways.<Provider>`) | The implementation of a port Application declares (`internal sealed`), the provider's options, SDK and API types, their conversions to the port's types, `Add<Provider>Gateway()`. | Business rules; references to Persistence, Messaging, a module, another gateway or a host. |
| Host (`WebAPI`, `Worker`) | HTTP/GraphQL transport contracts per feature, their FluentValidation validators, endpoints, jobs, selection of messaging adapters, contract conversions, `IExceptionHandler`, auth, OpenAPI, `Program.cs`. | Business rules, data access. |

An endpoint validates, converts, calls, converts:

```csharp
group.MapPost("/", async (CreateOrderRequest request, IValidator<CreateOrderRequest> validator, OrderService orders, CancellationToken cancellationToken) =>
{
    await validator.ValidateAndThrowAsync(request, cancellationToken);

    var result = await orders.CreateAsync(request.ToData(), cancellationToken);

    return TypedResults.Created($"/orders/{result.Id}", result.ToResponse());
});
```

The `IExceptionHandler` maps `ValidationException` to 400 and the business exception to 409 or 422 with its code in the `ProblemDetails`, and logs both.

Code only one host uses: a business rule goes to Application anyway; transport or orchestration stays in that host; a heavy integration becomes a module only that host adds.

## Allowed references

```
WebAPI, Worker ──> Persistence ──> Application ──> Domain
       ├──> Application
       ├──> Messaging (only when needed) ──> Application
       ├──> Gateways (only those the host uses) ──> Application
       └──> Modules (only those the host uses) ──> Domain
```

- Domain references nothing of the solution and no persistence package.
- Application references Domain only; never a persistence or broker package, a host, a module, Messaging or a gateway.
- Persistence references Application and Domain; never Messaging, modules, gateways or hosts.
- Messaging references Application and Domain; never Persistence, modules, gateways or hosts.
- A gateway references Application and Domain, never Persistence, Messaging, a module, another gateway or a host.
- A module references Domain only, never Application, Persistence, Messaging, a gateway or another module.
- Hosts reference Persistence, Application and only the Messaging, modules and gateways they use; nothing references a host (tests excepted).
- A service that needs an external provider declares the port in its feature and a gateway implements it: the interface in the core, the implementation outside, as in Microsoft's guide and the Clean Architecture templates. A module serves the hosts only; when a service comes to need it, it becomes a gateway.

## Deliberate deviations from canonical Clean Architecture

1. One service per feature with several methods instead of one class per use case. Split a service by feature when it grows.
2. Shape validation at the transport boundary; Application trusts its input. Incoming messaging adapters validate their own contract and pass valid data.
3. `AddPersistence()` calls `AddApplication()`, so a host composes with one line plus the adapters and modules it needs.
4. A data-only Persistence project instead of a catch-all Infrastructure project; separate gateways and optional Messaging so hosts compose only the adapters they use.

`ArchitectureTests.cs` in `tooling-sync/templates/dotnet/` turns the references, and the rule that transport types stay out of the core, into tests.

## A plug-and-play module

Example: an AI-agents module. Everything the rest of the solution sees is the ports, the DTOs and `AddX()`.

```
src/<Product>.AI/
├── <Product>.AI.csproj           # references <Product>.Domain only, plus its SDK packages
├── AiOptions.cs
├── Contracts/IPhotoMatchAgent.cs
├── DataTypes/PhotoMatchInput.cs, PhotoMatchOutput.cs
├── Agents/PhotoMatchAgent.cs     # internal sealed
├── Prompts/
└── ServiceCollectionExtensions.cs
```

```csharp
namespace Product.AI.Contracts;

public interface IPhotoMatchAgent
{
    /// <summary>
    /// Describes the member's photos in a few words fit for a product search; null when the provider gave no usable answer.
    /// </summary>
    Task<PhotoMatchOutput?> DescribeAsync(PhotoMatchInput input, CancellationToken cancellationToken);
}
```

```csharp
namespace Product.AI.DataTypes;

public sealed record PhotoMatchInput
{
    public required IReadOnlyList<Uri> MemberImages { get; init; }
}
```

```csharp
using Microsoft.Extensions.DependencyInjection;
using Product.AI.Agents;
using Product.AI.Contracts;

namespace Product.AI;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the AI agents and validates their options at start.
    /// </summary>
    public static IServiceCollection AddProductAI(this IServiceCollection services)
    {
        services.AddOptionsWithValidateOnStart<AiOptions>()
            .BindConfiguration(AiOptions.SectionName)
            .ValidateDataAnnotations();

        services.AddHttpClient<IPhotoMatchAgent, PhotoMatchAgent>()
            .AddStandardResilienceHandler();

        return services;
    }
}
```

The host composes it with one line: `builder.Services.AddProductAI();`. Removing the module is removing that line and the project reference; nothing else breaks. Concrete agents stay `internal sealed`; tests reach them with `InternalsVisibleTo`.

## Gateways: several providers behind one port

Example: payments through two providers, `Alpha` and `Beta`, chosen per payment. The port lives in the feature that needs it; each provider is one gateway; the service never sees a provider's types.

```
<product>-services/
├── src/
│   ├── <Product>.Domain/
│   │   ├── Models/Payment.cs                        # Amount, Currency, Provider, Status, ExternalId; payment.MarkCaptured()
│   │   └── Enums/PaymentProvider.cs, PaymentStatus.cs
│   ├── <Product>.Application/
│   │   ├── Payments/
│   │   │   ├── IPaymentGateway.cs                   # the port: what the feature needs from any provider
│   │   │   ├── GatewayChargeData.cs                 # port input, sealed record
│   │   │   ├── GatewayChargeResult.cs               # port output, sealed record
│   │   │   ├── IPaymentRepository.cs
│   │   │   ├── PaymentService.cs                    # picks the gateway by provider; business rules
│   │   │   ├── CreatePaymentData.cs, PaymentResult.cs
│   │   │   └── PaymentExtensions.cs                 # data.ToChargeData(), payment.ToResult()
│   │   └── ServiceCollectionExtensions.cs           # AddApplication()
│   ├── <Product>.Persistence/
│   │   ├── Repositories/PaymentRepository.cs        # : IPaymentRepository
│   │   └── Mappings/PaymentMapping.cs
│   ├── <Product>.Gateways.Alpha/
│   │   ├── <Product>.Gateways.Alpha.csproj          # references Application, plus the provider's SDK if any
│   │   ├── AlphaOptions.cs                          # section "Gateways:Alpha"; keys come from secrets
│   │   ├── AlphaPaymentGateway.cs                   # internal sealed : IPaymentGateway
│   │   ├── AlphaConversions.cs                      # port types <-> the provider's API types
│   │   └── ServiceCollectionExtensions.cs           # AddAlphaGateway()
│   ├── <Product>.Gateways.Beta/                     # the same shape
│   └── <Product>.WebAPI/
│       ├── Payments/
│       │   ├── CreatePaymentRequest.cs, PaymentResponse.cs
│       │   ├── CreatePaymentRequestValidator.cs     # Provider must be a value of the enum
│       │   ├── PaymentEndpoints.cs                  # MapGroup("/payments"); provider webhooks here too
│       │   └── PaymentContractExtensions.cs
│       └── Program.cs                               # AddPersistence(...), AddAlphaGateway(), AddBetaGateway()
└── tests/
    ├── <Product>.Application.Tests/Payments/PaymentServiceTests.cs     # Moq of IPaymentGateway
    ├── <Product>.Gateways.Alpha.Tests/AlphaPaymentGatewayTests.cs      # InternalsVisibleTo, fake HttpMessageHandler
    ├── <Product>.Gateways.Beta.Tests/BetaPaymentGatewayTests.cs
    └── <Product>.ArchitectureTests/                 # list each gateway in GatewayNames
```

```csharp
namespace Product.Application.Payments;

public interface IPaymentGateway
{
    /// <summary>
    /// The provider this gateway talks to; the service picks the gateway by it.
    /// </summary>
    PaymentProvider Provider { get; }

    /// <summary>
    /// Charges the amount and returns the provider's reference; throws when the provider refuses the charge.
    /// </summary>
    Task<GatewayChargeResult> ChargeAsync(GatewayChargeData data, CancellationToken cancellationToken);
}
```

```csharp
public sealed class PaymentService(IPaymentRepository payments, IEnumerable<IPaymentGateway> gateways)
{
    private readonly IPaymentRepository _payments = payments;

    private readonly IEnumerable<IPaymentGateway> _gateways = gateways;

    public async Task<PaymentResult> CreateAsync(CreatePaymentData data, CancellationToken cancellationToken)
    {
        var gateway = _gateways.FirstOrDefault(g => g.Provider == data.Provider)
            ?? throw new BusinessException("payments.provider-unavailable");

        var charge = await gateway.ChargeAsync(data.ToChargeData(), cancellationToken);

        var payment = new Payment { Amount = data.Amount, Currency = data.Currency, Provider = data.Provider };
        payment.MarkCaptured(charge.ExternalId);

        await _payments.CreateAsync(payment, cancellationToken);

        return payment.ToResult();
    }
}
```

```csharp
public static IServiceCollection AddAlphaGateway(this IServiceCollection services)
{
    services.AddOptionsWithValidateOnStart<AlphaOptions>()
        .BindConfiguration(AlphaOptions.SectionName)
        .ValidateDataAnnotations();

    // Typed client on the concrete type: AddHttpClient<IPaymentGateway, ...> names the client after
    // the interface, so every gateway would share one HttpClient configuration.
    services.AddHttpClient<AlphaPaymentGateway>()
        .AddStandardResilienceHandler();
    services.AddTransient<IPaymentGateway>(sp => sp.GetRequiredService<AlphaPaymentGateway>());

    return services;
}
```

- The host composes with `builder.Services.AddPersistence(builder.Configuration).AddAlphaGateway().AddBetaGateway();`. Removing a provider is removing its line and project reference; the service then answers `payments.provider-unavailable` for it.
- One provider active per environment: the host registers one gateway and the service takes `IPaymentGateway`; no `Provider` property is needed.
- `IEnumerable<IPaymentGateway>` with a `Provider` property, not keyed services: picking a key at run time needs `IServiceProvider` in the service, a service locator.
- A provider's SDK and API types never leave its gateway; the port's types are Application's.

## Messaging: outbound ports and incoming adapters

Keep messaging optional and transport-agnostic at the core. An Application service that sends a command or publishes an event declares the port it needs (for example `Orders/IOrderEventPublisher.cs`); Messaging implements it. Application does not declare consumers simply because a broker exists.

### Commands and events

| | Command | Event |
|---|---|---|
| Means | A request to one owner to do something | A fact that already happened |
| Name | Imperative, `*Command`: `CancelOrderCommand` | Past tense, `*Event`: `OrderCreatedEvent` |
| Delivery | Point-to-point: a queue, each message handled once (several workers may compete for it) | Publish/subscribe: a topic, a copy for every subscription; the sender does not know the subscribers |
| Outbound port | `ICommandSender` / `IOrderCommandSender`, `SendAsync` | `IEventPublisher` / `IOrderEventPublisher`, `PublishAsync` |
| Incoming adapter | `Consumers/` | `Subscribers/` |
| Wire contract | `Contracts/Commands/` | `Contracts/Events/` |

Never publish a command to a topic or send an event to one queue: the name and the channel must agree. Microsoft's guide ties single-receiver, point-to-point messaging to commands and publish/subscribe to events; Service Bus maps them to queues and topics.

### One publisher or several

The repo picks, as it picks a generic `IRepository<T>`; the same choice applies to command senders.

| Shape | Port | When |
|---|---|---|
| One | `Common/IEventPublisher` with `PublishAsync<TEvent>(TEvent, CancellationToken)` | Few events, one broker, the same handling for all. The event types are Application's (`Orders/OrderCreatedEvent.cs`); Messaging maps them to wire contracts or sends them as they are. |
| Per domain or feature | `Orders/IOrderEventPublisher`, a method per event | Events with their own topic or routing, or when the port should list what a feature publishes. |
| Per scope | e.g. `IIntegrationEventPublisher` and `INotificationPublisher` | Destinations with different guarantees (through an outbox or best effort) or different brokers. |

Keep one shape per repo unless a scope needs another.

```
src/
├── <Product>.Application/Orders/IOrderEventPublisher.cs
├── <Product>.Domain/Events/OrderCreated.cs      # only if a real domain event is needed
├── <Product>.Messaging/
│   ├── Contracts/Commands/CancelOrderCommand.cs
│   ├── Contracts/Events/OrderCreatedEvent.cs
│   ├── Publishers/OrderEventPublisher.cs       # : IOrderEventPublisher, to a topic
│   ├── Consumers/CancelOrderConsumer.cs        # from a queue; validate/map -> OrderService
│   ├── MessagingOptions.cs
│   └── ServiceCollectionExtensions.cs         # selective AddX() methods
├── <Product>.WebAPI/Program.cs
└── <Product>.Worker/Program.cs
```

Name adapters `Senders/` and `Publishers/` (outbound), `Consumers/` and `Subscribers/` (incoming); create only the folders used. Wire contracts (including message identifiers and versions where necessary), routing, serialization, broker connections, retries and registration belong in Messaging. An incoming adapter validates and maps its message to Application's service types, calls the service and handles the transport outcome (acknowledgement, rejection or retry); it does not implement business rules. Domain events represent business facts independent of delivery; Application can react to them and arrange integration publication. Do not equate domain events with integration messages, require domain events for every publish, or put broker types in Domain. Extract shared integration contracts to a separate package only when independently versioned or distributed consumers need them.

Each host is its own composition root. For example, an API can call `AddOrderPublisher()` without starting consumers. A worker can call `AddOrderPublisher()` if its services need that port, plus `AddCancelOrderConsumer()`; a different worker can select only the consumers/subscribers it needs. Keep registration of outbound adapters separate from inbound endpoints; register/start the selected endpoints using the hosting integration of the chosen library. Do not scan and start every consumer in every process by default.

Publish notifications only for committed changes. If a database write and publish must be reliable together, persist the outbox entry atomically with the write, then deliver it asynchronously; Persistence owns the stored data, Messaging owns transport delivery, with the host composing both via Application ports. Design for idempotent consumption when delivery may repeat; do not assume exactly-once processing. Pick a broker/framework only when the application requires it.

## Migrate an existing repo (only when the user asks)

Each step is its own PR. After each: `dotnet build`, `dotnet format --verify-no-changes` and `dotnet test` pass, and behaviour is unchanged.

1. **Tooling.** Sync `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig` and `BannedSymbols.txt` (skill `tooling-sync`), new rules as warnings. Drop `LangVersion=preview` and `NoWarn` of NU190x. Build, record the warning count.
2. **Architecture tests, red rules skipped.** Add `<Product>.ArchitectureTests` with the rules that already hold; the others are `Skip`-ed with a note. It documents where the repo stands.
3. **Domain.** Create `<Product>.Domain` with `Models/`, `Criterias/` and `Enums/`; move the persisted models there from wherever they live, move their persistence attributes to mappings in Persistence, and keep namespaces stable with type forwarding only if a package publishes them.
4. **Persistence.** Rename a data project (`DataSources`, `Data` or the data portion of `Infrastructure`) to `<Product>.Persistence` when migrating; keep other adapters outside Persistence. Put repositories in `Repositories/`, mappings in `Mappings/`, `AddPersistence(configuration)`.
5. **Application, one feature at a time.** Create `<Product>.Application`; per feature move the repository interface next to its model's feature, turn the host's or `Services/` logic into one `<Feature>Service`, and add `*Data`/`*Result` types. The host's endpoint now converts its contract and calls the service. Each feature is a PR.
6. **Validation in the host.** For each moved feature, the endpoint calls the contract's FluentValidation validator and the service drops its shape checks; when the last feature moves, remove any auto-validation (SharpGrip, `FluentValidation.AspNetCore`).
7. **Modules and gateways.** For each module, remove references to other modules, gateways, Messaging, Application and Persistence: move shared types to Domain or to the module's own `DataTypes/`, and expose one `AddX()`. For each project that wraps an external provider a service uses, move its interface to that service's feature in Application, implement it in the gateway, delete any adapter in the host, and remove references to Persistence, Messaging, modules and other gateways. Un-skip their architecture tests.
8. **Messaging, if used.** Move outbound ports to Application features, broker-specific contracts and adapters to `<Product>.Messaging`, and inbound validation and mapping to the adapters. Each host opts into its required registrations; preserve queues, routing, wire compatibility and delivery semantics. Un-skip messaging reference rules after the move.
9. **Contracts.** Convert DTOs to `sealed record` with `required` members, `DateTime.UtcNow` to `TimeProvider`, `null!` to real nullability, folder by folder, until RS0030 and MA0191 report nothing.
10. **Errors and OpenAPI.** One `IExceptionHandler` with `ProblemDetails`; built-in OpenAPI instead of Swashbuckle when the API is next touched.
11. **Warnings as errors.** Once the build has no warnings, enable `TreatWarningsAsErrors` in CI (the `ContinuousIntegrationBuild` group of `Directory.Build.props`) and raise RS0030 and MA0191 to `error` for the repo.

Stop after any step if the user wants; every intermediate state is consistent.
