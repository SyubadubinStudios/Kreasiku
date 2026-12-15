using Blitz.Net;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Audio;
using Kreasiku.Core.Localization;
using Kreasiku.Core.Models;
using Kreasiku.Core.Persistence;
using Kreasiku.Engine.Assets;
using Kreasiku.Engine.Canvas;
using Kreasiku.Engine.Vfx;

namespace Kreasiku.Engine.Scenes;

public sealed record SceneOptionDescriptor(int Index, string LabelId, string LabelEn, string AccentHex = "#E55A43");

public sealed class SceneRuntimeContext
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required KreasikuAssetCache Assets { get; init; }
    public required KreasikuVfxManager Vfx { get; init; }
    public required NusantaraAudioService Audio { get; init; }
    public required CreationRepository Repository { get; init; }
    public required LocalizationService Localization { get; init; }

    public Color SelectedColor { get; set; } = Color.FromHex("#E55A43");
    public BrushKind ActiveBrush { get; set; } = BrushKind.Marker;
    public StampKind ActiveStamp { get; set; } = StampKind.Flower;
    public int BrushSize { get; set; } = 12;
    public TimeOfDayMode TimeOfDay { get; set; } = TimeOfDayMode.PagiCerah;

    public required Action<StudioKind> RequestNavigate { get; init; }
    public required Action<string> RequestToast { get; init; }
    public required Action<string> RequestCompanionSpeech { get; init; }
}

public interface IKreasikuScene
{
    StudioKind Kind { get; }
    void OnEnter(SceneRuntimeContext ctx);
    void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime);
    void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime);
    IReadOnlyList<SceneOptionDescriptor> GetSubOptions();
    int SelectedSubOption { get; }
    void SelectSubOption(SceneRuntimeContext ctx, int index);
    void TriggerPrimaryAction(SceneRuntimeContext ctx);
    void Undo(SceneRuntimeContext ctx) { }
    void Redo(SceneRuntimeContext ctx) { }
    void Clear(SceneRuntimeContext ctx) { }
    Texture2D? CaptureArtworkTexture(Texture2D fallbackFramebuffer) => null;
    string[] GetReusableTags() => ["gallery_art", "playground_prop"];
    string? GetCustomCreationJson() => null;
}
