using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;

namespace Kreasiku.Engine.Canvas;

public enum BrushKind
{
    Pencil,
    Crayon,
    Marker,
    Watercolor,
    Rainbow,
    Glitter,
    Symmetry,
    MagicFill,
    Eraser,
    Stamp
}

public enum StampKind
{
    Star,
    Flower,
    Heart,
    Butterfly,
    KawungBatik
}

public enum ColoringTemplateKind
{
    PerahuPinisi,
    CandiBorobudur,
    Komodo,
    WayangGunungan,
    RumahPelangi
}

/// <summary>
/// High-performance, allocation-conscious raster painting canvas backed by Blitz.Net Texture2D.
/// Uses dirty-region updates, preallocated scanline flood-fill buffers, and bounded undo/redo history.
/// </summary>
public sealed class PooledRasterCanvas
{
    private const int MaxUndoSteps = 14;

    public Texture2D Texture { get; }
    public int Width => Texture.Width;
    public int Height => Texture.Height;
    public Color BackgroundColor { get; private set; }

    private readonly List<uint[]> _undoStack = new(MaxUndoSteps);
    private readonly List<uint[]> _redoStack = new(MaxUndoSteps);
    private readonly int[] _floodQueueX;
    private readonly int[] _floodQueueY;
    private readonly byte[] _floodVisited;
    private float _rainbowHue;
    private uint _rng = 0x517CC1B7u;

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public PooledRasterCanvas(int width, int height, Color? background = null)
    {
        BackgroundColor = background ?? Color.FromHex("#FFFDF8");
        Texture = new Texture2D(width, height);
        int maxPixels = width * height;
        _floodQueueX = new int[maxPixels];
        _floodQueueY = new int[maxPixels];
        _floodVisited = new byte[maxPixels];
        Clear(BackgroundColor, recordUndo: false);
    }

    public void BeginStrokeSnapshot()
    {
        var copy = new uint[Texture.Pixels.Length];
        Array.Copy(Texture.Pixels, copy, copy.Length);
        if (_undoStack.Count >= MaxUndoSteps)
            _undoStack.RemoveAt(0);
        _undoStack.Add(copy);
        _redoStack.Clear();
    }

    public bool Undo()
    {
        if (_undoStack.Count == 0) return false;
        var current = new uint[Texture.Pixels.Length];
        Array.Copy(Texture.Pixels, current, current.Length);
        _redoStack.Add(current);

        var prev = _undoStack[^1];
        _undoStack.RemoveAt(_undoStack.Count - 1);
        Array.Copy(prev, Texture.Pixels, prev.Length);
        Texture.MarkDirty();
        return true;
    }

    public bool Redo()
    {
        if (_redoStack.Count == 0) return false;
        var current = new uint[Texture.Pixels.Length];
        Array.Copy(Texture.Pixels, current, current.Length);
        _undoStack.Add(current);

        var next = _redoStack[^1];
        _redoStack.RemoveAt(_redoStack.Count - 1);
        Array.Copy(next, Texture.Pixels, next.Length);
        Texture.MarkDirty();
        return true;
    }

    public void Clear(Color? color = null, bool recordUndo = true)
    {
        if (recordUndo) BeginStrokeSnapshot();
        BackgroundColor = color ?? BackgroundColor;
        Texture.Clear(BackgroundColor);
        Texture.MarkDirty();
    }

    public void DrawStrokeSegment(
        float x0, float y0, float x1, float y1,
        BrushKind brush, Color color, int radius, bool mirrorSymmetry = false)
    {
        float dx = x1 - x0;
        float dy = y1 - y0;
        float dist = MathF.Sqrt(dx * dx + dy * dy);
        float step = MathF.Max(1f, radius * 0.28f);
        int steps = Math.Max(1, (int)MathF.Ceiling(dist / step));

        int minX = Width, minY = Height, maxX = 0, maxY = 0;

        for (int s = 0; s <= steps; s++)
        {
            float t = s / (float)steps;
            float cx = x0 + dx * t;
            float cy = y0 + dy * t;
            var activeColor = ResolveBrushColor(brush, color);
            PaintDab(cx, cy, brush, activeColor, radius, ref minX, ref minY, ref maxX, ref maxY);

            if (mirrorSymmetry || brush == BrushKind.Symmetry)
            {
                float mx = (Width - 1) - cx;
                PaintDab(mx, cy, brush == BrushKind.Symmetry ? BrushKind.Marker : brush, activeColor, radius, ref minX, ref minY, ref maxX, ref maxY);
            }
        }

        if (maxX >= minX && maxY >= minY)
        {
            Texture.MarkDirty(new RectI(minX, minY, maxX - minX + 1, maxY - minY + 1));
        }
    }

