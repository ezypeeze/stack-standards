namespace Kit.Text;

// Replaces src/Kit.Text/Greeter.cs in the violation run: an optional parameter added to a shipped
// method (CP0002 against the 1.0.0 baseline) and an await without ConfigureAwait (CA2007 on line 14).
public sealed class Greeter(TimeProvider timeProvider)
{
    private readonly TimeProvider _timeProvider = timeProvider;

    /// <summary>
    /// Greets the name after a pause.
    /// </summary>
    public async Task<string> GreetAsync(string name, CancellationToken cancellationToken, string greeting = "Hello")
    {
        await Task.Delay(TimeSpan.FromMilliseconds(1), _timeProvider, cancellationToken);

        return $"{greeting}, {name}";
    }
}
