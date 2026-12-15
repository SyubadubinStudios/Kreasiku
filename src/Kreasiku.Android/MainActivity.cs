using Android.App;
using Android.Content.PM;
using Android.OS;
using Blitz.Net.Android;

namespace Kreasiku.Android;

[Activity(
    Label = "Kreasiku",
    MainLauncher = true,
    Theme = "@style/KreasikuTheme",
    Icon = "@mipmap/ic_launcher",
    RoundIcon = "@mipmap/ic_launcher_round",
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
public sealed class MainActivity : BlitzActivity<Kreasiku.UI.App>
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        Kreasiku.UI.App.AudioOutputFactory = mixer => AndroidAudioOutput.CreateOrFallback(mixer);
        Kreasiku.UI.App.CustomStorageRoot = Path.Combine(
            FilesDir?.AbsolutePath ?? System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal),
            "Kreasiku");

        base.OnCreate(savedInstanceState);
    }
}
