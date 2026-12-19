using Microsoft.Extensions.Time.Testing;
using Moq;
using Shop.Application.Common;
using Shop.Application.Orders;
using Shop.Domain.Enums;
using Shop.Domain.Models;

namespace Shop.Application.Tests.Orders;

public class OrderServiceTests
{
    private static readonly DateTimeOffset s_now = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly Mock<IOrderRepository> _orders = new();

    private readonly Mock<IOrderEventPublisher> _publisher = new();

    private readonly FakeTimeProvider _timeProvider = new(s_now);

    [Fact]
    public async Task CreateAsync_TooManyOpenOrders_ThrowsBusinessException()
    {
        _orders.Setup(orders => orders.CountOpenByCustomerAsync("c1", It.IsAny<CancellationToken>())).ReturnsAsync(5);
        var service = new OrderService(_orders.Object, _publisher.Object, _timeProvider);

        var exception = await Assert.ThrowsAsync<BusinessException>(() => service.CreateAsync(NewOrder(), TestContext.Current.CancellationToken));

        Assert.Equal("orders.too-many-open", exception.Code);
        _orders.Verify(orders => orders.CreateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        _publisher.Verify(publisher => publisher.PublishCreatedAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_UnderTheLimit_StoresAnOpenOrderAtTheCurrentTime()
    {
        var service = new OrderService(_orders.Object, _publisher.Object, _timeProvider);

        var result = await service.CreateAsync(NewOrder(), TestContext.Current.CancellationToken);

        Assert.Equal(OrderStatus.Open, result.Status);
        Assert.Equal(s_now, result.CreatedAt);
        _orders.Verify(orders => orders.CreateAsync(It.Is<Order>(order => order.CustomerId == "c1"), It.IsAny<CancellationToken>()), Times.Once);
        _publisher.Verify(publisher => publisher.PublishCreatedAsync(result.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelAsync_CancelledOrder_ThrowsBusinessException()
    {
        var order = new Order { Id = "o1", Status = OrderStatus.Cancelled };
        _orders.Setup(orders => orders.GetAsync("o1", It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var service = new OrderService(_orders.Object, _publisher.Object, _timeProvider);

        var exception = await Assert.ThrowsAsync<BusinessException>(() => service.CancelAsync("o1", TestContext.Current.CancellationToken));

        Assert.Equal("orders.not-open", exception.Code);
    }

    [Fact]
    public async Task CancelAsync_UnknownOrder_ReturnsNull()
    {
        var service = new OrderService(_orders.Object, _publisher.Object, _timeProvider);

        var result = await service.CancelAsync("missing", TestContext.Current.CancellationToken);

        Assert.Null(result);
    }

    private static CreateOrderData NewOrder()
    {
        return new CreateOrderData { CustomerId = "c1", Lines = [new CreateOrderData.Line { ProductId = "p1", Quantity = 2 }] };
    }
}
