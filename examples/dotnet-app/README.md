# .NET app example

An orders and payments API in the hybrid Clean Architecture of the `dotnet` skill. It is small, but every rule the analyzers cannot enforce is in it. Orders are kept in memory, so it needs no database. The payment provider is a placeholder behind a gateway. Messaging uses an in-memory demonstration queue, not a distributed broker: the API registers the event publisher only, and the integration test composes the cancel-order consumer separately. No production delivery, retry or outbox guarantees are implied.

Run it with the templates using `.github/scripts/test-dotnet.sh`. It builds with no warnings, checks `dotnet format`, runs every test, then checks the violations in `tests/dotnet/violations/`.

## Rules → files

| Rule (skill section) | Where |
|---|---|
| Domain: persistence-ignorant models with a rule on the model (`order.Cancel()`), `Criterias/`, `Enums/` (Architecture) | `src/Shop.Domain/Models/Order.cs`, `src/Shop.Domain/Criterias/OrderCriteria.cs`, `src/Shop.Domain/Enums/OrderStatus.cs` |
| Application by feature: the repository interface, one service with several methods, `sealed record` service types, `<Type>Extensions` in the feature (Architecture, Style) | `src/Shop.Application/Orders/IOrderRepository.cs`, `src/Shop.Application/Orders/OrderService.cs`, `src/Shop.Application/Orders/OrderExtensions.cs` |
| Services trust their input and throw a business exception with a stable code (Architecture) | `src/Shop.Application/Orders/OrderService.cs`, `src/Shop.Application/Common/BusinessException.cs` |
| `AddApplication()` registers services only; `AddPersistence()` calls it; `AddX()` in `ServiceCollectionExtensions` at the project root (Architecture, Style) | `src/Shop.Application/ServiceCollectionExtensions.cs`, `src/Shop.Persistence/ServiceCollectionExtensions.cs` |
| Repositories in Persistence behind Application's interface; every list paged (Architecture, Data access) | `src/Shop.Persistence/Repositories/OrderRepository.cs`, `src/Shop.Application/Common/PagedResult.cs` |
| A port declared by the feature, a gateway project implementing it (`internal sealed`); several providers picked by `Provider` (Architecture) | `src/Shop.Application/Payments/IPaymentGateway.cs`, `src/Shop.Application/Payments/PaymentService.cs`, `src/Shop.Gateways.Alpha/AlphaPaymentGateway.cs` |
| Application-owned publish port (one per feature here); wire contracts and incoming adapters in Messaging; selective host registration (Architecture) | `src/Shop.Application/Orders/IOrderEventPublisher.cs`, `src/Shop.Messaging/Publishers/OrderEventPublisher.cs`, `src/Shop.Messaging/ServiceCollectionExtensions.cs`, `src/Shop.WebAPI/Program.cs`, `tests/Shop.WebAPI.IntegrationTests/Orders/OrderMessagingTests.cs` |
| Commands and events apart: a command (`*Command`, imperative) goes point-to-point to one consumer; an event (`*Event`, past tense) is published to any number of subscribers (Architecture) | `src/Shop.Messaging/Contracts/Commands/CancelOrderCommand.cs`, `src/Shop.Messaging/Consumers/CancelOrderConsumer.cs`, `src/Shop.Messaging/Contracts/Events/OrderCreatedEvent.cs` |
| A module that stands alone, added only by the host that needs it (Architecture) | `src/Shop.AI/ServiceCollectionExtensions.cs`, `src/Shop.WebAPI/Program.cs` |
| The host owns the contract: `*Request`/`*Response` with a nested type, an explicit FluentValidation call, conversion both ways (Architecture, Contracts, Validation) | `src/Shop.WebAPI/Orders/CreateOrderRequest.cs`, `src/Shop.WebAPI/Orders/CreateOrderRequestValidator.cs`, `src/Shop.WebAPI/Orders/OrderContractExtensions.cs` |
| Minimal APIs grouped per resource, `TypedResults` and `Results<...>`, one summary per endpoint (Architecture, Doc comments) | `src/Shop.WebAPI/Orders/OrderEndpoints.cs`, `src/Shop.WebAPI/Payments/PaymentEndpoints.cs` |
| `DateTimeOffset` in contracts, `TimeProvider` injected and registered (Contracts and time) | `src/Shop.WebAPI/Orders/OrderResponse.cs`, `src/Shop.Application/Orders/OrderService.cs`, `src/Shop.WebAPI/Program.cs` |
| ProblemDetails through one `IExceptionHandler` that maps by code and logs once, never the message (Validation, errors and logging) | `src/Shop.WebAPI/ExceptionHandling/BusinessExceptionHandler.cs` |
| Options validated at start, a typed client with the standard resilience handler (Configuration and infrastructure) | `src/Shop.Gateways.Alpha/AlphaOptions.cs`, `src/Shop.Gateways.Alpha/ServiceCollectionExtensions.cs`, `src/Shop.WebAPI/appsettings.json` |
| Built-in OpenAPI (Configuration and infrastructure) | `src/Shop.WebAPI/Program.cs` |
| Primary constructors copied to `_camelCase` fields; blank lines inside methods; guard clauses (Style) | `src/Shop.Application/Orders/OrderService.cs`, `src/Shop.Application/Payments/PaymentService.cs` |
| `partial` only for a source generator (`[LoggerMessage]`) (Style) | `src/Shop.WebAPI/ExceptionHandling/BusinessExceptionHandler.cs` |
| Doc comments on interface members, `<inheritdoc />` on implementations (Doc comments) | `src/Shop.Application/Payments/IPaymentGateway.cs`, `src/Shop.Gateways.Alpha/AlphaPaymentGateway.cs` |
| xUnit v3 on Microsoft.Testing.Platform, Moq, `FakeTimeProvider`, `Method_Scenario_ExpectedBehavior`, Arrange/Act/Assert (Tests) | `global.json`, `tests/Directory.Build.props`, `tests/Shop.Application.Tests/Orders/OrderServiceTests.cs` |
| Integration tests through `WebApplicationFactory<Program>` (Tests) | `tests/Shop.WebAPI.IntegrationTests/Orders/OrderEndpointsTests.cs` |
| Architecture rules as tests, from the template (Tests) | `tests/Shop.ArchitectureTests/Shop.ArchitectureTests.csproj` |

The test script copies `ArchitectureTests.cs` and the root templates (`.editorconfig`, `Directory.Build.props`, `Directory.Packages.props`, `BannedSymbols.txt`) in, as `tooling-sync` would in a real repo.

Not shown: a separate Worker executable, a real broker, durable delivery, GraphQL, `HybridCache` (only with evidence), a real database and its mappings.
