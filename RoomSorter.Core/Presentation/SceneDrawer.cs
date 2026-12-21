using System.Collections.Immutable;
using RoomSorter.Core.Game;

namespace RoomSorter.Core.Presentation;

public static class SceneDrawer
{
    private const double TITLE_SIZE = 34, REMAINING_SIZE = 22, LABEL_SIZE = 17;
    private const double BOX_RADIUS = 20, PANEL_RADIUS = 16, INSET = 8;
    private const double ICON_SIZE = 46, NAME_SIZE = 24, FILL_SIZE = 18;
    private const double ICON_Y = 0.2, NAME_Y = 0.42, PACKED_Y = 0.65, FILL_Y = 0.87, PACKED_SIZE = 30, PACKED_STEP = 36;
    private const double ITEM_GLYPH = 0.86, BASKET_GLYPH = 0.8, TARGET_GLYPH = 0.8;
    private const double LIFT = 120, DROP = 36, RISE = 240;
    private const double BANNER_WIDTH = 520, BANNER_HEIGHT = 240, BANNER_TITLE = 56, BANNER_HINT = 24;
    private const double BANNER_TITLE_Y = 0.42, BANNER_HINT_Y = 0.72;
    private const double HALF = 0.5, FULL = 1, NONE = 0, SIDES = 2, EDGE = 2;

    public static void Draw(ICanvas canvas, Level level, RoomState state, Timeline timeline, double now)
    {
        canvas.Clear(Palette.BACKGROUND);
        _Header(canvas, level, state);
        Enumerable.Range(0, timeline.Slots.Length).ToList().ForEach(slot => _Slot(canvas, timeline, slot, now));
        timeline.LeavingAt(now).ToList().ForEach(leaving => _Leaving(canvas, timeline, leaving, now));
        _Basket(canvas, timeline, now);
        _Room(canvas, state);
        timeline.FlightsAt(now).ToList().ForEach(flight => _Flight(canvas, flight, now));
        _Banner(canvas, timeline, now);
    }

    private static void _Header(ICanvas canvas, Level level, RoomState state)
    {
        canvas.Text(SceneText.Header(level.Name), Layout.TITLE, TITLE_SIZE, Palette.INK);
        canvas.Text(SceneText.Remaining(state.Room.Count + state.Basket.Count), Layout.REMAINING, REMAINING_SIZE, Palette.SOFT_INK);
    }

    private static void _Slot(ICanvas canvas, Timeline timeline, int slot, double now)
    {
        var rect = Layout.Slot(slot, timeline.Slots.Length);
        canvas.FillRect(rect, Palette.EMPTY_SLOT, BOX_RADIUS);
        var view = timeline.SlotAt(slot, now);
        if (view.Box is not { } box)
            return;

        var appear = Tween.EaseOut(Tween.Progress(now, view.At, Timeline.APPEAR));
        var dropped = rect with { Y = rect.Y - (FULL - appear) * DROP };
        _Box(canvas, dropped, box, view.Packed, appear, isDone: false);
    }

    private static void _Leaving(ICanvas canvas, Timeline timeline, LeavingBox leaving, double now)
    {
        var progress = Tween.Progress(now, leaving.Start, Timeline.LEAVE);
        var rect = Layout.Slot(leaving.Slot, timeline.Slots.Length);
        var risen = rect with { Y = rect.Y - Tween.EaseOut(progress) * RISE };
        _Box(canvas, risen, leaving.Box, timeline.PackedInto(leaving.Box), FULL - progress, isDone: true);
    }

    private static void _Box(ICanvas canvas, Rect rect, Box box, ImmutableArray<string> packed, double opacity, bool isDone)
    {
        var color = Palette.Of(box.Category);
        canvas.FillRect(rect, color.Faded(opacity), BOX_RADIUS);
        var inner = new Rect(rect.X + INSET, rect.Y + INSET, rect.Width - INSET * SIDES, rect.Height - INSET * SIDES);
        canvas.FillRect(inner, color.Mix(Palette.WHITE, HALF).Faded(opacity), PANEL_RADIUS);
        var icon = isDone ? SceneText.DONE_MARK : box.Category.Icon;
        canvas.Text(icon, _At(rect, ICON_Y), ICON_SIZE, Palette.INK.Faded(opacity));
        canvas.Text(box.Category.Name, _At(rect, NAME_Y), NAME_SIZE, Palette.INK.Faded(opacity));
        var row = _At(rect, PACKED_Y);
        var left = row.X - (packed.Length - 1) * PACKED_STEP * HALF;
        packed.Select((glyph, index) => (glyph, index)).ToList().ForEach(pair =>
            canvas.Text(pair.glyph, row with { X = left + pair.index * PACKED_STEP }, PACKED_SIZE, Palette.INK.Faded(opacity)));
        canvas.Text(SceneText.Fill(packed.Length, box.Capacity), _At(rect, FILL_Y), FILL_SIZE, Palette.SOFT_INK.Faded(opacity));
    }

