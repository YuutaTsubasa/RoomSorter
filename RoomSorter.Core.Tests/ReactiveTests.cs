using System.Collections.Immutable;
using RoomSorter.Core.Reactive;

namespace RoomSorter.Core.Tests;

[TestClass]
public sealed class ReactiveTests
{
    private const int FIRST = 3, SECOND = 4, THIRD = 7;

    [TestMethod]
    public void Subject_SendsValuesToEverySubscriber()
    {
        var subject = new Subject<int>();
        var left = new List<int>();
        var right = new List<int>();
        using var leftSubscription = subject.Subscribe(left.Add);
        using var rightSubscription = subject.Subscribe(right.Add);

        subject.OnNext(FIRST);

        CollectionAssert.AreEqual(new[] { FIRST }, left);
        CollectionAssert.AreEqual(new[] { FIRST }, right);
    }

    [TestMethod]
    public void Subject_StopsSendingAfterDispose()
    {
        var subject = new Subject<int>();
        var seen = new List<int>();
        var subscription = subject.Subscribe(seen.Add);

        subject.OnNext(FIRST);
        subscription.Dispose();
        subject.OnNext(SECOND);

        CollectionAssert.AreEqual(new[] { FIRST }, seen);
    }

    [TestMethod]
    public void Operators_SelectWhereAndOfTypeCompose()
    {
        var subject = new Subject<object>();
        var seen = new List<int>();
        using var subscription = subject.OfType<object, int>()
            .Where(value => value != SECOND)
            .Select(value => value + 1)
            .Subscribe(seen.Add);

        ImmutableArray.Create<object>(FIRST, nameof(FIRST), SECOND, THIRD).ToList().ForEach(subject.OnNext);

        CollectionAssert.AreEqual(new[] { FIRST + 1, THIRD + 1 }, seen);
    }

    [TestMethod]
    public void ReactiveProperty_SendsCurrentValueThenChangesOnly()
    {
        var property = new ReactiveProperty<int>(FIRST);
        var seen = new List<int>();
        using var subscription = property.Subscribe(seen.Add);

        property.Value = FIRST;
        property.Value = SECOND;

        CollectionAssert.AreEqual(new[] { FIRST, SECOND }, seen);
        Assert.AreEqual(SECOND, property.Value);
    }

    [TestMethod]
    public void CompositeDisposable_DisposesEverything()
    {
        var subject = new Subject<int>();
        var seen = new List<int>();
        var bag = new CompositeDisposable();
        bag.Add(subject.Subscribe(seen.Add));
        bag.Add(subject.Select(value => value * value).Subscribe(seen.Add));

        bag.Dispose();
        subject.OnNext(SECOND);

        Assert.IsEmpty(seen);
    }
}
