using Microsoft.Extensions.Time.Testing;

namespace Kit.Text.Tests;

public class GreeterTests
{
    [Fact]
    public async Task GreetAsync_AfterThePause_ReturnsTheGreeting()
    {
        var timeProvider = new FakeTimeProvider();
        var greeter = new Greeter(timeProvider);

        var greeting = greeter.GreetAsync("Ana", "Hi", TestContext.Current.CancellationToken);
        timeProvider.Advance(TimeSpan.FromMilliseconds(1));

        Assert.Equal("Hi, Ana", await greeting);
    }
}
