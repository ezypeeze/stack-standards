using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Orders;
using Shop.Domain.Enums;
using Shop.Messaging;
using Shop.Messaging.Consumers;
using Shop.Messaging.Contracts;
using Shop.Persistence;
using System.Collections.Concurrent;

namespace Shop.WebAPI.IntegrationTests.Orders;

public class OrderMessagingTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory = factory;

    [Fact]
    public async Task WebAPI_PublisherConfigured_PublishesWithoutRegisteringConsumer()
    {
        using var scope = _factory.Services.CreateScope();
        var orders = scope.ServiceProvider.GetRequiredService<OrderService>();
        var messages = scope.ServiceProvider.GetRequiredService<ConcurrentQueue<OrderCreatedMessage>>();

        var result = await orders.CreateAsync(NewOrder(), TestContext.Current.CancellationToken);

        Assert.Contains(messages, message => message.OrderId == result.Id);
        Assert.Null(scope.ServiceProvider.GetService<OrderCancellationConsumer>());
    }

    [Fact]
    public async Task Consumer_ValidMessage_DelegatesCancellationToApplication()
    {
        // Compose a worker-like service provider in process without a broker.
        var services = new ServiceCollection();
        services.AddSingleton(TimeProvider.System);
        services.AddPersistence(new ConfigurationBuilder().Build());
        services.AddOrderPublisher();
        services.AddOrderCancellationConsumer();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var orders = scope.ServiceProvider.GetRequiredService<OrderService>();
        var consumer = scope.ServiceProvider.GetRequiredService<OrderCancellationConsumer>();
        var created = await orders.CreateAsync(NewOrder(), TestContext.Current.CancellationToken);

        await consumer.ConsumeAsync(new CancelOrderMessage { OrderId = created.Id }, TestContext.Current.CancellationToken);

        var order = await orders.GetAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.Equal(OrderStatus.Cancelled, order?.Status);
    }

    private static CreateOrderData NewOrder()
    {
        return new CreateOrderData { CustomerId = "messaging", Lines = [new CreateOrderData.Line { ProductId = "p1", Quantity = 1 }] };
    }
}
