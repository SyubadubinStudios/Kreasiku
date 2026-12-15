using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Blitz.Net.Audio;
using Kreasiku.UI.Views;

namespace Kreasiku.UI;

public sealed class App : Application
{
    public static Func<AudioMixer, IAudioOutput>? AudioOutputFactory { get; set; }
    public static Func<MainView, Window>? DesktopWindowFactory { get; set; }
    public static string? ScreenshotOutputDir { get; set; }
    public static string? CustomStorageRoot { get; set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var mainView = new MainView(AudioOutputFactory, CustomStorageRoot);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var win = DesktopWindowFactory is not null
                ? DesktopWindowFactory(mainView)
                : new Window
                {
                    Title = "Kreasiku: Dunia Imajinasi Anak Nusantara — Syubadubin Studios",
                    Width = 1440,
                    Height = 900,
                    MinWidth = 1024,
                    MinHeight = 680,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    Content = mainView
                };

            win.Closed += (_, _) => mainView.Shutdown();
            if (!string.IsNullOrWhiteSpace(ScreenshotOutputDir))
            {
                win.Opened += async (_, _) =>
                {
                    await mainView.RunAutomatedScreenshotCaptureAsync(win, ScreenshotOutputDir!);
                    win.Close();
                };
            }
            desktop.MainWindow = win;
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView = mainView;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
