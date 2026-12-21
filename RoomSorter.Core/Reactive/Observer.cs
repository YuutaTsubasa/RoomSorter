namespace RoomSorter.Core.Reactive;

public sealed class Observer<T>(Action<T> next, Action<Exception>? error = null, Action? completed = null) : IObserver<T>
{
    public void OnNext(T value) => next(value);

    public void OnError(Exception exception) => error?.Invoke(exception);

    public void OnCompleted() => completed?.Invoke();
}

public sealed class Observable<T>(Func<IObserver<T>, IDisposable> subscribe) : IObservable<T>
{
    public IDisposable Subscribe(IObserver<T> observer) => subscribe(observer);
}
