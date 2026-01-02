using Com.Hfteco.Finger;
using USR.Mobile.Models;

namespace USR.Mobile.Interface
{
    public interface IFingerPrintService
    {
        Task<FingerPrintCaptureResult> Capture(string finger, int memberId, int lfdLevel, int nfiqLevel, bool latent);
        int CheckNfiqLevel(byte[] rawBytes);

        Task<MxImage> DecodeBytesAsync(byte[] FingerPrintData);
        byte[] GenerateBmp(MxImage image);
        byte[] GenerateJPEG2000(MxImage image);
        byte[] GenerateWSQ(MxImage image);
        Task<FingerPrintInitResult> LaunchAsync();
        int MatchFingerprintByByteTemplates(byte[] storedTemplate, byte[] newTemplate);
        int CompareTemplatesISO2011(byte[] storedTemplate, byte[] newTemplate);
        Task<FingerPrintInitResult> ReleaseAsync();
        Task<string> SaveImageAsync(byte[] image, string filename, string ext);
        Task RemoveImageAsync(string filename);
        Task<FingerPrintCaptureResult> Search();
        Task<FingerPrintCaptureResult> Verify(string userId);
        Task<FingerPrintMatchResult> VerifyMatch(string template);
        MxImage DecodeWSQ(byte[] bytes);
        string GetFingerName(string fingerCode);
        string GetApiErrorMessageFromCode(int errorCode);
        Task<string> ReadFileAsBase64String(string? filePath);
        Task DeleteFileAsync(string? filePath);
    }

}
