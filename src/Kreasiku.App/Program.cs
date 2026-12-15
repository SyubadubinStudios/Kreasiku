using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Blitz.Net.Audio.OpenAL;
using Kreasiku.UI;

namespace Kreasiku.App;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        string? screenshotDir = null;
        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], "--capture-screenshots", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                screenshotDir = args[i + 1];
        }

        Kreasiku.UI.App.ScreenshotOutputDir = screenshotDir;
        Kreasiku.UI.App.AudioOutputFactory = string.IsNullOrWhiteSpace(screenshotDir)
            ? mixer => OpenALAudioOutput.CreateOrFallback(mixer, log: null)
            : null;

        Kreasiku.UI.App.DesktopWindowFactory = mainView =>
        {
            WindowIcon? icon = null;
            var iconUri = new Uri("avares://Kreasiku.UI/Assets/Art/kreasiku.ico");
            if (AssetLoader.Exists(iconUri))
            {
                using var s = AssetLoader.Open(iconUri);
                icon = new WindowIcon(s);
            }

            return new Window
            {
                Title = "Kreasiku: Dunia Imajinasi Anak Nusantara — Syubadubin Studios",
                Icon = icon,
                Width = 1440,
                Height = 900,
                MinWidth = 1040,
                MinHeight = 680,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = mainView
            };
        };

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<Kreasiku.UI.App>()
            .UsePlatformDetect()
            .LogToTrace();
}
