namespace RoomSorter.Core.Presentation;

public readonly record struct Color(byte R, byte G, byte B, byte A = byte.MaxValue)
{
    private const double NONE = 0, FULL = 1;

    public Color Faded(double opacity) => this with { A = (byte)Math.Round(A * Math.Clamp(opacity, NONE, FULL)) };

    public Color Mix(Color other, double amount) => new(
        _Blend(R, other.R, amount), _Blend(G, other.G, amount), _Blend(B, other.B, amount), _Blend(A, other.A, amount));

    private static byte _Blend(byte from, byte to, double amount) => (byte)Math.Round(Tween.Lerp(from, to, amount));
}
