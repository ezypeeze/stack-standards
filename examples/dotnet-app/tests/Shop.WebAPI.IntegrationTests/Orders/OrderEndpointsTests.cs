using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Shop.WebAPI.Orders;
using System.Net;
using System.Net.Http.Json;

namespace Shop.WebAPI.IntegrationTests.Orders;

// The real pipeline: routing, binding, validation, the exception handler and DI. Mocks never replace these.
public class OrderEndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Create_InvalidRequest_ReturnsValidationProblem()
    {
        var request = new CreateOrderRequest { CustomerId = string.Empty, Lines = [] };

        var response = await _client.PostAsJsonAsync("/orders", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Contains("CustomerId", problem?.Errors.Keys ?? []);
    }

    [Fact]
    public async Task Cancel_TwiceOnOneOrder_ReturnsConflictWithItsCode()
    {
        var request = new CreateOrderRequest { CustomerId = "c2", Lines = [new CreateOrderRequest.Line { ProductId = "p1", Quantity = 1 }] };
        var created = await _client.PostAsJsonAsync("/orders", request, TestContext.Current.CancellationToken);
        var order = await created.Content.ReadFromJsonAsync<OrderResponse>(TestContext.Current.CancellationToken);
        await _client.PostAsync($"/orders/{order?.Id}/cancel", null, TestContext.Current.CancellationToken);

        var response = await _client.PostAsync($"/orders/{order?.Id}/cancel", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Equal("orders.not-open", problem?.Type);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/orders/missing", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
