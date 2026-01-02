using Android.App;
using Android.OS;
using Android.Runtime;
using AndroidX.Core.App;

namespace USR.Mobile
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership): base(handle, ownership)
        {
            Microsoft.Maui.ApplicationModel.Platform.Init(Current);
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
      
    }
}
