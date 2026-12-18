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
│   │   │   ├── OrderService.cs                # business rules, several methods
│   │   │   ├── CreateOrderData.cs             # service input, sealed record
│   │   │   ├── OrderResult.cs                 # service output, sealed record
│   │   │   └── OrderExtensions.cs             # Order -> OrderResult
│   │   ├── Common/IRepository.cs, BusinessException.cs   # optional generic base; stable error codes
│   │   ├── Contracts/ICurrentUser.cs          # only interfaces of no feature
│   │   └── ServiceCollectionExtensions.cs     # AddApplication(): the services
│   ├── <Product>.Infrastructure/
│   │   ├── Repositories/OrderRepository.cs    # : IOrderRepository, over the persistence package
│   │   ├── Mappings/OrderMapping.cs           # how Order is stored
│   │   └── ServiceCollectionExtensions.cs     # AddInfrastructure(configuration) -> AddApplication()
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
│   └── <Product>.Worker/                      # consumers and jobs; builds service types from messages
└── tests/
    ├── <Product>.Application.Tests/           # OrderServiceTests with Moq and FakeTimeProvider
    ├── <Product>.WebAPI.Tests/                # WebApplicationFactory integration tests
    └── <Product>.ArchitectureTests/           # the rules below as tests
```

Group the `.slnx` in folders (`/Apps/`, `/Modules/` with the modules and gateways, `/Core/`, `/Tests/`). `Domain`, `Application` and `Infrastructure` are the names of the most used Clean Architecture template (jasontaylordev); Microsoft's guide says `ApplicationCore` and `Infrastructure`, the ardalis template `Core`, `UseCases` and `Infrastructure`. `DataSources`, `Persistence` or `Data` name only part of what Infrastructure holds.

## What goes where

| Project | Holds | Never holds |
|---|---|---|
| Domain | Models (classes with a parameterless constructor and setters, rules that depend only on the model), criterias, enums. | Persistence packages and attributes, framework packages, transport types, I/O. |
| Application | Per feature: the repository interface of the feature's model, the ports its service needs from external providers (`IPaymentGateway`) with their types, one service with the business rules, service types (`*Data`, `*Result`), their conversions. `Contracts/` for interfaces of no feature. `AddApplication()`. | Validation of input shape, HTTP/GraphQL/queue types, `*Request`/`*Response`/`*Input`/`*Payload`, persistence packages, a provider's SDK, a module or a gateway. |
| Infrastructure | Repositories over the persistence package, mappings, `AddInfrastructure(configuration)`, which calls `AddApplication()`. | Business rules. |
| Module (`AI`, `Notifications`) | Its own ports (`Contracts/`), DTOs (`DataTypes/`), implementations, options, `AddX()`. | References to Application, Infrastructure, a gateway or another module. |
| Gateway (`Gateways.<Provider>`) | The implementation of a port Application declares (`internal sealed`), the provider's options, SDK and API types, their conversions to the port's types, `Add<Provider>Gateway()`. | Business rules; references to Infrastructure, a module, another gateway or a host. |
| Host (`WebAPI`, `Worker`) | The transport contract per feature, its FluentValidation validators, endpoints or consumers, contract conversions, `IExceptionHandler`, auth, OpenAPI, `Program.cs`. | Business rules, data access. |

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
WebAPI, Worker ──> Infrastructure ──> Application ──> Domain
       ├──> Application
       ├──> Gateways (only those the host uses) ──> Application
       └──> Modules (only those the host uses) ──> Domain
```

- Domain references nothing of the solution and no persistence package.
- Application references Domain only; never a persistence package, a host, a module or a gateway.
- Infrastructure references Application and Domain.
- A gateway references Application and Domain, never Infrastructure, a module, another gateway or a host.
- A module references Domain only, never Application, Infrastructure, a gateway or another module.
- Hosts reference Infrastructure, Application and the modules and gateways they use; nothing references a host (tests excepted).
- A service that needs an external provider declares the port in its feature and a gateway implements it: the interface in the core, the implementation outside, as in Microsoft's guide and the Clean Architecture templates. A module serves the hosts only; when a service comes to need it, it becomes a gateway.

