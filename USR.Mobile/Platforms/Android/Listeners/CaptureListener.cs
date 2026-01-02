using Android.Graphics;
using Com.Fingerprint.Algorithm;
using Com.Hfteco.Finger;
using USR.Mobile.Models;

namespace USR.Mobile.Platforms.Android.Listeners;

public class CaptureListener : Java.Lang.Object, IOnCaptureBytesListener
{
    private readonly TaskCompletionSource<FingerPrintCaptureResult> _tcs;
    private readonly int _nfiqThreshold;
    public event Func<string> _getFinger;
    public event Func<int> _getMemberId;
    private readonly FingerAlgAPI _fingerAlgApi = new FingerAlgAPI();

    public CaptureListener(TaskCompletionSource<FingerPrintCaptureResult> tcs, Func<string> getFinger, Func<int> getMemberId, int nfiqThreshold)
    {
        _tcs = tcs ?? throw new ArgumentNullException(nameof(tcs));
        _getFinger = getFinger ?? throw new ArgumentNullException(nameof(getFinger));
        _getMemberId = getMemberId ?? throw new ArgumentNullException(nameof(getMemberId));
        _nfiqThreshold = nfiqThreshold;
    }

    public void Capture(int resultCode, byte[] bytes, Bitmap bitmap, byte[] template)
    {
        Task.Run(() =>
        {
            try
            {
                if (resultCode != FingerSDK.ResultOk)
                {
                    SetResultOnMainThread(new FingerPrintCaptureResult
                    {
                        Success = false,
                        Code = resultCode,
                        Bitmap = bitmap,
                        FingerType = _getFinger(),
                        CaptureStatus = "ERROR",
                        Message = $"CODE: {resultCode}",
                        MemberId = _getMemberId()
                    });
                    return;
                }

                // Validate input
                if (bytes.Length == 0)
                    throw new ArgumentException("Captured bytes are null or empty.");
                MxImage image = FpImageUtils.DecodeBytes(bytes, _fingerAlgApi);

                /*
                // Decode and process image

                if (image == null || image.Data == null || !image.Data.Any())
                    throw new Exception("Failed to decode fingerprint image.");

                int nfiq = _fingerAlgApi.GetNFIQ(image.Data.ToArray(), image.Width, image.Height);
                int percent = _fingerAlgApi.GetFingerprintArea(image.Data.ToArray(), image.Width, image.Height);
                int quality = _fingerAlgApi.GetImageQuality(image.Data.ToArray(), image.Width, image.Height);

                int[] outIsoLen = new int[1];
                // Template and WSQ
                byte[] templateBytes = new byte[image.Data.Count * 8];
                int retIso = _fingerAlgApi.CreateTemplateISO2011(image.Data.ToArray(), image.Width, image.Height, templateBytes, true, outIsoLen);



                int[] outLen = new int[1];
                int retWsq = _fingerAlgApi.CompressWSQ(image.Data.ToArray(), image.Width, image.Height, 500, 10, compressedWsq, outLen);

                */
                var dataArr = image.Data.ToArray();
                int width = image.Width;
                int height = image.Height;
                int nfiq = 0, percent = 0, quality = 0, retIso = 0, retWsq = 0;
                int dataLen = image.Data.Count;
                int wsqBufferSize = image.Data.Count() * 8;
                int[] outIsoLen = new int[1], outLen = new int[1];
                byte[] templateBytes = new byte[dataLen * 8];
                byte[] compressedWsq = new byte[wsqBufferSize];

                Parallel.Invoke(
                    () => nfiq = _fingerAlgApi.GetNFIQ(dataArr, width, height),
                    () => percent = _fingerAlgApi.GetFingerprintArea(dataArr, width, height),
                    () => quality = _fingerAlgApi.GetImageQuality(dataArr, width, height),
                    () => retIso = _fingerAlgApi.CreateTemplateISO2011(dataArr, width, height, templateBytes, true, outIsoLen),
                    () => retWsq = _fingerAlgApi.CompressWSQ(dataArr, width, height, 500, 10, compressedWsq, outLen)
                );
                SetResultOnMainThread(new FingerPrintCaptureResult
                {
                    Success = true,
                    FingerType = _getFinger(),
                    NfiqScore = nfiq,
                    Message = nfiq < _nfiqThreshold ? "The quality inspection of the FingerPrint image has PASSED." : "The quality inspection of the FingerPrint image FAILS.",
                    Template = System.Text.Encoding.GetEncoding("ISO-8859-1").GetString(template),
                    Bitmap = bitmap,
                    CaptureStatus = "SUCCESS",
                    NfiqThreshold = _nfiqThreshold,
                    Area = percent,
                    Quality = quality,
                    MemberId = _getMemberId(),
                    FpImage = image,
                    Iso2011Template = templateBytes.Take(outIsoLen[0]).ToArray(),
                    WsqTemplate = compressedWsq.Take(outLen[0]).ToArray()
                });
            }
            catch (Exception ex)
            {
                SetResultOnMainThread(new FingerPrintCaptureResult
                {
                    Success = false,
                    Code = -1,
                    FingerType = _getFinger(),
                    Message = $"Processing error: {ex.Message}",
                    CaptureStatus = "ERROR",
                    NfiqThreshold = _nfiqThreshold,
                    MemberId = _getMemberId()
                });
            }
        });
    }

    private void SetResultOnMainThread(FingerPrintCaptureResult result)
    {
        MainThread.BeginInvokeOnMainThread(() => _tcs.TrySetResult(result));
    }
}