using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public readonly record struct Category(string Id, string Name, string Icon);

public readonly record struct Item(int Id, Category Category, string Glyph, Rect Bounds, int Layer);

public readonly record struct Box(int Id, Category Category, int Capacity, int Count = 0)
{
    public bool IsFull => Count >= Capacity;

    public bool Accepts(Category category) => !IsFull && Category == category;

    public Box Add() => this with { Count = Count + 1 };
}

public readonly record struct Level(string Name, ImmutableArray<Item> Items, ImmutableArray<Box> Boxes, int SlotCount);
