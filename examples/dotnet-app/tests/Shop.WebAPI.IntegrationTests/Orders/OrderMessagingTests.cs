using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Orders;
using Shop.Domain.Enums;
using Shop.Messaging;
using Shop.Messaging.Consumers;
using Shop.Messaging.Contracts.Commands;
using Shop.Messaging.Contracts.Events;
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
        var messages = scope.ServiceProvider.GetRequiredService<ConcurrentQueue<OrderCreatedEvent>>();

        var result = await orders.CreateAsync(NewOrder(), TestContext.Current.CancellationToken);

        Assert.Contains(messages, message => message.OrderId == result.Id);
        Assert.Null(scope.ServiceProvider.GetService<CancelOrderConsumer>());
    }

    [Fact]
    public async Task Consumer_CancelOrderCommand_CancelsTheOrder()
    {
        // Compose a worker-like service provider in process without a broker.
        var services = new ServiceCollection();
        services.AddSingleton(TimeProvider.System);
        services.AddPersistence(new ConfigurationBuilder().Build());
        services.AddOrderPublisher();
        services.AddCancelOrderConsumer();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var orders = scope.ServiceProvider.GetRequiredService<OrderService>();
        var consumer = scope.ServiceProvider.GetRequiredService<CancelOrderConsumer>();
        var created = await orders.CreateAsync(NewOrder(), TestContext.Current.CancellationToken);

        await consumer.ConsumeAsync(new CancelOrderCommand { OrderId = created.Id }, TestContext.Current.CancellationToken);

        var order = await orders.GetAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.Equal(OrderStatus.Cancelled, order?.Status);
    }

    private static CreateOrderData NewOrder()
    {
        return new CreateOrderData { CustomerId = "messaging", Lines = [new CreateOrderData.Line { ProductId = "p1", Quantity = 1 }] };
    }
}
