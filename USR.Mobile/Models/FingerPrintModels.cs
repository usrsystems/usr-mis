using Android.Graphics;
using Com.Hfteco.Finger;
using USR.Mobile.Database;

namespace USR.Mobile.Models
{


    public class FingerPrintCompareModel
    {

        public int HouseholdId { get; set; }
        public int HouseholdMemberId { get; set; }
        public string MemberId { get; set; }
        public string FingerId { get; set; }
        public byte[] IsoTemplateData { get; set; }
        public byte[] WsqData { get; set; }
        public string? FingerPrintJPEGImage { get; set; }
        public string? FingerPrintTemplate { get; set; }
        public string? FingerPrintWSQImage { get; set; }
        public string? IsoPath { get; set; }


    }

    public class FingerPrintTemplate
    {
        public string Name { get; set; }
        public int Value { get; set; } // You might need to map this to your SDK's template values
    }

    public class FingerPrintData
    {
        public string UserId { get; set; }
        public string Template { get; set; }
    }

    public class FingerPrintModel
    {
        public string UserId { get; set; }
        public byte[] TemplateData { get; set; } // Fingerprint template bytes
    }

    public class CaptureFingerPrintResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public Bitmap? Bitmap { get; set; }
        public byte[]? TemplateData { get; set; }
        public string Message { get; set; }
        public int Code { get; set; }
        public byte[] Bytes { get; set; }

        public byte[] TempData { get; set; }
    }

    public class BitmapResult
    {
        public byte[] Pixels { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
    }

    public class MyFingerPrintResult
    {
        public string ImagePath { get; set; }
        public string IsoPath { get; set; }
        public string WsqPath { get; set; }
    }

    public class EnrollFingerPrintResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public byte[]? TemplateData { get; set; }
    }

    public class VerifyFingerPrintResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsMatch { get; set; }
    }

    public class SearchFingerPrintResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public int MatchIndex { get; set; } // Index of the matched fingerprint
    }

    public class FingerPrintResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class FingerPrintInitResult
    {
        public int Code { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class CaptureFingerPrintResult1
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Bitmap Bitmap { get; set; }
        public int Code { get; set; }
        public byte[] Bytes { get; set; }

        public byte[] TempData { get; set; }

    }

    public class FingerPrintCaptureResult
    {

        public string? FingerType { get; set; }
        public int? MemberId { get; set; }
        public int? ErrorCode { get; set; }
        public string? CaptureStatus { get; set; }
        public bool? Success { get; set; }
        public int? Code { get; set; }
        public string? Message { get; set; }
        public int? NfiqScore { get; set; }
        public int? Area { get; set; }
        public int? Quality { get; set; }
        public int? NfiqThreshold { get; set; }
        public string? Template { get; set; }
        public Bitmap? Bitmap { get; set; }
        public MxImage? FpImage { get; set; }

        public byte[] Iso2011Template { get; set; }
        public byte[] WsqTemplate { get; set; }



    }

    public class FingerPrintMatchResult
    {
        public bool IsMatch { get; set; }
        public string UserId { get; set; }
        public int Score { get; set; }
    }

    public class EnumeratorSubmitFingerprintsVm
    {
        public int? EnumeratorId { get; set; }
        public List<EnumeratorFingerPrint> EnumeratorFingerPrints { get; set; }
        public List<EnumeratorMissingFingerPrintModel> MissingEnumeratorFingerPrints { get; set; }
    }

    public class EnumeratorMissingFingerPrintModel
    {
        public int? EnumeratorId { get; set; }
        public string FingerType { get; set; }
        public int ReasonId { get; set; }
    }
}
