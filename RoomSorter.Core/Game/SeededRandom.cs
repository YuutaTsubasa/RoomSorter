using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public readonly record struct SeededRandom(uint State)
{
    private const uint MULTIPLIER = 1664525, INCREMENT = 1013904223;
    private const double RANGE = 4294967296.0;

    public SeededRandom Next() => new(unchecked(State * MULTIPLIER + INCREMENT));

    public double Value => State / RANGE;

    public (ImmutableArray<double> Values, SeededRandom Remaining) Take(int count) =>
        Enumerable.Range(0, count).Aggregate(
            (Values: ImmutableArray<double>.Empty, Remaining: this),
            (run, _) =>
            {
                var next = run.Remaining.Next();
                return (run.Values.Add(next.Value), next);
            });
}
