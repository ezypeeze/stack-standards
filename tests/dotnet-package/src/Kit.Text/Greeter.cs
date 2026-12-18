namespace Kit.Text;

public sealed class Greeter(TimeProvider timeProvider)
{
    private readonly TimeProvider _timeProvider = timeProvider;

    /// <summary>
    /// Greets the name after a pause.
    /// </summary>
    public async Task<string> GreetAsync(string name, CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(1), _timeProvider, cancellationToken).ConfigureAwait(false);

        return $"Hello, {name}";
    }
}
