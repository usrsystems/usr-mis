using System;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;

namespace USR.Services
{
    public interface IQRCodeGenerationService
    {
       Task<byte[]> GenerateQRCode(string content);
        Task<string> GenerateQRCodeBase64(string content);

        Task<string> GenerateQRCodeBase64Generic<T>(T content);
        
    }
    public class QRCodeGenerationService : IQRCodeGenerationService
    {
        public QRCodeGenerator _qrGenerator;
        public QRCodeGenerationService(QRCodeGenerator qRCodeGenerator)
        {
            _qrGenerator = qRCodeGenerator;
        }
        public async Task<string> GenerateQRCodeBase64Generic<T>(T content)
        {
            using var qrCodeData = _qrGenerator.CreateQrCode(content.ToString(), QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qRCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeBytes = qRCode.GetGraphic(20);
            var base64 = Convert.ToBase64String(qrCodeBytes);
            return $"data:image/png;base64,{base64}";
        }
        public async Task<string> GenerateQRCodeBase64(string content)
        {
            using var qrCodeData =  _qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qRCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeBytes = qRCode.GetGraphic(20);
            var base64 = Convert.ToBase64String(qrCodeBytes);
            return $"data:image/png;base64,{base64}";
        }
        public async Task<byte[]> GenerateQRCode(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return null;

            using var qrCodeData = _qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qRCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeBytes = qRCode.GetGraphic(20);
            return qrCodeBytes;
        }
    }
}
