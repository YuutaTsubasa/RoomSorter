namespace RoomSorter.Core.Reactive;

public static class ObservableExtensions
{
    public static IDisposable Subscribe<T>(this IObservable<T> source, Action<T> next) =>
        source.Subscribe(new Observer<T>(next));

    public static IObservable<TResult> Select<T, TResult>(this IObservable<T> source, Func<T, TResult> map) =>
        new Observable<TResult>(observer => source.Subscribe(new Observer<T>(
            value => observer.OnNext(map(value)), observer.OnError, observer.OnCompleted)));

    public static IObservable<T> Where<T>(this IObservable<T> source, Func<T, bool> keep) =>
        new Observable<T>(observer => source.Subscribe(new Observer<T>(
            value => _ForwardWhen(observer, value, keep(value)), observer.OnError, observer.OnCompleted)));

    public static IObservable<TResult> OfType<T, TResult>(this IObservable<T> source) =>
        source.Where(value => value is TResult).Select(value => (TResult)(object)value!);

    private static void _ForwardWhen<T>(IObserver<T> observer, T value, bool isKept)
    {
        if (!isKept)
            return;

        observer.OnNext(value);
    }
}
