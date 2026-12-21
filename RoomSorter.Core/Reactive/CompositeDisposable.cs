using System.Collections.Immutable;

namespace RoomSorter.Core.Reactive;

public sealed class CompositeDisposable : IDisposable
{
    private ImmutableList<IDisposable> _items = [];
    private bool _isDisposed;

    public void Add(IDisposable item)
    {
        if (_isDisposed)
        {
            item.Dispose();
            return;
        }

        _items = _items.Add(item);
    }

    public void Dispose()
    {
        _isDisposed = true;
        var items = _items;
        _items = [];
        items.ForEach(item => item.Dispose());
    }
}
