using Com.Fingerprint.Algorithm;
using Com.Hfteco.Finger;
using SkiaSharp;
using System.Collections.ObjectModel;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Platforms.Android.Listeners;

namespace USR.Mobile.Services
{

    public class FingerPrintService : IFingerPrintService
    {
        private TaskCompletionSource<FingerPrintCaptureResult> _captureTcs;

        private FingerSDK _fingerSdk;

        private readonly FingerAlgAPI _fingerAlgApi = new FingerAlgAPI();
        public FingerPrintService()
        {
           // _fingerAlgApi = new FingerAlgAPI();
        }

        public ObservableCollection<FingerPrintTemplate> Templates { get; } = new();
        public async Task<FingerPrintCaptureResult> Capture(string finger, int memberId, int lfdLevel, int nfiqLevel, bool latent)
        {
            _captureTcs = new TaskCompletionSource<FingerPrintCaptureResult>();
            var template = FingerSDK.TEMPLEATES.Values().FirstOrDefault(t => t == FingerSDK.TEMPLEATES.Iso1979422011);
            if (template == null)
            {
                return new FingerPrintCaptureResult { Success = false, ErrorCode = -1 };
            }
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                var captureListener = new CaptureListener(_captureTcs, () => finger, () => memberId, nfiqThreshold: 3);
                try
                {
                    _fingerSdk.CaptureBytes(template, lfdLevel, nfiqLevel, latent, captureListener);
                }
                catch (Exception ex)
                {
                    _captureTcs.SetException(ex);
                }
            });
            var c = await _captureTcs.Task;
            return c;
        }

        public int CheckNfiqLevel(byte[] rawBytes)
        {
            if (_fingerSdk?.FingerAlgAPI == null)
                return -1;

            var img = FpImageUtils.DecodeBytes(rawBytes, _fingerAlgApi);
            return _fingerAlgApi.GetNFIQ(img.Data.ToArray(), img.Width, img.Height);
        }

        public async Task<MxImage> DecodeBytesAsync(byte[] fingerprintData)
        {
            var isWsq = FpImageUtils.IsWSQ(fingerprintData);
            if (isWsq)
                return FpImageUtils.DecodeWSQ(fingerprintData, _fingerAlgApi);

            var isFIR = FpImageUtils.IsFIR(fingerprintData);
            if (isFIR)
                return FpImageUtils.DecodeFIR(fingerprintData, _fingerAlgApi);

            var isImage = FpImageUtils.IsImage(fingerprintData);
            if (isImage)
                return FpImageUtils.DecodeImage(fingerprintData);

            return FpImageUtils.DecodeBytes(fingerprintData, _fingerAlgApi);

        }

        public byte[] GenerateBmp(MxImage image)
        {
            try
            {


                if (image == null)
                    throw new ArgumentNullException(nameof(image), "Input image cannot be null.");
                if (image.Data == null || image.Data.Count() == 0)
                    throw new ArgumentException("Image data is null or empty.", nameof(image));


                if (_fingerAlgApi == null)
                {
                    throw new InvalidOperationException("Fingerprint algorithm API is not initialized.");
                }

                const int HeaderSize = 54;
                const int PaletteSize = 256 * 4;
                int bufSize = HeaderSize + PaletteSize + image.Data.Count();
                var buf = new byte[bufSize];
                int ret;
                try
                {
                    ret = _fingerAlgApi.ConvertRawToBMP(image.Data.ToArray(), image.Width, image.Height, buf);
                }
                catch (Exception ex)
                {
                    throw new Exception("Exception occurred during BMP conversion.", ex);
                }
                if (ret != 0)
                    throw new Exception($"BMP conversion error {ret} - {_fingerAlgApi.ErrorInfo(ret)}");
                return buf;
            }
            catch (Exception e)
            {
                _ = ReleaseAsync();
                Console.WriteLine(e);
                throw;
            }
        }

        public byte[] GenerateJPEG2000(MxImage image)
        {
            const int dpi = 500;  // scanner resolution
            const int compressRatio = 10;   // e.g. 10:1

            // worst-case buffer size
            int maxSize = image.Data.ToArray().Length * 4;
            var jp2Buf = new byte[maxSize];
            int[] outLen = new int[1];

            // Call the SDK’s JPEG2000 compressor
            int ret = _fingerAlgApi.CompressJPEG2000(image.Data.ToArray(), image.Width, image.Height, dpi, compressRatio, jp2Buf, outLen);

            if (ret != 0) throw new Exception($"JPEG2000 compression failed: code {ret}");

            // Trim to actual length and return
            var result = new byte[outLen[0]];
            Array.Copy(jp2Buf, result, outLen[0]);
            return result;
        }

        public byte[] GenerateWSQ(MxImage rawImage)
        {
            const int dpi = 500;
            const int compressRatio = 10;
            var wsqBuf = new byte[rawImage.Data.Count() * 8]; // Use a larger buffer
            int[] wsqLen = new int[1];

            int ret = _fingerAlgApi.CompressWSQ(rawImage.Data.ToArray(), rawImage.Width, rawImage.Height, dpi, compressRatio, wsqBuf, wsqLen);

            if (ret != 0)
                throw new Exception($"WSQ compression failed: code {ret} - {_fingerAlgApi.ErrorInfo(ret)}");

            if (wsqLen[0] <= 0)
                throw new Exception("WSQ compression returned zero length.");

            byte[] wsqData = wsqBuf.Take(wsqLen[0]).ToArray();
            return wsqData;
        }

        public string GetApiErrorMessageFromCode(int errorCode)
        {
            return _fingerAlgApi.ErrorInfo(errorCode);
        }

        public MxImage DecodeWSQ(byte[] bytes)
        {
            byte[] raw = new byte[1000000]; // Use a larger buffer
            int[] width = new int[1];
            int[] height = new int[1];
            int[] dpi = new int[1];
            int result = _fingerAlgApi.DecompressWSQ(bytes, bytes.Length, raw, width, height, dpi);
            if (result == 0 && width[0] > 0 && height[0] > 0)
            {
                byte[] imageData = raw.Take(width[0] * height[0]).ToArray();
                return new MxImage(imageData, width[0], height[0], "WSQ");
            }
            throw new Exception($"WSQ decode failed: code {result} {_fingerAlgApi.ErrorInfo(result)} - width={width[0]}, height={height[0]}");
        }


        public async Task<FingerPrintInitResult> LaunchAsync()
        {
            var initListener = new TaskCompletionSource<FingerPrintInitResult>();
            var activity = Platform.CurrentActivity;
            var template = FingerSDK.TEMPLEATES.Values().FirstOrDefault(t => t == FingerSDK.TEMPLEATES.Iso1979422011);
            if (template == null)
            {
                return new FingerPrintInitResult { Success = false, Code = -1 };
            }
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var listener = new SdkInitListener(initListener);
                int retryCount = 0;
                const int maxRetries = 2;
                while (retryCount < maxRetries)
                {
                    try
                    {
                        _fingerSdk = new FingerSDK(activity, listener);
                        _fingerSdk?.Launch();
                        break;
                    }
                    catch (Exception ex)
                    {
                        retryCount++;
                        if (retryCount >= maxRetries)
                        {
                            initListener.SetException(ex);
                            break;
                        }
                        await Task.Delay(new Random().Next(500, 2000));
                    }
                }
            });
            var c = await initListener.Task;
            return c;
        }

        public int MatchFingerprintByByteTemplates(byte[] storedTemplate, byte[] newTemplate)
        {
            throw new NotImplementedException();
        }

        public int CompareTemplatesISO2011(byte[] storedTemplate, byte[] newTemplate)
        {
            if (_fingerSdk == null || storedTemplate == null || newTemplate == null)
                return -1;
            try
            {
                return _fingerSdk.FingerAlgAPI.CompareTemplatesISO2011(storedTemplate, newTemplate);
            }
            catch
            {
                return -1;
            }
        }

        public async Task<FingerPrintInitResult> ReleaseAsync()
        {
            var template = FingerSDK.TEMPLEATES.Values().FirstOrDefault(t => t == FingerSDK.TEMPLEATES.Iso1979422011);
            if (template == null)
            {
                return new FingerPrintInitResult { Success = false, Code = -1, Message = "Template Missing" };
            }
            try
            {
                _fingerSdk?.Release();
                return new FingerPrintInitResult { Success = true, Code = 0, Message = "Released Successfully" };
            }
            catch (Exception ex)
            {
                return new FingerPrintInitResult { Success = false, Code = -1, Message = ex.Message };
            }
        }

        public async Task<string> SaveImageAsync(byte[] image, string filename, string ext)
        {
            try
            {
                // Ensure directory exists
                var folderPathDir = Path.Combine(FileSystem.AppDataDirectory, "EXPORT");
                if (!Directory.Exists(folderPathDir))
                {
                    Directory.CreateDirectory(folderPathDir);
                }
                var newFile = Path.Combine(folderPathDir, $"{filename}.{ext}");

                // Overwrite if file exists
                if (File.Exists(newFile))
                    File.Delete(newFile);

                // Save the file
                await File.WriteAllBytesAsync(newFile, image);
                return newFile;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving rawImage: {ex.Message}");
                return string.Empty;
            }
        }
        public async Task<string> SaveImageAsync(byte[] image, string filename)
        {
            try
            {
                // Ensure directory exists
                var folderPathDir = Path.Combine(FileSystem.AppDataDirectory, "EXPORT");
                if (!Directory.Exists(folderPathDir))
                {
                    Directory.CreateDirectory(folderPathDir);
                }
                var newFile = Path.Combine(folderPathDir, $"{filename}");

                // Overwrite if file exists
                if (File.Exists(newFile))
                    File.Delete(newFile);

                // Save the file
                await File.WriteAllBytesAsync(newFile, image);
                return newFile;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving rawImage: {ex.Message}");
                return string.Empty;
            }
        }

        public async Task RemoveImageAsync(string filename)
        {
            try
            {
                // Ensure directory exists
                var folderPathDir = Path.Combine(FileSystem.AppDataDirectory, "EXPORT");
                if (!Directory.Exists(folderPathDir))
                {
                    Directory.CreateDirectory(folderPathDir);
                }
                var newFile = Path.Combine(folderPathDir, $"{filename}");

                // Overwrite if file exists
                if (File.Exists(newFile))
                    File.Delete(newFile);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing rawImage: {ex.Message}");

            }
        }

        public async Task<FingerPrintCaptureResult> Search()
        {
            int memberId = 0;
            string userId = string.Empty; // This should be set based on your application logic
            _captureTcs = new TaskCompletionSource<FingerPrintCaptureResult>();
            var template = FingerSDK.TEMPLEATES.Values().FirstOrDefault(t => t == FingerSDK.TEMPLEATES.Iso1979422011);
            if (template == null)
            {
                return new FingerPrintCaptureResult { Success = false, ErrorCode = -1 };
            }
            var captureListener = new CaptureListener(_captureTcs, () => userId, () => memberId, nfiqThreshold: 3);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                try
                {
                    _fingerSdk.CaptureBytes(template, captureListener);
                }
                catch (Exception ex)
                {
                    _captureTcs.SetException(ex);
                }

            });
            return await _captureTcs.Task;
        }

        public async Task<FingerPrintCaptureResult> Verify(string userId)
        {
            int memberId = 0;
            _captureTcs = new TaskCompletionSource<FingerPrintCaptureResult>();
            var template = FingerSDK.TEMPLEATES.Values().FirstOrDefault(t => t == FingerSDK.TEMPLEATES.Iso1979422011);
            if (template == null)
            {
                return new FingerPrintCaptureResult { Success = false, ErrorCode = -1 };
            }
            var captureListener = new CaptureListener(_captureTcs, () => userId, () => memberId, nfiqThreshold: 3);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                try
                {
                    _fingerSdk.CaptureBytes(template, captureListener);
                }
                catch (Exception ex)
                {
                    _captureTcs.SetException(ex);
                }

            });
            return await _captureTcs.Task;
        }
        public async Task<FingerPrintMatchResult> VerifyMatch(string template)
        {
            var s = FingerSDK.TEMPLEATES.Values().FirstOrDefault(t => t == FingerSDK.TEMPLEATES.Iso1979422011);


            return new FingerPrintMatchResult { IsMatch = false };
        }

        public bool IsWSQ(byte[] bytes)
        {
            return bytes[0] == 0xFF && bytes[1] == 0xA0 && bytes[2] == 0xFF;
        }

        public bool IsFIR(byte[] bytes)
        {
            return bytes[0] == (byte)'F' && bytes[1] == (byte)'I' && bytes[2] == (byte)'R' && bytes[3] == 0;
        }

        public static bool IsImage(byte[] bytes)
        {
            try
            {
                using var stream = new MemoryStream(bytes);
                using var bitmap = SKBitmap.Decode(stream);
                return bitmap != null && bitmap.Width > 0 && bitmap.Height > 0;
            }
            catch
            {
                return false;
            }
        }



        public string GetFingerName(string fingerCode)
        {
            if (string.IsNullOrWhiteSpace(fingerCode))
                return string.Empty;
            var parts = fingerCode.Split('_');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0)
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i][1..].ToLower();
            }
            return string.Join(" ", parts);
        }

        public async Task<string> ReadFileAsBase64String(string? filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return string.Empty;
                }
                if (!File.Exists(filePath))
                {

                    return string.Empty;
                }

                byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
                string base64String = Convert.ToBase64String(fileBytes);
                return base64String;
            }
            catch (Exception ex)
            {

                return string.Empty;
            }


        }

        public async Task DeleteFileAsync(string? filePath)
        {
            try
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch (Exception ex)
            {


            }
            return;
        }
    }
}
