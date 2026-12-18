using Moq;
using Shop.Application.Common;
using Shop.Application.Payments;
using Shop.Domain.Enums;

namespace Shop.Application.Tests.Payments;

public class PaymentServiceTests
{
    [Fact]
    public async Task ChargeAsync_ProviderNotAdded_ThrowsBusinessException()
    {
        var alpha = new Mock<IPaymentGateway>();
        alpha.Setup(gateway => gateway.Provider).Returns(PaymentProvider.Alpha);
        var service = new PaymentService([alpha.Object]);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => service.ChargeAsync(NewCharge(PaymentProvider.Beta), TestContext.Current.CancellationToken));

        Assert.Equal("payments.provider-unavailable", exception.Code);
    }

    [Fact]
    public async Task ChargeAsync_ProviderAdded_ChargesThroughItsGateway()
    {
        var alpha = new Mock<IPaymentGateway>();
        alpha.Setup(gateway => gateway.Provider).Returns(PaymentProvider.Alpha);
        alpha.Setup(gateway => gateway.ChargeAsync(It.IsAny<GatewayChargeData>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GatewayChargeResult { ExternalId = "ext-1" });
        var service = new PaymentService([alpha.Object]);

        var result = await service.ChargeAsync(NewCharge(PaymentProvider.Alpha), TestContext.Current.CancellationToken);

        Assert.Equal("ext-1", result.ExternalId);
    }

    private static ChargeData NewCharge(PaymentProvider provider)
    {
        return new ChargeData { Provider = provider, Amount = 10m, Currency = "EUR" };
    }
}
