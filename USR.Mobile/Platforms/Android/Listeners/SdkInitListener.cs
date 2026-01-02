using Com.Hfteco.Finger;
using USR.Mobile.Models;

namespace USR.Mobile.Platforms.Android.Listeners;

public partial class SdkInitListener : Java.Lang.Object, IOnSdkInitListener
{
    private readonly TaskCompletionSource<FingerPrintInitResult> _tcs;
    public SdkInitListener(TaskCompletionSource<FingerPrintInitResult> tcs)
    {
        _tcs = tcs ?? throw new ArgumentNullException(nameof(tcs));
    }

    public void InitResult(int resultCode, string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {

            if (resultCode != FingerSDK.ResultOk)
            {
                _tcs.TrySetResult(new FingerPrintInitResult()
                {
                    Message = message,
                    Success = false,
                    Code = resultCode
                });

            }
            else
            {
                _tcs.TrySetResult(new FingerPrintInitResult()
                {
                    Message = message,
                    Success = true,
                    Code = resultCode
                });
            }
        });
    }
}