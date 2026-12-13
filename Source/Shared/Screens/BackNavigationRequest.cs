using System.Threading;

namespace Lost.Shared.Screens;

public sealed class BackNavigationRequest
{
    private int _pending;
    /// <summary>
    /// Queues a Back request safely from the game or a native callback.
    /// </summary>
    public void Request() => Interlocked.Exchange(ref _pending, 1);
    /// <summary>
    /// Returns whether Back was requested and clears that request.
    /// </summary>
    /// <returns>True if a pending request was consumed, otherwise false.</returns>
    public bool Consume() => Interlocked.Exchange(ref _pending, 0) != 0;
}
