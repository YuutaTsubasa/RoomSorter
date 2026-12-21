using System.Collections.Immutable;

namespace RoomSorter.Core.Reactive;

public sealed class Subject<T> : IObservable<T>, IObserver<T>
{
    private ImmutableList<IObserver<T>> _observers = [];

    public IDisposable Subscribe(IObserver<T> observer)
    {
        _observers = _observers.Add(observer);
        return new Disposable(() => _observers = _observers.Remove(observer));
    }

    public void OnNext(T value) => _observers.ForEach(observer => observer.OnNext(value));

    public void OnError(Exception error) => _observers.ForEach(observer => observer.OnError(error));

    public void OnCompleted()
    {
        var observers = _observers;
        _observers = [];
        observers.ForEach(observer => observer.OnCompleted());
    }
}
