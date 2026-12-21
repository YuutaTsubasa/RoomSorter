using System.Collections.Immutable;
using RoomSorter.Core.Game;

namespace RoomSorter.Core.Presentation;

public readonly record struct Timeline(
    ImmutableArray<ImmutableList<SlotShow>> Slots,
    ImmutableList<Flight> Flights,
    ImmutableDictionary<int, ImmutableList<Arrival>> Arrivals,
    ImmutableDictionary<int, double> VisibleAt,
    ImmutableList<LeavingBox> Leaving,
    ImmutableList<BasketEntry> Basket,
    double? ClearedAt)
{
    public const double FLIGHT = 0.42;
    public const double PAUSE = 0.18;
    public const double LEAVE = 0.45;
    public const double APPEAR = 0.25;
    private const double HALF = 0.5;
    private const double NEVER = 0;

    public static Timeline Start(RoomState state) => new(
        [.. state.Slots.Select(box => ImmutableList.Create(new SlotShow(double.NegativeInfinity, box)))],
        [],
        ImmutableDictionary<int, ImmutableList<Arrival>>.Empty,
        ImmutableDictionary<int, double>.Empty,
        [],
        [],
        null);

    public Timeline Apply(IGameEvent gameEvent, double now) => gameEvent switch
    {
        ItemPacked packed => _Fly(packed.Item, packed.Item.Bounds, packed.Slot, packed.Box, _StartFor(packed.Box, now)),
        ItemBasketed basketed => _ToBasket(basketed.Item, now),
        BasketItemPacked fromBasket => _FromBasket(fromBasket, now),
        BoxClosed closed => _Close(closed),
        BoxOpened opened => _Open(opened),
        RoomCleared => this with { ClearedAt = _SettledAt() + PAUSE },
        _ => this,
    };

    public SlotView SlotAt(int slot, double now)
    {
        var show = Slots[slot].Where(entry => entry.At <= now).Select(entry => (SlotShow?)entry).LastOrDefault();
        var box = show?.Box;
        ImmutableArray<string> packed = box is { } shown
            ? [.. Arrivals.GetValueOrDefault(shown.Id, []).Where(arrival => arrival.At <= now).Select(arrival => arrival.Glyph)]
            : [];
        return new SlotView(box, packed, show?.At ?? double.NegativeInfinity);
    }

    public ImmutableArray<string> PackedInto(Box box) => [.. Arrivals.GetValueOrDefault(box.Id, []).Select(arrival => arrival.Glyph)];

    public IEnumerable<Flight> FlightsAt(double now) => Flights.Where(flight => flight.End > now);

    public IEnumerable<LeavingBox> LeavingAt(double now) =>
        Leaving.Where(leaving => leaving.Start <= now && now < leaving.Start + LEAVE);

    public ImmutableArray<BasketEntry> BasketAt(double now) => [.. Basket.Where(entry => entry.IsShownAt(now))];

    public bool IsSettledClear(double now) => ClearedAt is { } at && now >= at;

    private double _StartFor(Box box, double now) => Math.Max(now, VisibleAt.GetValueOrDefault(box.Id, now));

    private Timeline _Fly(Item item, Rect from, int slot, Box box, double start)
    {
        var end = start + FLIGHT;
        var flight = new Flight(item, from, Layout.SlotTarget(slot, Slots.Length), start, end);
        return this with
        {
            Flights = Flights.Add(flight),
            Arrivals = Arrivals.SetItem(box.Id, Arrivals.GetValueOrDefault(box.Id, []).Add(new Arrival(end, item.Glyph))),
        };
    }

    private Timeline _ToBasket(Item item, double now)
    {
        var waiting = Basket.Count(entry => entry.IsWaiting);
        var end = now + FLIGHT;
        var flight = new Flight(item, item.Bounds, Layout.BasketCell(waiting, waiting + 1), now, end);
        return this with { Flights = Flights.Add(flight), Basket = Basket.Add(new BasketEntry(item, end, null)) };
    }

    private Timeline _FromBasket(BasketItemPacked packed, double now)
    {
        var entry = Basket.First(waiting => waiting.Item == packed.Item && waiting.IsWaiting);
        var waitingItems = Basket.Where(waiting => waiting.IsWaiting).ToImmutableList();
        var from = Layout.BasketCell(waitingItems.IndexOf(entry), waitingItems.Count);
        var start = Math.Max(_StartFor(packed.Box, now), entry.AppearAt);
        var left = this with { Basket = Basket.Replace(entry, entry with { LeaveAt = start }) };
        return left._Fly(packed.Item, from, packed.Slot, packed.Box, start);
    }

    private Timeline _Close(BoxClosed closed)
    {
        var closeAt = Arrivals.GetValueOrDefault(closed.Box.Id, []).Select(arrival => arrival.At).DefaultIfEmpty(double.NegativeInfinity).Max() + PAUSE;
        return this with
        {
            Leaving = Leaving.Add(new LeavingBox(closed.Slot, closed.Box, closeAt)),
            Slots = Slots.SetItem(closed.Slot, Slots[closed.Slot].Add(new SlotShow(closeAt, null))),
        };
    }

    private Timeline _Open(BoxOpened opened)
    {
        var at = Slots[opened.Slot].Last().At + LEAVE * HALF;
        return this with
        {
            Slots = Slots.SetItem(opened.Slot, Slots[opened.Slot].Add(new SlotShow(at, opened.Box))),
            VisibleAt = VisibleAt.SetItem(opened.Box.Id, at + APPEAR),
        };
    }

    private double _SettledAt() =>
        Flights.Select(flight => flight.End)
            .Concat(Leaving.Select(leaving => leaving.Start + LEAVE))
            .DefaultIfEmpty(NEVER)
            .Max();
}
