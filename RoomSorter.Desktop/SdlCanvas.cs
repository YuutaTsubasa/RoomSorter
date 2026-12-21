using RoomSorter.Core.Game;
using RoomSorter.Core.Presentation;
using SDL;
using static SDL.SDL3;

namespace RoomSorter.Desktop;

internal sealed unsafe class SdlCanvas(SDL_Renderer* renderer) : ICanvas
{
    private const int MAX_GLYPH_LENGTH = 4;
    private const char LAST_ASCII = '\u007f';
    private const double GLYPH_SCALE = 0.7, HALF = 0.5;

    private static readonly Color[] GLYPH_COLORS =
    [
        new(244, 162, 97), new(106, 153, 209), new(132, 120, 196),
        new(236, 120, 140), new(96, 180, 150), new(200, 170, 90),
    ];

    public void Clear(Color color)
    {
        _Use(color);
        SDL_RenderClear(renderer);
    }

    public void FillRect(Rect rect, Color color, double radius)
    {
        _Use(color);
        var area = new SDL_FRect { x = (float)rect.X, y = (float)rect.Y, w = (float)rect.Width, h = (float)rect.Height };
        SDL_RenderFillRect(renderer, &area);
    }

    public void Text(string text, Point center, double size, Color color)
    {
        if (text.All(character => character < LAST_ASCII))
        {
            _Use(color);
            SDL_RenderDebugText(renderer, (float)center.X, (float)center.Y, text);
            return;
        }

        if (text.Length > MAX_GLYPH_LENGTH)
            return;

        var side = size * GLYPH_SCALE;
        var tint = GLYPH_COLORS[text.Sum(character => character) % GLYPH_COLORS.Length];
        FillRect(new Rect(center.X - side * HALF, center.Y - side * HALF, side, side), tint with { A = color.A }, side * HALF);
    }

    private void _Use(Color color) => SDL_SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);
}