    public void DrawStamp(float cx, float cy, StampKind stamp, Color color, int size)
    {
        int r = Math.Clamp(size * 2, 16, 68);
        int minX = Width, minY = Height, maxX = 0, maxY = 0;

        switch (stamp)
        {
            case StampKind.Star:
                for (int i = 0; i < 5; i++)
                {
                    float a1 = -MathF.PI * 0.5f + i * MathF.Tau / 5f;
                    float a2 = a1 + MathF.Tau * 2f / 5f;
                    DrawLineInternal(cx + MathF.Cos(a1) * r, cy + MathF.Sin(a1) * r, cx + MathF.Cos(a2) * r, cy + MathF.Sin(a2) * r, color, Math.Max(3, r / 6), ref minX, ref minY, ref maxX, ref maxY);
                }
                PaintSolidCircle(cx, cy, r * 0.42f, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
                break;

            case StampKind.Flower:
                for (int i = 0; i < 6; i++)
                {
                    float a = i * MathF.Tau / 6f;
                    PaintSolidCircle(cx + MathF.Cos(a) * r * 0.55f, cy + MathF.Sin(a) * r * 0.55f, r * 0.36f, color, 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                }
                PaintSolidCircle(cx, cy, r * 0.30f, Color.FromHex("#F7D154"), 1f, ref minX, ref minY, ref maxX, ref maxY);
                break;

            case StampKind.Heart:
                PaintSolidCircle(cx - r * 0.34f, cy - r * 0.22f, r * 0.38f, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
                PaintSolidCircle(cx + r * 0.34f, cy - r * 0.22f, r * 0.38f, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
                for (int row = 0; row <= r; row++)
                {
                    float frac = 1f - row / (float)r;
                    int halfW = (int)(r * 0.72f * frac);
                    for (int px = (int)cx - halfW; px <= (int)cx + halfW; px++)
                        BlendPixel(px, (int)cy - (int)(r * 0.1f) + row, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
                }
                break;

            case StampKind.Butterfly:
                PaintSolidCircle(cx - r * 0.45f, cy - r * 0.24f, r * 0.42f, color, 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                PaintSolidCircle(cx + r * 0.45f, cy - r * 0.24f, r * 0.42f, color, 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                PaintSolidCircle(cx - r * 0.34f, cy + r * 0.30f, r * 0.28f, Color.Lerp(color, Color.FromHex("#F7D154"), 0.35f), 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                PaintSolidCircle(cx + r * 0.34f, cy + r * 0.30f, r * 0.28f, Color.Lerp(color, Color.FromHex("#F7D154"), 0.35f), 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx, cy - r * 0.55f, cx, cy + r * 0.55f, Color.FromHex("#3A291F"), Math.Max(3, r / 8), ref minX, ref minY, ref maxX, ref maxY);
                break;

            case StampKind.KawungBatik:
                for (int i = 0; i < 4; i++)
                {
                    float a = MathF.PI * 0.25f + i * MathF.PI * 0.5f;
                    PaintSolidCircle(cx + MathF.Cos(a) * r * 0.46f, cy + MathF.Sin(a) * r * 0.46f, r * 0.34f, color, 0.92f, ref minX, ref minY, ref maxX, ref maxY);
                    PaintSolidCircle(cx + MathF.Cos(a) * r * 0.46f, cy + MathF.Sin(a) * r * 0.46f, r * 0.12f, Color.FromHex("#F7D154"), 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                }
                PaintSolidCircle(cx, cy, r * 0.18f, Color.FromHex("#2B211A"), 0.9f, ref minX, ref minY, ref maxX, ref maxY);
                break;
        }

        if (maxX >= minX && maxY >= minY)
            Texture.MarkDirty(new RectI(minX, minY, maxX - minX + 1, maxY - minY + 1));
    }

    public bool FloodFill(int startX, int startY, Color fillColor, bool rainbow = false, bool glitter = false)
    {
        if ((uint)startX >= (uint)Width || (uint)startY >= (uint)Height) return false;

        uint target = Texture.GetPixel(startX, startY);
        uint replacement = fillColor.Premultiplied();
        if (!rainbow && !glitter && target == replacement) return false;

        // Avoid filling dark template outlines (luminance check)
        byte tr = (byte)(target & 0xFF);
        byte tg = (byte)((target >> 8) & 0xFF);
        byte tb = (byte)((target >> 16) & 0xFF);
        if (tr < 75 && tg < 65 && tb < 55) return false;

        BeginStrokeSnapshot();
        Array.Clear(_floodVisited);

        int head = 0, tail = 0;
        _floodQueueX[tail] = startX;
        _floodQueueY[tail] = startY;
        tail++;
        _floodVisited[startY * Width + startX] = 1;

        int minX = startX, maxX = startX, minY = startY, maxY = startY;
        const int tolerance = 34;

        while (head < tail)
        {
            int x = _floodQueueX[head];
            int y = _floodQueueY[head];
            head++;

            uint pxColor = replacement;
            if (rainbow)
            {
                float hue = ((x * 0.45f + y * 0.35f) % 360f);
                pxColor = Color.FromHsv(hue, 0.72f, 0.96f, 1f).Premultiplied();
            }
            else if (glitter && ((x * 37 + y * 91) % 29 == 0))
            {
                pxColor = Color.FromHex("#FFF7D6").Premultiplied();
            }

            Texture.Pixels[y * Width + x] = pxColor;
            if (x < minX) minX = x;
            if (x > maxX) maxX = x;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;

            TryEnqueue(x + 1, y, tr, tg, tb, tolerance, ref tail);
            TryEnqueue(x - 1, y, tr, tg, tb, tolerance, ref tail);
            TryEnqueue(x, y + 1, tr, tg, tb, tolerance, ref tail);
            TryEnqueue(x, y - 1, tr, tg, tb, tolerance, ref tail);
        }

        Texture.MarkDirty(new RectI(minX, minY, maxX - minX + 1, maxY - minY + 1));
        return true;
    }

    public void LoadColoringTemplate(ColoringTemplateKind template)
    {
        Clear(Color.FromHex("#FFFDF8"), recordUndo: false);
        var ink = Color.FromHex("#2E231B");
        int minX = 0, minY = 0, maxX = Width - 1, maxY = Height - 1;
        float cx = Width * 0.5f;
        float cy = Height * 0.5f;

        // Soft paper border frame
        DrawRectOutline(16, 16, Width - 32, Height - 32, ink, 5, ref minX, ref minY, ref maxX, ref maxY);

        switch (template)
        {
            case ColoringTemplateKind.PerahuPinisi:
                // Horizon wave & sun
                DrawCircleOutline(cx + 210, 108, 46, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(16, cy + 120, Width - 16, cy + 120, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Hull
                DrawLineInternal(cx - 210, cy + 40, cx + 220, cy + 40, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 210, cy + 40, cx - 150, cy + 120, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx + 220, cy + 40, cx + 150, cy + 120, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 180, cy + 80, cx + 185, cy + 80, ink, 4, ref minX, ref minY, ref maxX, ref maxY);
                // Masts & 4 classic Pinisi sails
                DrawLineInternal(cx - 55, cy + 40, cx - 55, cy - 170, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx + 65, cy + 40, cx + 65, cy - 150, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Sail 1 (left main)
                DrawLineInternal(cx - 55, cy - 160, cx - 190, cy + 15, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 190, cy + 15, cx - 55, cy + 15, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Sail 2 (center big)
                DrawLineInternal(cx - 55, cy - 150, cx + 52, cy - 95, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx + 52, cy - 95, cx + 52, cy + 18, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 55, cy + 18, cx + 52, cy + 18, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Sail 3 (right)
                DrawLineInternal(cx + 65, cy - 135, cx + 205, cy + 16, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx + 205, cy + 16, cx + 65, cy + 16, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Clouds
                DrawCloudOutline(140, 96, 40, ink, ref minX, ref minY, ref maxX, ref maxY);
                DrawCloudOutline(350, 74, 32, ink, ref minX, ref minY, ref maxX, ref maxY);
                break;

            case ColoringTemplateKind.CandiBorobudur:
                DrawCircleOutline(Width - 120, 96, 44, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(16, cy + 150, Width - 16, cy + 150, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Stepped temple terraces
                DrawRectOutline((int)(cx - 250), (int)(cy + 90), 500, 60, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx - 195), (int)(cy + 30), 390, 60, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx - 140), (int)(cy - 28), 280, 58, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx - 88), (int)(cy - 82), 176, 54, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Central grand stupa
                DrawCircleOutline(cx, cy - 110, 56, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx - 14), (int)(cy - 205), 28, 42, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Side stupas
                DrawCircleOutline(cx - 115, cy - 52, 24, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx + 115, cy - 52, 24, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx - 170, cy + 4, 24, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx + 170, cy + 4, 24, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Gateway arch
                DrawRectOutline((int)(cx - 32), (int)(cy + 85), 64, 65, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCloudOutline(140, 100, 38, ink, ref minX, ref minY, ref maxX, ref maxY);
                break;

            case ColoringTemplateKind.Komodo:
                DrawLineInternal(16, cy + 135, Width - 16, cy + 135, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Friendly round storybook Komodo
                DrawEllipseOutline(cx - 20, cy + 25, 165, 76, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawEllipseOutline(cx + 170, cy - 16, 74, 54, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx + 190, cy - 32, 14, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Tail
                DrawLineInternal(cx - 180, cy + 20, cx - 285, cy + 68, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 170, cy + 62, cx - 285, cy + 68, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Legs
                DrawRectOutline((int)(cx - 110), (int)(cy + 75), 42, 60, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx + 55), (int)(cy + 75), 42, 60, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Decorative spots along back
                DrawCircleOutline(cx - 75, cy + 5, 22, ink, 4, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx - 15, cy - 10, 26, ink, 4, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx + 52, cy + 2, 22, ink, 4, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(115, 92, 42, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                break;

            case ColoringTemplateKind.WayangGunungan:
                // Iconic symmetric Javanese Gunungan leaf silhouette
                DrawLineInternal(cx, cy - 200, cx - 180, cy + 60, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx, cy - 200, cx + 180, cy + 60, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 180, cy + 60, cx - 135, cy + 165, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx + 180, cy + 60, cx + 135, cy + 165, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 135, cy + 165, cx + 135, cy + 165, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Tree of life trunk & gate inside
                DrawRectOutline((int)(cx - 65), (int)(cy + 82), 130, 83, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx, cy + 82, cx, cy - 140, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx, cy - 75, 42, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx - 72, cy + 10, 34, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx + 72, cy + 10, 34, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx, cy + 12, 26, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                break;

            case ColoringTemplateKind.RumahPelangi:
                DrawLineInternal(16, cy + 145, Width - 16, cy + 145, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Cozy Indonesian Kampung house
                DrawRectOutline((int)(cx - 150), (int)(cy - 10), 300, 155, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Genteng sloped roof
                DrawLineInternal(cx - 185, cy - 10, cx, cy - 155, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx + 185, cy - 10, cx, cy - 155, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                DrawLineInternal(cx - 185, cy - 10, cx + 185, cy - 10, ink, 6, ref minX, ref minY, ref maxX, ref maxY);
                // Door and windows
                DrawRectOutline((int)(cx - 38), (int)(cy + 55), 76, 90, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx - 122), (int)(cy + 30), 58, 58, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx + 64), (int)(cy + 30), 58, 58, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                // Sun & tree
                DrawCircleOutline(115, 92, 42, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawRectOutline((int)(cx + 215), (int)(cy + 50), 28, 95, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                DrawCircleOutline(cx + 229, cy + 12, 58, ink, 5, ref minX, ref minY, ref maxX, ref maxY);
                break;
        }

        Texture.MarkDirty();
    }

    private Color ResolveBrushColor(BrushKind brush, Color baseColor)
    {
        if (brush == BrushKind.Eraser) return BackgroundColor;
        if (brush == BrushKind.Rainbow)
        {
            _rainbowHue = (_rainbowHue + 5.5f) % 360f;
            return Color.FromHsv(_rainbowHue, 0.78f, 0.96f, 1f);
        }
        return baseColor;
    }

    private void PaintDab(float cx, float cy, BrushKind brush, Color color, int radius, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        switch (brush)
        {
            case BrushKind.Crayon:
            {
                int r = Math.Max(2, radius);
                int r2 = r * r;
                int x0 = Math.Max(0, (int)(cx - r));
                int x1 = Math.Min(Width - 1, (int)(cx + r));
                int y0 = Math.Max(0, (int)(cy - r));
                int y1 = Math.Min(Height - 1, (int)(cy + r));
                for (int y = y0; y <= y1; y++)
                {
                    float dy = y - cy;
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = x - cx;
                        if (dx * dx + dy * dy <= r2 && ((NextUInt() & 7) < 5))
                            BlendPixel(x, y, color, 0.85f, ref minX, ref minY, ref maxX, ref maxY);
                    }
                }
                break;
            }
            case BrushKind.Watercolor:
                PaintSolidCircle(cx, cy, radius * 1.35f, color, 0.22f, ref minX, ref minY, ref maxX, ref maxY, softEdge: true);
                break;
            case BrushKind.Glitter:
                PaintSolidCircle(cx, cy, radius * 0.9f, color, 0.78f, ref minX, ref minY, ref maxX, ref maxY);
                for (int i = 0; i < 4; i++)
                {
                    float ox = (NextFloat() - 0.5f) * radius * 2.4f;
                    float oy = (NextFloat() - 0.5f) * radius * 2.4f;
                    var sparkle = i % 2 == 0 ? Color.FromHex("#FFF7D6") : Color.FromHex("#FDE047");
                    PaintSolidCircle(cx + ox, cy + oy, MathF.Max(1.6f, radius * 0.24f), sparkle, 1f, ref minX, ref minY, ref maxX, ref maxY);
                }
                break;
            case BrushKind.Pencil:
                PaintSolidCircle(cx, cy, MathF.Max(1.5f, radius * 0.55f), color, 0.95f, ref minX, ref minY, ref maxX, ref maxY);
                break;
            default:
                PaintSolidCircle(cx, cy, radius, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
                break;
        }
    }

    private void PaintSolidCircle(float cx, float cy, float radius, Color color, float opacity, ref int minX, ref int minY, ref int maxX, ref int maxY, bool softEdge = false)
    {
        float r2 = radius * radius;
        int x0 = Math.Max(0, (int)MathF.Floor(cx - radius));
        int x1 = Math.Min(Width - 1, (int)MathF.Ceiling(cx + radius));
        int y0 = Math.Max(0, (int)MathF.Floor(cy - radius));
        int y1 = Math.Min(Height - 1, (int)MathF.Ceiling(cy + radius));

        for (int y = y0; y <= y1; y++)
        {
            float dy = y - cy;
            for (int x = x0; x <= x1; x++)
            {
                float dx = x - cx;
                float d2 = dx * dx + dy * dy;
                if (d2 <= r2)
                {
                    float a = softEdge ? opacity * (1f - MathF.Sqrt(d2) / MathF.Max(1f, radius)) : opacity;
                    BlendPixel(x, y, color, a, ref minX, ref minY, ref maxX, ref maxY);
                }
            }
        }
    }

    private void DrawLineInternal(float x0, float y0, float x1, float y1, Color color, int thickness, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        float dx = x1 - x0;
        float dy = y1 - y0;
        int steps = Math.Max(1, (int)MathF.Ceiling(MathF.Sqrt(dx * dx + dy * dy)));
        float r = MathF.Max(1f, thickness * 0.5f);
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            PaintSolidCircle(x0 + dx * t, y0 + dy * t, r, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
        }
    }

    private void DrawRectOutline(int x, int y, int w, int h, Color color, int t, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        DrawLineInternal(x, y, x + w, y, color, t, ref minX, ref minY, ref maxX, ref maxY);
        DrawLineInternal(x + w, y, x + w, y + h, color, t, ref minX, ref minY, ref maxX, ref maxY);
        DrawLineInternal(x + w, y + h, x, y + h, color, t, ref minX, ref minY, ref maxX, ref maxY);
        DrawLineInternal(x, y + h, x, y, color, t, ref minX, ref minY, ref maxX, ref maxY);
    }

    private void DrawCircleOutline(float cx, float cy, float r, Color color, int t, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        DrawEllipseOutline(cx, cy, r, r, color, t, ref minX, ref minY, ref maxX, ref maxY);
    }

    private void DrawEllipseOutline(float cx, float cy, float rx, float ry, Color color, int t, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        int segs = 72;
        float pr = MathF.Max(1f, t * 0.5f);
        for (int i = 0; i < segs; i++)
        {
            float a = i * MathF.Tau / segs;
            PaintSolidCircle(cx + MathF.Cos(a) * rx, cy + MathF.Sin(a) * ry, pr, color, 1f, ref minX, ref minY, ref maxX, ref maxY);
        }
    }

    private void DrawCloudOutline(float cx, float cy, float r, Color color, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        DrawCircleOutline(cx - r * 0.7f, cy + r * 0.1f, r * 0.6f, color, 4, ref minX, ref minY, ref maxX, ref maxY);
        DrawCircleOutline(cx, cy - r * 0.12f, r * 0.78f, color, 4, ref minX, ref minY, ref maxX, ref maxY);
        DrawCircleOutline(cx + r * 0.75f, cy + r * 0.1f, r * 0.58f, color, 4, ref minX, ref minY, ref maxX, ref maxY);
    }

    private void BlendPixel(int x, int y, Color src, float alpha, ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return;
        int idx = y * Width + x;
        if (alpha >= 0.995f)
        {
            Texture.Pixels[idx] = src.Premultiplied();
        }
        else
        {
            uint dst = Texture.Pixels[idx];
            float inv = 1f - alpha;
            byte r = (byte)Math.Clamp(src.R * alpha + (dst & 0xFF) * inv, 0, 255);
            byte g = (byte)Math.Clamp(src.G * alpha + ((dst >> 8) & 0xFF) * inv, 0, 255);
            byte b = (byte)Math.Clamp(src.B * alpha + ((dst >> 16) & 0xFF) * inv, 0, 255);
            Texture.Pixels[idx] = new Color(r, g, b, (byte)255).Premultiplied();
        }
        if (x < minX) minX = x;
        if (x > maxX) maxX = x;
        if (y < minY) minY = y;
        if (y > maxY) maxY = y;
    }

    private void TryEnqueue(int x, int y, byte tr, byte tg, byte tb, int tol, ref int tail)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return;
        int idx = y * Width + x;
        if (_floodVisited[idx] != 0) return;

        uint p = Texture.Pixels[idx];
        int dr = Math.Abs((int)(p & 0xFF) - tr);
        int dg = Math.Abs((int)((p >> 8) & 0xFF) - tg);
        int db = Math.Abs((int)((p >> 16) & 0xFF) - tb);
        if (dr <= tol && dg <= tol && db <= tol)
        {
            _floodVisited[idx] = 1;
            _floodQueueX[tail] = x;
            _floodQueueY[tail] = y;
            tail++;
        }
    }

    private uint NextUInt()
    {
        _rng = _rng * 1664525u + 1013904223u;
        return _rng;
    }

    private float NextFloat() => (NextUInt() >> 8) / 16777216f;
}
