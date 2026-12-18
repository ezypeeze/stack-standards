namespace Kit.Text;

/// <summary>
/// Builds greetings after a short pause, timed by the injected clock.
/// </summary>
public sealed class Greeter(TimeProvider timeProvider)
{
    private readonly TimeProvider _timeProvider = timeProvider;

    /// <summary>
    /// Greets the name with "Hello" after a pause.
    /// </summary>
    public Task<string> GreetAsync(string name, CancellationToken cancellationToken)
    {
        return GreetAsync(name, "Hello", cancellationToken);
    }

    // A later addition: an overload, never an optional parameter on the shipped method (a binary break, CP0002).

    /// <summary>
    /// Greets the name with the given greeting after a pause.
    /// </summary>
    public async Task<string> GreetAsync(string name, string greeting, CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(1), _timeProvider, cancellationToken).ConfigureAwait(false);

        return $"{greeting}, {name}";
    }

    // Removal in two steps: obsolete in a minor, removed in the next major.

    /// <summary>
    /// Greets the name with "Hello" at once.
    /// </summary>
    [Obsolete("Use GreetAsync instead.")]
    public string Greet(string name)
    {
        return $"Hello, {name}";
    }
}