    private static Point _At(Rect rect, double height) => new(rect.Center.X, rect.Y + rect.Height * height);

    private static void _Basket(ICanvas canvas, Timeline timeline, double now)
    {
        canvas.Text(SceneText.BASKET, Layout.BASKET_LABEL, LABEL_SIZE, Palette.SOFT_INK);
        canvas.FillRect(Layout.BASKET, Palette.BASKET_EDGE, PANEL_RADIUS);
        var inner = new Rect(Layout.BASKET.X + EDGE, Layout.BASKET.Y + EDGE, Layout.BASKET.Width - EDGE * SIDES, Layout.BASKET.Height - EDGE * SIDES);
        canvas.FillRect(inner, Palette.BASKET, PANEL_RADIUS);
        var shown = timeline.BasketAt(now);
        shown.Select((entry, index) => (entry, cell: Layout.BasketCell(index, shown.Length))).ToList()
            .ForEach(pair => canvas.Text(pair.entry.Item.Glyph, pair.cell.Center, pair.cell.Width * BASKET_GLYPH, Palette.INK));
    }

    private static void _Room(ICanvas canvas, RoomState state)
    {
        canvas.FillRect(Stage.ROOM, Palette.FLOOR_EDGE, BOX_RADIUS);
        var floor = new Rect(Stage.ROOM.X + INSET, Stage.ROOM.Y + INSET, Stage.ROOM.Width - INSET * SIDES, Stage.ROOM.Height - INSET * SIDES);
        canvas.FillRect(floor, Palette.FLOOR, PANEL_RADIUS);
        state.Room.OrderBy(item => item.Layer).ToList()
            .ForEach(item => canvas.Text(item.Glyph, item.Bounds.Center, item.Bounds.Width * ITEM_GLYPH, Palette.INK));
    }

    private static void _Flight(ICanvas canvas, Flight flight, double now)
    {
        var amount = Tween.EaseOut(Tween.Progress(now, flight.Start, flight.End - flight.Start));
        var from = flight.From.Center;
        var to = flight.To.Center;
        var center = new Point(
            Tween.Lerp(from.X, to.X, amount),
            Tween.Lerp(from.Y, to.Y, amount) - Tween.Arc(amount) * LIFT);
        var size = Tween.Lerp(flight.From.Width * ITEM_GLYPH, flight.To.Width * TARGET_GLYPH, amount);
        canvas.Text(flight.Item.Glyph, center, size, Palette.INK);
    }

    private static void _Banner(ICanvas canvas, Timeline timeline, double now)
    {
        if (!timeline.IsSettledClear(now))
            return;

        var appear = Tween.EaseOut(Tween.Progress(now, timeline.ClearedAt!.Value, Timeline.APPEAR));
        canvas.FillRect(new Rect(NONE, NONE, Stage.WIDTH, Stage.HEIGHT), Palette.SHADE.Faded(appear), NONE);
        var banner = new Rect((Stage.WIDTH - BANNER_WIDTH) * HALF, (Stage.HEIGHT - BANNER_HEIGHT) * HALF, BANNER_WIDTH, BANNER_HEIGHT);
        canvas.FillRect(banner, Palette.BASKET.Faded(appear), BOX_RADIUS);
        canvas.Text(SceneText.CLEARED, _At(banner, BANNER_TITLE_Y), BANNER_TITLE, Palette.INK.Faded(appear));
        canvas.Text(SceneText.NEXT, _At(banner, BANNER_HINT_Y), BANNER_HINT, Palette.SOFT_INK.Faded(appear));
    }
}
