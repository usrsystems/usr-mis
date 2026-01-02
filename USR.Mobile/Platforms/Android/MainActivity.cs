using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.Content;
using System.Reactive;
using USR.Mobile.Platforms.Android;
using static Android.Renderscripts.ScriptGroup;

namespace USR.Mobile
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, 
        ConfigurationChanges = ConfigChanges.ScreenSize | 
        ConfigChanges.Orientation | ConfigChanges.UiMode | 
        ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | 
        ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
        }
        private void StartBackgroundService()
        {
            var context = Platform.CurrentActivity ?? Platform.AppContext;
            var intent = new Intent(context, typeof(BackgroundWorkerService));
            intent.SetAction("START_SERVICE");

            if (Build.VERSION.SdkInt >= BuildVersionCodes.S) // Android 12+
            {
                if (Platform.CurrentActivity != null)
                {
                    context.StartForegroundService(intent);
                }
                else
                {
                    Console.WriteLine("App is in background. Cannot start foreground service.");
                }
            }
            else
            {
                context.StartService(intent);
            }
        }
    }
}
