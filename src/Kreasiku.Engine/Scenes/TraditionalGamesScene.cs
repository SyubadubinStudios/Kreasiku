using System.Numerics;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Complete pure-logic Indonesian Congklak engine (7 small pits per player + 2 store lumbung houses,
/// 7 seeds per pit, extra turn in own lumbung, and nembak capture rule) — unit-testable and crisp!
/// </summary>
public sealed class CongklakBoardEngine
{
    // Indices 0..6: Player 1 (Bottom, left->right)
    // Index 7: Player 1 Lumbung (Right store)
    // Indices 8..14: Player 2 / AI (Top, right->left)
    // Index 15: Player 2 Lumbung (Left store)
    public int[] Pits { get; } = new int[16];
    public int CurrentPlayer { get; private set; } // 0=Bottom Player, 1=Top AI/P2
    public bool IsGameOver { get; private set; }
    public int LastSowedPit { get; private set; } = -1;

    public CongklakBoardEngine() => Reset();

    public void Reset(int seedsPerPit = 7)
    {
        for (int i = 0; i < 16; i++)
            Pits[i] = (i == 7 || i == 15) ? 0 : seedsPerPit;
        CurrentPlayer = 0;
        IsGameOver = false;
        LastSowedPit = -1;
    }

    public bool CanPlayPit(int pitIndex)
    {
        if (IsGameOver) return false;
        if (CurrentPlayer == 0) return pitIndex is >= 0 and <= 6 && Pits[pitIndex] > 0;
        return pitIndex is >= 8 and <= 14 && Pits[pitIndex] > 0;
    }

    public (bool Moved, bool ExtraTurn, bool Captured) PlayPit(int pitIndex)
    {
        if (!CanPlayPit(pitIndex)) return (false, false, false);

        int hand = Pits[pitIndex];
        Pits[pitIndex] = 0;
        int pos = pitIndex;
        int ownStore = CurrentPlayer == 0 ? 7 : 15;
        int oppStore = CurrentPlayer == 0 ? 15 : 7;

        while (hand > 0)
        {
            pos = (pos + 1) % 16;
            if (pos == oppStore) continue;
            Pits[pos]++;
            hand--;
        }
        LastSowedPit = pos;

        bool extraTurn = pos == ownStore;
        bool captured = false;

        // Nembak (capture opposite pit when landing in an empty own small pit)
        bool landedOwnSide = CurrentPlayer == 0 ? (pos is >= 0 and <= 6) : (pos is >= 8 and <= 14);
        if (!extraTurn && landedOwnSide && Pits[pos] == 1)
        {
            int opposite = 14 - pos;
            if (Pits[opposite] > 0)
            {
                Pits[ownStore] += Pits[opposite] + 1;
                Pits[opposite] = 0;
                Pits[pos] = 0;
                captured = true;
            }
        }

        CheckGameOver();
        if (!IsGameOver && !extraTurn)
        {
            CurrentPlayer = 1 - CurrentPlayer;
            // Skip turn if next player has no seeds
            if (!HasMoves(CurrentPlayer)) CurrentPlayer = 1 - CurrentPlayer;
        }

        return (true, extraTurn, captured);
    }

    public int ChooseBestAiPit()
    {
        int best = -1;
        int bestScore = -1;
        for (int i = 8; i <= 14; i++)
        {
            if (Pits[i] <= 0) continue;
            int land = (i + Pits[i]) % 16;
            int score = Pits[i] + (land == 15 ? 40 : 0);
            if (score > bestScore) { bestScore = score; best = i; }
        }
        return best;
    }

    private bool HasMoves(int player)
    {
        int start = player == 0 ? 0 : 8;
        for (int i = start; i < start + 7; i++) if (Pits[i] > 0) return true;
        return false;
    }

    private void CheckGameOver()
    {
        bool p0Has = HasMoves(0);
        bool p1Has = HasMoves(1);
        if (!p0Has && !p1Has)
        {
            IsGameOver = true;
            return;
        }
        if (!p0Has || !p1Has)
        {
            for (int i = 0; i <= 6; i++) { Pits[7] += Pits[i]; Pits[i] = 0; }
            for (int i = 8; i <= 14; i++) { Pits[15] += Pits[i]; Pits[i] = 0; }
            IsGameOver = true;
        }
    }
}

/// <summary>
/// Lapangan Nusantara: Playable Congklak, Layang-Layang (using child's custom painted sail!),
/// Gasing Nusantara spinning contest, and Engklek hopscotch.
/// </summary>
public sealed class TraditionalGamesScene : IKreasikuScene
{
    public StudioKind Kind => StudioKind.LapanganNusantara;
    public int SelectedSubOption { get; private set; } // 0=Congklak, 1=Layang-Layang, 2=Gasing, 3=Engklek

    private readonly CongklakBoardEngine _congklak = new();
    private float _aiDelay;

    // Layang-Layang state
    private Vector2 _kitePos = new(600, 260);
    private Texture2D? _kiteSailArt;
    private int _kiteStars;
    private Vector2 _starTarget = new(820, 220);

    // Gasing state
    private float _gasingSpin = 8f;
    private float _gasingAngle;
    private Vector2 _gasingPos = new(600, 410);

    // Engklek state
    private int _engklekTile;
    private float _hopAnim;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        _kiteSailArt = ctx.Repository.LoadCreationTexture(ctx.Repository.Profile.ActiveKiteArtCreationId);
        if (_kiteSailArt is null)
        {
            var any = ctx.Repository.Creations.FirstOrDefault(c => c.ReusableAs.Contains("kite_sail"));
            if (any is not null) _kiteSailArt = ctx.Repository.LoadCreationTexture(any.Id);
        }
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Congklak", "Congklak Board", "#9A5B25"),
        new(1, "Layang-Layang", "Nusantara Kite", "#2A82D9"),
        new(2, "Gasing Putar", "Spinning Gasing", "#E55A43"),
        new(3, "Engklek", "Hopscotch", "#1D9A72")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 3);
        ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.7f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        switch (SelectedSubOption)
        {
            case 0:
                _congklak.Reset();
                ctx.Audio.PlaySfx(UiSfxKind.SeedDrop, 0.7f);
                break;
            case 1:
                _kitePos.Y = MathF.Max(110f, _kitePos.Y - 75f);
                ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.65f);
                break;
            case 2:
                _gasingSpin = 28f;
                ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.65f);
                ctx.Vfx.SpawnSparkles(_gasingPos, Color.FromHex("#F4A226"), 20);
                ctx.Repository.AwardCreativeStars(3, "nusantara");
                break;
            default:
                _engklekTile = (_engklekTile + 1) % 8;
                _hopAnim = 1f;
                ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.75f, 1.15f);
                ctx.Repository.AwardCreativeStars(2, "nusantara");
                break;
        }
    }

    public void Clear(SceneRuntimeContext ctx) => _congklak.Reset();

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        var m = input.MousePosition;
        switch (SelectedSubOption)
        {
            case 0: // Congklak
                if (_congklak.CurrentPlayer == 1 && !_congklak.IsGameOver)
                {
                    _aiDelay += dt;
                    if (_aiDelay >= 0.65f)
                    {
                        _aiDelay = 0f;
                        int aiPit = _congklak.ChooseBestAiPit();
                        if (aiPit >= 0)
                        {
                            _congklak.PlayPit(aiPit);
                            ctx.Audio.PlaySfx(UiSfxKind.SeedDrop, 0.65f, 0.9f);
                        }
                    }
                }
                else if (input.IsPressed(MouseButton.Left))
                {
                    for (int i = 0; i <= 6; i++)
                    {
                        var center = GetCongklakPitPos(ctx, i);
                        if (Vector2.Distance(m, center) <= 40f && _congklak.CanPlayPit(i))
                        {
                            var (_, extra, cap) = _congklak.PlayPit(i);
                            ctx.Audio.PlaySfx(extra || cap ? UiSfxKind.Sparkle : UiSfxKind.SeedDrop, 0.75f);
                            ctx.Vfx.SpawnSparkles(center, Color.FromHex("#F4A226"), extra ? 20 : 10);
                            if (extra || _congklak.IsGameOver)
                                ctx.Repository.AwardCreativeStars(3, "nusantara");
                            break;
                        }
                    }
                }
                break;

            case 1: // Layang-Layang
                if (input.IsDown(MouseButton.Left))
                    _kitePos = Vector2.Lerp(_kitePos, new Vector2(Math.Clamp(m.X, 160, ctx.Width - 160), Math.Clamp(m.Y, 90, ctx.Height * 0.62f)), MathF.Min(1f, dt * 6f));
                else
                    _kitePos.Y = MathF.Min(ctx.Height * 0.56f, _kitePos.Y + MathF.Sin((float)totalTime * 2f) * 18f * dt);

                if (Vector2.Distance(_kitePos, _starTarget) < 58f)
                {
                    _kiteStars++;
                    ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.8f);
                    ctx.Vfx.SpawnSparkles(_starTarget, Color.FromHex("#F7D154"), 18);
                    ctx.Repository.AwardCreativeStars(2, "nusantara");
                    _starTarget = new Vector2(220 + ((_kiteStars * 197) % (ctx.Width - 440)), 110 + ((_kiteStars * 83) % 240));
                }
                break;

            case 2: // Gasing
                _gasingAngle += _gasingSpin * dt;
                _gasingSpin = MathF.Max(1.8f, _gasingSpin - dt * 2.4f);
                _gasingPos = new Vector2(ctx.Width * 0.5f + MathF.Cos((float)totalTime * 2.4f) * (_gasingSpin * 3.5f),
                    ctx.Height * 0.52f + MathF.Sin((float)totalTime * 3.1f) * (_gasingSpin * 2.1f));
                if (input.IsPressed(MouseButton.Left)) TriggerPrimaryAction(ctx);
                break;

            default: // Engklek
                _hopAnim = MathF.Max(0f, _hopAnim - dt * 3.2f);
                if (input.IsPressed(MouseButton.Left)) TriggerPrimaryAction(ctx);
                break;
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        if (SelectedSubOption == 0) DrawCongklak(ctx, batch);
        else if (SelectedSubOption == 1) DrawKite(ctx, batch, totalTime);
        else if (SelectedSubOption == 2) DrawGasing(ctx, batch, totalTime);
        else DrawEngklek(ctx, batch);
    }

    private void DrawCongklak(SceneRuntimeContext ctx, SpriteBatch batch)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#F5EFE4"), 0f);
        // Carved Javanese Wooden Congklak Board
        var board = new Rect(105, 195, ctx.Width - 210, 355);
        batch.FillRect(new Rect(board.X + 8, board.Y + 12, board.Width, board.Height), Color.FromHex("#3A2414").WithAlpha(0.18f), 0.04f);
        batch.FillRect(board, Color.FromHex("#8C5328"), 0.06f);
        batch.DrawRect(board, Color.FromHex("#D49B4B"), 5f, 0.07f);

        // Two Lumbung stores (15=Left AI, 7=Right Player)
        DrawLumbung(batch, new Vector2(185, 372), _congklak.Pits[15], Color.FromHex("#E85583"), "AI");
        DrawLumbung(batch, new Vector2(ctx.Width - 185, 372), _congklak.Pits[7], Color.FromHex("#1D9A72"), ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "KAMU" : "YOU");

        for (int i = 0; i < 15; i++)
        {
            if (i == 7) continue;
            var p = GetCongklakPitPos(ctx, i);
            bool playable = _congklak.CanPlayPit(i) && _congklak.CurrentPlayer == 0;
            batch.FillCircle(p, 41f, playable ? Color.FromHex("#F4A226") : Color.FromHex("#6B3B1B"), 0.09f);
            batch.FillCircle(p, 35f, Color.FromHex("#4E2A12"), 0.10f);

            int count = _congklak.Pits[i];
            int show = Math.Min(count, 10);
            for (int s = 0; s < show; s++)
            {
                float a = s * MathF.Tau / Math.Max(1, show);
                float r = show == 1 ? 0f : 14f;
                batch.FillCircle(p + new Vector2(MathF.Cos(a) * r, MathF.Sin(a) * r), 6.5f,
                    s % 2 == 0 ? Color.FromHex("#F7D154") : Color.FromHex("#FFF7DC"), 0.12f);
            }
            string txt = count.ToString();
            var ts = BitmapFont.Default.MeasureString(txt, 1.5f);
            batch.DrawString(BitmapFont.Default, txt, p + new Vector2(-ts.X * 0.5f, i <= 6 ? 48f : -62f), Color.FromHex("#FFFDF8"), 1.5f, 0.15f);
        }

        string turn = _congklak.IsGameOver
            ? (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? $"Selesai! Skormu {_congklak.Pits[7]} vs {_congklak.Pits[15]} — Klik Main Ulang!" : $"Finished! Score {_congklak.Pits[7]} vs {_congklak.Pits[15]} — Click Reset!")
            : (_congklak.CurrentPlayer == 0
                ? (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Giliranmu! Klik salah satu lubang bawah untuk menebar biji congklak." : "Your turn! Click any bottom pit to sow the Congklak seeds.")
                : (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Jaka sedang memikirkan langkah..." : "Jaka is choosing a move..."));
        var tsz = BitmapFont.Default.MeasureString(turn, 1.45f);
        batch.DrawString(BitmapFont.Default, turn, new Vector2((ctx.Width - tsz.X) * 0.5f, 122f), Color.FromHex("#231B15"), 1.45f, 0.20f);
    }

    private static void DrawLumbung(SpriteBatch batch, Vector2 pos, int count, Color ring, string title)
    {
        batch.FillCircle(pos, 64f, ring, 0.09f);
        batch.FillCircle(pos, 55f, Color.FromHex("#4E2A12"), 0.10f);
        string txt = count.ToString();
        var s = BitmapFont.Default.MeasureString(txt, 2.4f);
        batch.DrawString(BitmapFont.Default, txt, pos - s * 0.5f, Color.FromHex("#FFFDF8"), 2.4f, 0.14f);
        var ls = BitmapFont.Default.MeasureString(title, 1.3f);
        batch.DrawString(BitmapFont.Default, title, pos + new Vector2(-ls.X * 0.5f, 74f), Color.FromHex("#FFFDF8"), 1.3f, 0.14f);
    }

    private static Vector2 GetCongklakPitPos(SceneRuntimeContext ctx, int pitIndex)
    {
        float startX = 292f;
        float spacing = (ctx.Width - 584f) / 6f;
        if (pitIndex <= 6)
            return new Vector2(startX + pitIndex * spacing, 448f);
        int topCol = 14 - pitIndex; // 14=leftmost, 8=rightmost
        return new Vector2(startX + topCol * spacing, 294f);
    }

    private void DrawKite(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Sunlit Sky + Emerald Sawah hills
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#9FD9FA"), 0f);
        batch.FillCircle(new Vector2(ctx.Width - 130, 96), 46f, Color.FromHex("#FDE68A"), 0.02f);
        batch.FillRect(new Rect(0, ctx.Height * 0.72f, ctx.Width, ctx.Height * 0.28f), Color.FromHex("#5CB85C"), 0.04f);

        // Kite string from Jaka's hand on the ground
        var hand = new Vector2(ctx.Width * 0.5f, ctx.Height - 20f);
        batch.DrawLine(hand, _kitePos, Color.FromHex("#FFFDF8"), 3f, 0.10f);

        // Waving ribbon tail
        var prev = _kitePos + new Vector2(0, 68);
        Color[] bows = [Color.FromHex("#E55A43"), Color.FromHex("#F4A226"), Color.FromHex("#1D9A72"), Color.FromHex("#E85583")];
        for (int i = 1; i <= 6; i++)
        {
            var next = prev + new Vector2(MathF.Sin((float)totalTime * 5f + i * 0.8f) * 18f, 28f);
            batch.DrawLine(prev, next, Color.FromHex("#FFFDF8"), 3f, 0.12f);
            batch.FillCircle(next, 8f, bows[i % bows.Length], 0.13f);
            prev = next;
        }

        // Diamond Layang-Layang Frame
        var top = _kitePos + new Vector2(0, -68);
        var bot = _kitePos + new Vector2(0, 68);
        var lft = _kitePos + new Vector2(-56, -8);
        var rgt = _kitePos + new Vector2(56, -8);
        batch.FillTriangle(top, lft, rgt, ctx.SelectedColor, 0.15f);
        batch.FillTriangle(bot, lft, rgt, Color.Lerp(ctx.SelectedColor, Color.FromHex("#F4A226"), 0.4f), 0.15f);
        if (_kiteSailArt is not null)
            batch.Draw(new TextureRegion(_kiteSailArt), new Rect(_kitePos.X - 30, _kitePos.Y - 30, 60, 56), Color.White, 0.16f);
        batch.DrawLine(top, bot, Color.FromHex("#785233"), 4f, 0.17f);
        batch.DrawLine(lft, rgt, Color.FromHex("#785233"), 4f, 0.17f);

        // Collectible Star in sky
        float pulse = 20f + MathF.Sin((float)totalTime * 6f) * 4f;
        batch.FillCircle(_starTarget, pulse, Color.FromHex("#F7D154"), 0.18f);
        batch.FillCircle(_starTarget, pulse * 0.5f, Color.White, 0.19f);

        string hud = ctx.Localization.CurrentLanguage == AppLanguage.Indonesian
            ? $"Bintang Langit: {_kiteStars}  |  Gerakkan mouse / klik tahan untuk menerbangkan layang-layang!"
            : $"Sky Stars: {_kiteStars}  |  Hold & move mouse to glide your kite!";
        batch.DrawString(BitmapFont.Default, hud, new Vector2(40, 32), Color.FromHex("#231B15"), 1.5f, 0.25f);
    }

    private void DrawGasing(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#F5EADB"), 0f);
        var arena = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.52f);
        batch.FillCircle(arena, 255f, Color.FromHex("#D6B68F"), 0.04f);
        batch.FillCircle(arena, 232f, Color.FromHex("#EFE2CE"), 0.05f);
        batch.DrawCircle(arena, 160f, Color.FromHex("#E55A43").WithAlpha(0.35f), 4f, 0.06f);

        // Spinning motion rings
        batch.DrawCircle(_gasingPos, 66f, ctx.SelectedColor.WithAlpha(0.35f), 5f, 0.12f);
        batch.FillCircle(_gasingPos, 54f, ctx.SelectedColor, 0.14f);
        for (int i = 0; i < 6; i++)
        {
            float a = _gasingAngle + i * MathF.Tau / 6f;
            batch.DrawLine(_gasingPos, _gasingPos + new Vector2(MathF.Cos(a) * 46f, MathF.Sin(a) * 46f), Color.FromHex("#F7D154"), 6f, 0.16f);
        }
        batch.FillCircle(_gasingPos, 14f, Color.FromHex("#785233"), 0.18f);
        string msg = ctx.Localization.CurrentLanguage == AppLanguage.Indonesian
            ? $"Putaran Gasing: {_gasingSpin:F1}x — Klik arena untuk memutar lebih kencang!"
            : $"Gasing Spin: {_gasingSpin:F1}x — Click arena to spin faster!";
        batch.DrawString(BitmapFont.Default, msg, new Vector2(40, 34), Color.FromHex("#231B15"), 1.5f, 0.25f);
    }

    private void DrawEngklek(SceneRuntimeContext ctx, SpriteBatch batch)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#EFE7D6"), 0f);
        (float X, float Y)[] tiles =
        [
            (0.50f, 0.82f), (0.50f, 0.69f), (0.50f, 0.56f),
            (0.41f, 0.43f), (0.59f, 0.43f), (0.50f, 0.30f),
            (0.41f, 0.18f), (0.59f, 0.18f)
        ];
        Color[] cols = [Color.FromHex("#FDE68A"), Color.FromHex("#FBCFE8"), Color.FromHex("#BAE6FD"), Color.FromHex("#BBF7D0")];
        for (int i = 0; i < tiles.Length; i++)
        {
            var r = new Rect(tiles[i].X * ctx.Width - 46, tiles[i].Y * ctx.Height - 40, 92, 80);
            batch.FillRect(r, i == _engklekTile ? Color.FromHex("#E55A43") : cols[i % cols.Length], 0.10f);
            batch.DrawRect(r, Color.FromHex("#231B15"), 4f, 0.12f);
            batch.DrawString(BitmapFont.Default, (i + 1).ToString(), r.Center - new Vector2(8, 10),
                i == _engklekTile ? Color.White : Color.FromHex("#231B15"), 2.0f, 0.14f);
        }
        var cur = tiles[_engklekTile];
        var jumper = new Vector2(cur.X * ctx.Width, cur.Y * ctx.Height - MathF.Sin(_hopAnim * MathF.PI) * 48f);
        batch.FillCircle(jumper, 22f, Color.FromHex("#2A82D9"), 0.20f);
        batch.FillCircle(jumper + new Vector2(-6, -6), 6f, Color.White.WithAlpha(0.6f), 0.21f);
    }
}
