using RoomSorter.Core.Game;

namespace RoomSorter.Core.Tests;

[TestClass]
public sealed class LevelTests
{
    private const uint SEED = 42;
    private const int ORDER_SEEDS = 25;
    private const int MANY_BOXES = 2;
    private const int THREE_SLOTS = 3;

    public static IEnumerable<object[]> LevelIndexes => Enumerable.Range(0, Levels.Plans.Length).Select(index => new object[] { index });

    [TestMethod]
    [DynamicData(nameof(LevelIndexes))]
    public void EveryCategoryHasExactlyAsManyItemsAsBoxSpace(int index)
    {
        var level = Levels.Create(Levels.Plans[index], SEED);

        var items = level.Items.CountBy(item => item.Category).ToDictionary();
        var space = level.Boxes.GroupBy(box => box.Category).ToDictionary(group => group.Key, group => group.Sum(box => box.Capacity));

        CollectionAssert.AreEquivalent(space.ToList(), items.ToList());
    }

    [TestMethod]
    [DynamicData(nameof(LevelIndexes))]
    public void ItemsStayInsideTheRoom(int index)
    {
        var level = Levels.Create(Levels.Plans[index], SEED);

        Assert.IsTrue(level.Items.All(item => _Inside(Stage.ROOM, item.Bounds)));
    }

    [TestMethod]
    public void FirstRoomUsesThreeBoxesSplitsCategoriesAndNeedsTheBasket()
    {
        var level = Levels.Create(Levels.Plans[0], SEED);
        var opened = level.Boxes.Take(level.SlotCount).Select(box => box.Category).ToHashSet();

        Assert.AreEqual(THREE_SLOTS, level.SlotCount);
        Assert.IsTrue(level.Boxes.CountBy(box => box.Category).All(pair => pair.Value >= MANY_BOXES));
        Assert.IsTrue(level.Items.Any(item => !opened.Contains(item.Category)));
    }

    [TestMethod]
    public void SameSeedMakesTheSameRoom()
    {
        var first = Levels.Create(Levels.Plans[0], SEED);
        var second = Levels.Create(Levels.Plans[0], SEED);

        CollectionAssert.AreEqual(first.Items.ToArray(), second.Items.ToArray());
    }

    [TestMethod]
    [DynamicData(nameof(LevelIndexes))]
    public void AnyTapOrderClearsTheRoomWithoutGettingStuck(int index)
    {
        Enumerable.Range(0, ORDER_SEEDS).ToList().ForEach(order =>
        {
            var level = Levels.Create(Levels.Plans[index], SEED);
            var random = new Random(order);
            var final = level.Items.Aggregate(
                (State: GameRules.Start(level), IsCleared: false),
                (run, _) =>
                {
                    var target = run.State.Room[random.Next(run.State.Room.Count)];
                    var turn = run.State.Tap(target.Bounds.Center);
                    return (turn.State, run.IsCleared || turn.Events.OfType<RoomCleared>().Any());
                });

            Assert.IsTrue(final.State.IsCleared);
            Assert.IsTrue(final.IsCleared);
            Assert.IsTrue(final.State.Slots.All(slot => slot is null));
        });
    }

    private static bool _Inside(Rect outer, Rect inner) =>
        inner.X >= outer.X && inner.Y >= outer.Y
        && inner.X + inner.Width <= outer.X + outer.Width
        && inner.Y + inner.Height <= outer.Y + outer.Height;
}
