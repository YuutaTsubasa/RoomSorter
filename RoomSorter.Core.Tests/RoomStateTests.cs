using RoomSorter.Core.Game;
using static RoomSorter.Core.Tests.TestLevels;

namespace RoomSorter.Core.Tests;

[TestClass]
public sealed class RoomStateTests
{
    private const int ID_PEN_A = 0, ID_PEN_B = 1, ID_BOOK_A = 2, ID_BOOK_B = 3, ID_TOY_A = 4, ID_TOY_B = 5, ID_PEN_C = 6, ID_PEN_D = 7;
    private const int ONE_ITEM = 1;
    private const double ORIGIN = 0;
    private const int TOP_LAYER = 9;
    private const int FIRST_SLOT = 0, SECOND_SLOT = 1;
    private const int BOX_PENS = 10, BOX_BOOKS = 11, BOX_TOYS = 12, BOX_LAST = 13;
    private const double FAR_AWAY = -1000;

    private static readonly Item PEN_A = Spaced(ID_PEN_A, PENS);
    private static readonly Item PEN_B = Spaced(ID_PEN_B, PENS);
    private static readonly Item BOOK_A = Spaced(ID_BOOK_A, BOOKS);
    private static readonly Item BOOK_B = Spaced(ID_BOOK_B, BOOKS);
    private static readonly Item TOY_A = Spaced(ID_TOY_A, TOYS);
    private static readonly Item TOY_B = Spaced(ID_TOY_B, TOYS);

    private static RoomState _ThreeCategories() => GameRules.Start(LevelOf(
        [PEN_A, PEN_B, BOOK_A, BOOK_B, TOY_A, TOY_B],
        [BoxOf(BOX_PENS, PENS), BoxOf(BOX_BOOKS, BOOKS), BoxOf(BOX_TOYS, TOYS)]));

    [TestMethod]
    public void Start_OpensOneBoxPerSlotAndKeepsTheRestPending()
    {
        var state = _ThreeCategories();

        CollectionAssert.AreEqual(new Box?[] { BoxOf(BOX_PENS, PENS), BoxOf(BOX_BOOKS, BOOKS) }, state.Slots.ToArray());
        Assert.HasCount(ONE_ITEM, state.Pending);
        Assert.IsFalse(state.IsCleared);
    }

    [TestMethod]
    public void Tap_OnEmptyFloorChangesNothing()
    {
        var state = _ThreeCategories();

        var turn = state.Tap(new Point(FAR_AWAY, FAR_AWAY));

        Assert.AreSame(state, turn.State);
        Assert.IsEmpty(turn.Events);
    }

    [TestMethod]
    public void Tap_PicksTheTopmostOfOverlappingItems()
    {
        var under = ItemAt(ID_PEN_A, PENS, ORIGIN);
        var over = ItemAt(ID_BOOK_A, BOOKS, ORIGIN, TOP_LAYER);
        var state = GameRules.Start(LevelOf([under, over], [BoxOf(BOX_PENS, PENS), BoxOf(BOX_BOOKS, BOOKS)]));

        var turn = state.Tap(CenterOf(under));

        CollectionAssert.AreEqual(new[] { under }, turn.State.Room.ToArray());
        Assert.AreEqual(new ItemPacked(over, SECOND_SLOT, BoxOf(BOX_BOOKS, BOOKS) with { Count = ONE_ITEM }), turn.Events.Single());
    }

    [TestMethod]
    public void Tap_PacksAMatchingItemIntoItsBox()
    {
        var turn = _ThreeCategories().Tap(CenterOf(PEN_A));

        Assert.AreEqual(ONE_ITEM, turn.State.Slots[FIRST_SLOT]!.Value.Count);
        CollectionAssert.DoesNotContain(turn.State.Room.ToArray(), PEN_A);
        Assert.IsInstanceOfType<ItemPacked>(turn.Events.Single());
    }

    [TestMethod]
    public void Tap_FullBoxIsSwappedForTheNextPendingBox()
    {
        var state = TapAll(_ThreeCategories(), [PEN_A]);

        var events = EventsOf(state, PEN_B);

        CollectionAssert.AreEqual(new IGameEvent[]
        {
            new ItemPacked(PEN_B, FIRST_SLOT, BoxOf(BOX_PENS, PENS) with { Count = CAPACITY }),
            new BoxClosed(FIRST_SLOT, BoxOf(BOX_PENS, PENS) with { Count = CAPACITY }),
            new BoxOpened(FIRST_SLOT, BoxOf(BOX_TOYS, TOYS)),
        }, events.ToArray());
    }

    [TestMethod]
    public void Tap_ItemWithoutABoxWaitsInTheBasket()
    {
        var turn = _ThreeCategories().Tap(CenterOf(TOY_A));

        CollectionAssert.AreEqual(new[] { TOY_A }, turn.State.Basket.ToArray());
        Assert.AreEqual(new ItemBasketed(TOY_A), turn.Events.Single());
    }

    [TestMethod]
    public void Tap_NewBoxPullsWaitingItemsFromTheBasket()
    {
        var state = TapAll(_ThreeCategories(), [TOY_A, PEN_A]);

        var turn = state.Tap(CenterOf(PEN_B));

        Assert.IsEmpty(turn.State.Basket);
        Assert.AreEqual(new BasketItemPacked(TOY_A, FIRST_SLOT, BoxOf(BOX_TOYS, TOYS) with { Count = ONE_ITEM }), turn.Events.Last());
    }

    [TestMethod]
    public void Tap_BasketThatFillsTheNewBoxClosesItTooAndKeepsTheRest()
    {
        var penC = Spaced(ID_PEN_C, PENS);
        var penD = Spaced(ID_PEN_D, PENS);
        var state = GameRules.Start(LevelOf(
            [PEN_A, PEN_B, BOOK_A, BOOK_B, penC, penD],
            [BoxOf(BOX_BOOKS, BOOKS), BoxOf(BOX_TOYS, TOYS), BoxOf(BOX_PENS, PENS), BoxOf(BOX_LAST, BOOKS)]));
        state = TapAll(state, [PEN_A, PEN_B, penC, penD, BOOK_A]);

        var turn = state.Tap(CenterOf(BOOK_B));

        CollectionAssert.AreEqual(new[] { penC, penD }, turn.State.Basket.ToArray());
        Assert.AreEqual(new BoxOpened(FIRST_SLOT, BoxOf(BOX_LAST, BOOKS)), turn.Events.Last());
    }

    [TestMethod]
    public void Tap_SlotWithNothingLeftToOpenIsEmptied()
    {
        var state = TapAll(_ThreeCategories(), [PEN_A, PEN_B, TOY_A, TOY_B]);

        Assert.IsNull(state.Slots[FIRST_SLOT]);
        Assert.IsEmpty(state.Pending);
    }

    [TestMethod]
    public void Tap_LastItemClearsTheRoom()
    {
        var state = TapAll(_ThreeCategories(), [TOY_A, TOY_B, PEN_A, PEN_B, BOOK_A]);

        var turn = state.Tap(CenterOf(BOOK_B));

        Assert.IsTrue(turn.State.IsCleared);
        Assert.AreEqual(new RoomCleared(), turn.Events.Last());
    }
}
