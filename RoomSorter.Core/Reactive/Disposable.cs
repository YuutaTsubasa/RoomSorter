namespace RoomSorter.Core.Reactive;

public sealed class Disposable(Action dispose) : IDisposable
{
    private Action? _dispose = dispose;

    public static IDisposable Empty { get; } = new Disposable(() => { });

    public void Dispose()
    {
        var dispose = Interlocked.Exchange(ref _dispose, null);
        dispose?.Invoke();
    }
}