## Deliberate deviations from canonical Clean Architecture

1. One service per feature with several methods instead of one class per use case. Split a service by feature when it grows.
2. Shape validation in the host, on its own contract; Application trusts its input. A Worker is responsible for passing valid data.
3. `AddInfrastructure()` calls `AddApplication()`, so a host composes with one line plus its modules.
4. External providers in their own gateway projects instead of folders in Infrastructure, so each host adds only the providers it uses. When every host uses them, `Infrastructure/Payments/AlphaPaymentGateway.cs` is the canonical place and is fine too.

`ArchitectureTests.cs` in `tooling-sync/templates/dotnet/` turns the references, and the rule that transport types live only in hosts, into tests.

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
│   ├── <Product>.Infrastructure/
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
│       └── Program.cs                               # AddInfrastructure(...), AddAlphaGateway(), AddBetaGateway()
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

- The host composes with `builder.Services.AddInfrastructure(builder.Configuration).AddAlphaGateway().AddBetaGateway();`. Removing a provider is removing its line and project reference; the service then answers `payments.provider-unavailable` for it.
- One provider active per environment: the host registers one gateway and the service takes `IPaymentGateway`; no `Provider` property is needed.
- `IEnumerable<IPaymentGateway>` with a `Provider` property, not keyed services: picking a key at run time needs `IServiceProvider` in the service, a service locator.
- A provider's SDK and API types never leave its gateway; the port's types are Application's.

## Migrate an existing repo (only when the user asks)

Each step is its own PR. After each: `dotnet build`, `dotnet format --verify-no-changes` and `dotnet test` pass, and behaviour is unchanged.

1. **Tooling.** Sync `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig` and `BannedSymbols.txt` (skill `tooling-sync`), new rules as warnings. Drop `LangVersion=preview` and `NoWarn` of NU190x. Build, record the warning count.
2. **Architecture tests, red rules skipped.** Add `<Product>.ArchitectureTests` with the rules that already hold; the others are `Skip`-ed with a note. It documents where the repo stands.
3. **Domain.** Create `<Product>.Domain` with `Models/`, `Criterias/` and `Enums/`; move the persisted models there from wherever they live, move their persistence attributes to mappings in Infrastructure, and keep namespaces stable with type forwarding only if a package publishes them.
4. **Infrastructure.** Rename the data project (`DataSources`, `Persistence`, `Data`) to `<Product>.Infrastructure`: repositories in `Repositories/`, mappings in `Mappings/`, `AddInfrastructure(configuration)`.
5. **Application, one feature at a time.** Create `<Product>.Application`; per feature move the repository interface next to its model's feature, turn the host's or `Services/` logic into one `<Feature>Service`, and add `*Data`/`*Result` types. The host's endpoint now converts its contract and calls the service. Each feature is a PR.
6. **Validation in the host.** For each moved feature, the endpoint calls the contract's FluentValidation validator and the service drops its shape checks; when the last feature moves, remove any auto-validation (SharpGrip, `FluentValidation.AspNetCore`).
7. **Modules and gateways.** For each module, remove references to other modules, gateways, Application and Infrastructure: move shared types to Domain or to the module's own `DataTypes/`, and expose one `AddX()`. For each project that wraps an external provider a service uses, move its interface to that service's feature in Application, implement it in the gateway, delete any adapter in the host, and remove references to Infrastructure, modules and other gateways. Un-skip their architecture tests.
8. **Contracts.** Convert DTOs to `sealed record` with `required` members, `DateTime.UtcNow` to `TimeProvider`, `null!` to real nullability, folder by folder, until RS0030 and MA0191 report nothing.
9. **Errors and OpenAPI.** One `IExceptionHandler` with `ProblemDetails`; built-in OpenAPI instead of Swashbuckle when the API is next touched.
10. **Warnings as errors.** Once the build has no warnings, enable `TreatWarningsAsErrors` in CI (the `ContinuousIntegrationBuild` group of `Directory.Build.props`) and raise RS0030 and MA0191 to `error` for the repo.

Stop after any step if the user wants; every intermediate state is consistent.
