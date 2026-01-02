using Android.Graphics;
using Com.Fingerprint.Algorithm;
using Com.Hfteco.Finger;
using USR.Mobile.Models;

namespace USR.Mobile.Platforms.Android.Listeners;

public partial class OnSearchListener : Java.Lang.Object, IOnCaptureBytesListener
{
    private readonly TaskCompletionSource<FingerPrintCaptureResult> _tcs;
    private readonly IDictionary<string, string> _FingerPrintDatabase;
    private readonly int _nfiqThreshold;
    public event Func<string> _getUserId;
    public OnSearchListener(TaskCompletionSource<FingerPrintCaptureResult> tcs, IDictionary<string, string> FingerPrintDatabase, int nfiqThreshold, Func<string> getUserId)
    {
        _tcs = tcs ?? throw new ArgumentNullException(nameof(tcs));
        _FingerPrintDatabase = FingerPrintDatabase ?? throw new ArgumentNullException(nameof(FingerPrintDatabase));
        _nfiqThreshold = nfiqThreshold;
        _getUserId = getUserId ?? throw new ArgumentNullException(nameof(getUserId));
    }
    public void Capture(int resultCode, byte[]? bytes, Bitmap bitmap, byte[] template)
    {

        try
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                string captureStatus = "";
                if (resultCode == FingerSDK.ResultOk)
                {
                    try
                    {
                        string templateString = System.Text.Encoding.GetEncoding("ISO-8859-1").GetString(template);

                        var _fingerAlgApi = new FingerAlgAPI();
                        // NFIQ quality check
                        MxImage image = FpImageUtils.DecodeBytes(bytes, _fingerAlgApi);

                        int nfiq = _fingerAlgApi.GetNFIQ(image.Data.ToArray(), image.Width, image.Height);

                        string qualityMessage = nfiq < _nfiqThreshold
                            ? "The quality inspection of the FingerPrint image has PASSED."
                            : "The quality inspection of the FingerPrint image FAILS.";

                        captureStatus = $"CAPTURE SUCCESS\n nfiq = {nfiq}\n{qualityMessage}";
                        string userId = _getUserId();
                        if (nfiq < _nfiqThreshold)
                        {
                            if (!string.IsNullOrEmpty(userId))
                            {
                                _FingerPrintDatabase[userId] = templateString;
                            }
                        }



                        _tcs.TrySetResult(new FingerPrintCaptureResult
                        {
                            Success = true,
                            NfiqScore = nfiq,
                            Message = qualityMessage,
                            Template = templateString,
                            Bitmap = bitmap,
                            CaptureStatus = captureStatus

                        });
                    }
                    catch (Exception ex)
                    {
                        captureStatus = $"Error processing capture: {ex.Message}";
                        _tcs.TrySetResult(new FingerPrintCaptureResult
                        {
                            Success = false,
                            Code = -1,
                            Message = $"Processing error: {ex.Message}",
                            CaptureStatus = captureStatus
                        });
                    }
                }
                else
                {
                    //  UserDialogs.Instance.AlertAsync($"[capture] Failed CODE: {resultCode}", "INIT FAIL", "ok");


                    captureStatus = $"[CAPTURE ERROR] Failed CODE: {resultCode}";
                    _tcs.TrySetResult(new FingerPrintCaptureResult
                    {
                        Success = false,
                        Code = resultCode,
                        Bitmap = bitmap,
                        CaptureStatus = captureStatus
                    });
                }


            });

        }
        catch (Exception ex)
        {
            _tcs.TrySetResult(new FingerPrintCaptureResult
            {
                Success = false,
                Code = -2,
                Message = $"Unexpected error: {ex.Message}",
                CaptureStatus = "CAPTURE ERROR"
            });
        }
    }

}