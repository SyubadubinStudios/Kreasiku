using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Audio;
using Kreasiku.Core.Catalog;
using Kreasiku.Core.Localization;
using Kreasiku.Core.Models;
using Kreasiku.Core.Persistence;
using Kreasiku.Core.Services;
using Kreasiku.Engine;
using Kreasiku.Engine.Canvas;
using Kreasiku.Engine.Scenes;
using Xunit;

namespace Kreasiku.Tests;

public sealed class KreasikuTests
{
    [Fact]
    public void Localization_SupportsIndonesianAndEnglishWithCreatorCredits()
    {
        var loc = new LocalizationService();
        Assert.Equal(AppLanguage.Indonesian, loc.CurrentLanguage);
        Assert.Contains("Ariana Mischa Fadhila", loc.T("app.credit.line"));
        Assert.Contains("Syubadubin Studios", loc.T("app.credit.line"));

        loc.ToggleLanguage();
        Assert.Equal(AppLanguage.English, loc.CurrentLanguage);
        Assert.Contains("Ariana Mischa Fadhila", loc.T("app.credit.line"));
        Assert.Contains("Syubadubin Studios", loc.T("app.credit.line"));
        Assert.NotEqual("studio.lukis.title", loc.T("studio.lukis.title"));
    }

    [Fact]
    public void KampungCatalog_ContainsAll15OpenStudiosAnd5Companions()
    {
        Assert.Equal(15, KampungCatalog.Studios.Count);
        Assert.Equal(5, KampungCatalog.Companions.Count);
        Assert.Equal(10, KampungCatalog.Achievements.Count);
        Assert.Equal(15, KampungCatalog.Studios.Select(s => s.Id).Distinct().Count());
        Assert.All(KampungCatalog.Studios, s =>
        {
            Assert.InRange(s.MapX, 0.05f, 0.95f);
            Assert.InRange(s.MapY, 0.05f, 0.95f);
        });
    }

    [Fact]
    public void PooledRasterCanvas_StrokeUndoRedoAndFloodFillWorkCorrectly()
    {
        var canvas = new PooledRasterCanvas(160, 120, Color.FromHex("#FFFDF8"));
        uint bgPixel = canvas.Texture.GetPixel(10, 10);

        canvas.BeginStrokeSnapshot();
        canvas.DrawStrokeSegment(20, 20, 60, 20, BrushKind.Marker, Color.FromHex("#E55A43"), 6);
        uint paintedPixel = canvas.Texture.GetPixel(40, 20);
        Assert.NotEqual(bgPixel, paintedPixel);

        Assert.True(canvas.Undo());
        Assert.Equal(bgPixel, canvas.Texture.GetPixel(40, 20));

        Assert.True(canvas.Redo());
        Assert.Equal(paintedPixel, canvas.Texture.GetPixel(40, 20));

        // Flood fill empty corner region
        var fillColor = Color.FromHex("#1D9A72");
        Assert.True(canvas.FloodFill(5, 5, fillColor));
        Assert.Equal(fillColor.Premultiplied(), canvas.Texture.GetPixel(5, 5));
    }

    [Fact]
    public void CongklakBoardEngine_ConservesSeedsAndGrantsExtraTurnOnLumbung()
    {
        var board = new CongklakBoardEngine();
        Assert.Equal(98, board.Pits.Sum());

        // Pit 0 has 7 seeds -> lands directly in pit 7 (Player 0's lumbung!) -> Extra Turn!
        var (moved, extraTurn, _) = board.PlayPit(0);
        Assert.True(moved);
        Assert.True(extraTurn);
        Assert.Equal(0, board.CurrentPlayer);
        Assert.Equal(1, board.Pits[7]);
        Assert.Equal(98, board.Pits.Sum());

        // Pit 1 now has 8 seeds -> wraps past lumbung to opponent side -> switches turn
        var (moved2, extraTurn2, _) = board.PlayPit(1);
        Assert.True(moved2);
        Assert.False(extraTurn2);
        Assert.Equal(1, board.CurrentPlayer);
        Assert.Equal(98, board.Pits.Sum());
    }

    [Fact]
    public void NusantaraAudioService_SynthesizesAllInstrumentsHeadless()
    {
        using var audio = new NusantaraAudioService();
        foreach (var inst in Enum.GetValues<InstrumentKind>())
        {
            var clip = audio.GetOrSynthesizeNote(inst, 2);
            Assert.True(clip.FrameCount > 1000, $"Expected audible frames for {inst}");
            Assert.True(clip.Peak() > 0.1f, $"Expected non-silent audio for {inst}");
        }
    }

    [Fact]
    public void CreationRepository_SavesReloadsAndBridgesCrossGameCreation()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"kreasiku_test_{Guid.NewGuid():N}");
        try
        {
            var repo = new CreationRepository(tempDir);
            var tex = new Texture2D(64, 48);
            tex.Clear(Color.FromHex("#F4A226"));

            var rec = repo.SaveTextureCreation(
                "Batik Pelangi Test",
                StudioKind.SanggarBudaya,
                "batik",
                tex,
                ["doll_fabric", "kite_sail", "gallery_art"]);

            Assert.True(File.Exists(repo.GetAssetFullPath(rec)));
            Assert.True(File.Exists(repo.GetThumbnailFullPath(rec)));
            Assert.Equal(rec.Id, repo.Profile.ActiveFabricCreationId);
            Assert.Equal(rec.Id, repo.Profile.ActiveKiteArtCreationId);
            Assert.Contains("budaya", repo.Profile.UnlockedAchievements);

            // Reload from disk
            var repo2 = new CreationRepository(tempDir);
            Assert.Single(repo2.Creations);
            var loadedTex = repo2.LoadCreationTexture(rec.Id);
            Assert.NotNull(loadedTex);
            Assert.Equal(64, loadedTex!.Width);
            Assert.Equal(48, loadedTex.Height);

            // Parent export gating
            repo2.Profile.Settings.AllowExport = false;
            Assert.Null(repo2.ExportCreationPng(rec.Id, Path.Combine(tempDir, "exports")));
            repo2.Profile.Settings.AllowExport = true;
            var exported = repo2.ExportCreationPng(rec.Id, Path.Combine(tempDir, "exports"));
            Assert.NotNull(exported);
            Assert.True(File.Exists(exported!));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void ParentGateService_VerifiesMathChallenge()
    {
        var gate = new ParentGateService();
        var challenge = gate.CreateChallenge();
        Assert.True(ParentGateService.Verify(challenge, challenge.ExpectedAnswer.ToString()));
        Assert.False(ParentGateService.Verify(challenge, (challenge.ExpectedAnswer + 1).ToString()));
        Assert.False(ParentGateService.Verify(challenge, "abc"));
    }

    [Fact]
    public void KreasikuBlitzGame_HeadlessNavigationAcrossAllScenesSucceeds()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"kreasiku_game_{Guid.NewGuid():N}");
        try
        {
            using var audio = new NusantaraAudioService();
            var repo = new CreationRepository(tempDir);
            var loc = new LocalizationService();
            using var game = new KreasikuBlitzGame(audio, repo, loc);

            foreach (var kind in Enum.GetValues<StudioKind>())
            {
                if (kind == StudioKind.GaleriKarya) continue;
                game.NavigateTo(kind);
                game.TriggerPrimaryAction();
                game.RunHeadless(frames: 4, frameSeconds: 1.0 / 60.0);
            }

            Assert.True(repo.Profile.CreativeStars > 0);
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }
}
