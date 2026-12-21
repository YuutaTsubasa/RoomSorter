namespace RoomSorter.Core.Game;

public interface IGameEvent;

public readonly record struct ItemPacked(Item Item, int Slot, Box Box) : IGameEvent;

public readonly record struct ItemBasketed(Item Item) : IGameEvent;

public readonly record struct BasketItemPacked(Item Item, int Slot, Box Box) : IGameEvent;

public readonly record struct BoxClosed(int Slot, Box Box) : IGameEvent;

public readonly record struct BoxOpened(int Slot, Box Box) : IGameEvent;

public readonly record struct SlotEmptied(int Slot) : IGameEvent;

public readonly record struct RoomCleared : IGameEvent;
