namespace RoomSorter.Core.Reactive;

public sealed class ReactiveProperty<T>(T initial) : IObservable<T>
{
    private readonly Subject<T> _changes = new();
    private T _value = initial;

    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value))
                return;

            _value = value;
            _changes.OnNext(value);
        }
    }

    public IDisposable Subscribe(IObserver<T> observer)
    {
        observer.OnNext(_value);
        return _changes.Subscribe(observer);
    }
}
