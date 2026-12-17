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
│   ├── <Product>.AI/                          # module (see below)
│   ├── <Product>.Gateways.<Name>/             # module: an external API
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

Group the `.slnx` in folders (`/Apps/`, `/Modules/`, `/Core/`, `/Tests/`). `Domain`, `Application` and `Infrastructure` are the names of the most used Clean Architecture template (jasontaylordev); Microsoft's guide says `ApplicationCore` and `Infrastructure`, the ardalis template `Core`, `UseCases` and `Infrastructure`. `DataSources`, `Persistence` or `Data` name only part of what Infrastructure holds.

## What goes where

| Project | Holds | Never holds |
|---|---|---|
| Domain | Models (classes with a parameterless constructor and setters, rules that depend only on the model), criterias, enums. | Persistence packages and attributes, framework packages, transport types, I/O. |
| Application | Per feature: the repository interface of the feature's model, one service with the business rules, service types (`*Data`, `*Result`), their conversions. `Contracts/` for interfaces of no feature. `AddApplication()`. | Validation of input shape, HTTP/GraphQL/queue types, `*Request`/`*Response`/`*Input`/`*Payload`, persistence packages, a module. |
| Infrastructure | Repositories over the persistence package, mappings, `AddInfrastructure(configuration)`, which calls `AddApplication()`. | Business rules. |
| Module (`AI`, `Gateways.X`, `Notifications`) | Its own ports (`Contracts/`), DTOs (`DataTypes/`), implementations, options, `AddX()`. | References to Application, Infrastructure or another module. |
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
       └──> Modules (only those the host uses) ──> Domain
```

- Domain references nothing of the solution and no persistence package.
- Application references Domain only; never a persistence package, a host or a module.
- Infrastructure references Application and Domain.
- A module references Domain only, never another module, Application or Infrastructure.
- Hosts reference Infrastructure, Application and the modules they use; nothing references a host (tests excepted).
- When a service needs what a module does, Application declares the port and the host binds it to the module with a small adapter.

## Deliberate deviations from canonical Clean Architecture

1. One service per feature with several methods instead of one class per use case. Split a service by feature when it grows.
2. Shape validation in the host, on its own contract; Application trusts its input. A Worker is responsible for passing valid data.
3. `AddInfrastructure()` calls `AddApplication()`, so a host composes with one line plus its modules.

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

## Migrate an existing repo (only when the user asks)

Each step is its own PR. After each: `dotnet build`, `dotnet format --verify-no-changes` and `dotnet test` pass, and behaviour is unchanged.

1. **Tooling.** Sync `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig` and `BannedSymbols.txt` (skill `tooling-sync`), new rules as warnings. Drop `LangVersion=preview` and `NoWarn` of NU190x. Build, record the warning count.
2. **Architecture tests, red rules skipped.** Add `<Product>.ArchitectureTests` with the rules that already hold; the others are `Skip`-ed with a note. It documents where the repo stands.
3. **Domain.** Create `<Product>.Domain` with `Models/`, `Criterias/` and `Enums/`; move the persisted models there from wherever they live, move their persistence attributes to mappings in Infrastructure, and keep namespaces stable with type forwarding only if a package publishes them.
4. **Infrastructure.** Rename the data project (`DataSources`, `Persistence`, `Data`) to `<Product>.Infrastructure`: repositories in `Repositories/`, mappings in `Mappings/`, `AddInfrastructure(configuration)`.
5. **Application, one feature at a time.** Create `<Product>.Application`; per feature move the repository interface next to its model's feature, turn the host's or `Services/` logic into one `<Feature>Service`, and add `*Data`/`*Result` types. The host's endpoint now converts its contract and calls the service. Each feature is a PR.
6. **Validation in the host.** For each moved feature, the endpoint calls the contract's FluentValidation validator and the service drops its shape checks; when the last feature moves, remove any auto-validation (SharpGrip, `FluentValidation.AspNetCore`).
7. **Modules.** For each module, remove references to other modules, Application and Infrastructure: move shared types to Domain or to the module's own `DataTypes/`, and expose one `AddX()`. Un-skip its architecture test.
8. **Contracts.** Convert DTOs to `sealed record` with `required` members, `DateTime.UtcNow` to `TimeProvider`, `null!` to real nullability, folder by folder, until RS0030 and MA0191 report nothing.
9. **Errors and OpenAPI.** One `IExceptionHandler` with `ProblemDetails`; built-in OpenAPI instead of Swashbuckle when the API is next touched.
10. **Warnings as errors.** Once the build has no warnings, enable `TreatWarningsAsErrors` in CI (the `ContinuousIntegrationBuild` group of `Directory.Build.props`) and raise RS0030 and MA0191 to `error` for the repo.

Stop after any step if the user wants; every intermediate state is consistent.
