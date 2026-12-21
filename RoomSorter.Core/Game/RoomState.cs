using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public sealed class RoomState(
    ImmutableList<Item> room,
    ImmutableList<Item> basket,
    ImmutableArray<Box?> slots,
    ImmutableQueue<Box> pending)
{
    private const int NOT_FOUND = -1;

    public ImmutableList<Item> Room { get; } = room;

    public ImmutableList<Item> Basket { get; } = basket;

    public ImmutableArray<Box?> Slots { get; } = slots;

    public ImmutableQueue<Box> Pending { get; } = pending;

    public bool IsCleared => Room.IsEmpty && Basket.IsEmpty;

    public Item? ItemAt(Point point) =>
        Room.Where(item => item.Bounds.Contains(point))
            .Select(item => (Item?)item)
            .MaxBy(item => item!.Value.Layer);

    public Turn Tap(Point point)
    {
        if (ItemAt(point) is not { } item)
            return Turn.Unchanged(this);

        var rest = _With(room: Room.Remove(item));
        var turn = rest._SlotFor(item.Category) is var slot && slot == NOT_FOUND
            ? new Turn(rest._With(basket: Basket.Add(item)), [new ItemBasketed(item)])
            : rest._Pack(Turn.Unchanged(rest), item, slot, isFromBasket: false);
        return turn.State.IsCleared ? turn.Then(new RoomCleared()) : turn;
    }

    private int _SlotFor(Category category) =>
        Slots.Select((box, index) => (box, index))
            .Where(pair => pair.box?.Accepts(category) == true)
            .Select(pair => pair.index)
            .DefaultIfEmpty(NOT_FOUND)
            .First();

    private Turn _Pack(Turn turn, Item item, int slot, bool isFromBasket)
    {
        var box = Slots[slot]!.Value.Add();
        var packed = _With(slots: Slots.SetItem(slot, box));
        IGameEvent gameEvent = isFromBasket ? new BasketItemPacked(item, slot, box) : new ItemPacked(item, slot, box);
        var next = turn.With(packed).Then(gameEvent);
        return box.IsFull ? packed._Close(next, slot, box) : next;
    }

    private Turn _Close(Turn turn, int slot, Box box)
    {
        var closed = turn.Then(new BoxClosed(slot, box));
        if (Pending.IsEmpty)
            return closed.With(_With(slots: Slots.SetItem(slot, null))).Then(new SlotEmptied(slot));

        var opened = Pending.Peek();
        var state = _With(slots: Slots.SetItem(slot, opened), pending: Pending.Dequeue());
        return state._Drain(closed.With(state).Then(new BoxOpened(slot, opened)), slot);
    }

    private Turn _Drain(Turn turn, int slot)
    {
        var box = Slots[slot];
        var waiting = Basket.Where(item => box?.Accepts(item.Category) == true).Select(item => (Item?)item).FirstOrDefault();
        if (waiting is not { } item)
            return turn;

        var state = _With(basket: Basket.Remove(item));
        var packed = state._Pack(turn.With(state), item, slot, isFromBasket: true);
        return packed.State.Slots[slot] is { Id: var id } && id == box!.Value.Id
            ? packed.State._Drain(packed, slot)
            : packed;
    }

    private RoomState _With(
        ImmutableList<Item>? room = null,
        ImmutableList<Item>? basket = null,
        ImmutableArray<Box?>? slots = null,
        ImmutableQueue<Box>? pending = null) =>
        new(room ?? Room, basket ?? Basket, slots ?? Slots, pending ?? Pending);
}
