using RoomSorter.Core.Game;
using RoomSorter.Core.Presentation;
using RoomSorter.Core.Reactive;
using static RoomSorter.Core.Tests.TestLevels;

namespace RoomSorter.Core.Tests;

[TestClass]
public sealed class PresentationTests
{
    private const int ID_PEN_A = 0, ID_PEN_B = 1, ID_TOY_A = 2, ID_BOOK_A = 3, ID_BOOK_B = 4, ID_TOY_B = 5;
    private const int BOX_PENS = 10, BOX_BOOKS = 11, BOX_TOYS = 12;
    private const int FIRST_SLOT = 0, NOTHING = 0, SINGLE_ITEM = 1, FIRST_ROOM = 0, SECOND_ROOM = 1;
    private const double START = 10;
    private const double LATER = 100;
    private const double EPSILON = 0.001;

    private static readonly Item PEN_A = Spaced(ID_PEN_A, PENS);
    private static readonly Item PEN_B = Spaced(ID_PEN_B, PENS);
    private static readonly Item TOY_A = Spaced(ID_TOY_A, TOYS);
    private static readonly Item BOOK_A = Spaced(ID_BOOK_A, BOOKS);
    private static readonly Item BOOK_B = Spaced(ID_BOOK_B, BOOKS);
    private static readonly Item TOY_B = Spaced(ID_TOY_B, TOYS);

    private static Level _Level() => LevelOf(
        [PEN_A, PEN_B, TOY_A, BOOK_A, BOOK_B, TOY_B],
        [BoxOf(BOX_PENS, PENS), BoxOf(BOX_BOOKS, BOOKS), BoxOf(BOX_TOYS, TOYS)]);

    private static Timeline _Play(Timeline timeline, RoomState state, double now, params Item[] items) =>
        items.Aggregate((Timeline: timeline, State: state), (run, item) =>
        {
            var turn = run.State.Tap(CenterOf(item));
            return (turn.Events.Aggregate(run.Timeline, (current, gameEvent) => current.Apply(gameEvent, now)), turn.State);
        }).Timeline;

    [TestMethod]
    public void PackedItemCountsOnlyAfterItLands()
    {
        var level = _Level();
        var timeline = _Play(Timeline.Start(GameRules.Start(level)), GameRules.Start(level), START, PEN_A);

        Assert.AreEqual(NOTHING, timeline.SlotAt(FIRST_SLOT, START).Count);
        Assert.AreEqual(SINGLE_ITEM, timeline.SlotAt(FIRST_SLOT, START + Timeline.FLIGHT).Count);
        Assert.HasCount(SINGLE_ITEM, timeline.FlightsAt(START + EPSILON));
        Assert.IsEmpty(timeline.FlightsAt(START + Timeline.FLIGHT + EPSILON));
    }

    [TestMethod]
    public void FullBoxLeavesBeforeTheNextBoxShows()
    {
        var level = _Level();
        var timeline = _Play(Timeline.Start(GameRules.Start(level)), GameRules.Start(level), START, PEN_A, PEN_B);
        var landed = START + Timeline.FLIGHT;

        Assert.AreEqual(BOX_PENS, timeline.SlotAt(FIRST_SLOT, landed + EPSILON).Box!.Value.Id);
        Assert.AreEqual(BOX_TOYS, timeline.SlotAt(FIRST_SLOT, LATER).Box!.Value.Id);
        Assert.HasCount(SINGLE_ITEM, timeline.LeavingAt(landed + Timeline.PAUSE + EPSILON));
    }

    [TestMethod]
    public void BasketItemShowsAfterLandingAndLeavesWhenItsBoxOpens()
    {
        var level = _Level();
        var state = GameRules.Start(level);
        var timeline = _Play(Timeline.Start(state), state, START, TOY_A);

        Assert.IsEmpty(timeline.BasketAt(START));
        Assert.HasCount(SINGLE_ITEM, timeline.BasketAt(START + Timeline.FLIGHT));

        var after = _Play(timeline, state.Tap(CenterOf(TOY_A)).State, START, PEN_A, PEN_B);

        Assert.IsEmpty(after.BasketAt(LATER));
        Assert.AreEqual(SINGLE_ITEM, after.SlotAt(FIRST_SLOT, LATER).Count);
    }

    [TestMethod]
    public void ClearedOnlyAfterEverythingSettles()
    {
        var level = _Level();
        var state = GameRules.Start(level);
        var timeline = _Play(Timeline.Start(state), state, START, TOY_A, TOY_B, PEN_A, PEN_B, BOOK_A, BOOK_B);

        Assert.IsFalse(timeline.IsSettledClear(START + Timeline.FLIGHT));
        Assert.IsTrue(timeline.IsSettledClear(LATER));
    }

    [TestMethod]
    public void SessionPublishesEventsAndState()
    {
        using var session = new GameSession([_Level()]);
        var events = new List<IGameEvent>();
        using var subscription = session.Events.Subscribe(events.Add);

        session.Tap(CenterOf(PEN_A));

        Assert.IsInstanceOfType<ItemPacked>(events.Single());
        Assert.DoesNotContain(PEN_A, session.State.Value.Room);
    }

    [TestMethod]
    public void ViewMovesToTheNextRoomOnlyAfterTheClearSettles()
    {
        var level = _Level();
        using var view = new GameView([level, level]);
        new[] { TOY_A, TOY_B, PEN_A, PEN_B, BOOK_A, BOOK_B }.ToList().ForEach(item => view.Tap(CenterOf(item), START));

        view.Tap(CenterOf(PEN_A), START + Timeline.FLIGHT);
        Assert.AreEqual(FIRST_ROOM, view.Session.LevelIndex.Value);

        view.Tap(CenterOf(PEN_A), LATER);
        Assert.AreEqual(SECOND_ROOM, view.Session.LevelIndex.Value);
        Assert.HasCount(level.Items.Length, view.Session.State.Value.Room);
    }

    [TestMethod]
    public void DrawShowsEveryRoomItemAndTheClearBanner()
    {
        var level = _Level();
        using var view = new GameView([level]);
        var canvas = new RecordingCanvas();

        view.Draw(canvas, START);
        Assert.IsTrue(level.Items.All(item => canvas.Texts.Contains(item.Glyph)));

        new[] { TOY_A, TOY_B, PEN_A, PEN_B, BOOK_A, BOOK_B }.ToList().ForEach(item => view.Tap(CenterOf(item), START));
        var after = new RecordingCanvas();
        view.Draw(after, LATER);
        Assert.Contains(SceneText.CLEARED, after.Texts);
    }
}
