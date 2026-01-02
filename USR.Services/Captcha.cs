namespace USR.Services
{
    public class CaptchaResult
    {
        public string CaptchaCode { get; set; }
        public byte[] CaptchaByteData { get; set; }
        public string CaptchBase64Data => Convert.ToBase64String(CaptchaByteData);
        public DateTime Timestamp { get; set; }
    }

    public static class Captcha
    {
        private const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string GenerateCaptchaCode()
        {
            Random rand = new Random();
            int maxRand = Letters.Length - 1;
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < 4; i++)
            {
                int index = rand.Next(maxRand);
                sb.Append(Letters[index]);
            }

            return sb.ToString();
        }

        public static bool ValidateCaptchaCode(string userInputCaptcha, HttpContext context)
        {
            try
            {
                var isValid = userInputCaptcha?.ToLower() == context.Session.GetString("CaptchaCode")?.ToLower();
                context.Session.Remove("CaptchaCode");
                return isValid;
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                return false;
            }
        }

        public static CaptchaResult GenerateCaptchaImage(int width, int height, string captchaCode)
        {
            var sixLaborsCaptcha = new SixLaborsCaptchaModule(new SixLaborsCaptchaOptions
            {
                DrawLines = 4,
                DrawLinesColor = new[] { Color.Red, Color.Black },
                NoiseRate = 0,
                TextColor = new[] { Color.Green, Color.Black, Color.Red }
            });
            var imageBytes = sixLaborsCaptcha.Generate(captchaCode);

            Stream s = new MemoryStream(imageBytes);
            var fileStreamResult = new FileStreamResult(s, "image/jpg");
            var fileStream = fileStreamResult.FileStream;
            var data = new byte[(int)fileStream.Length];
            fileStream.Read(data, 0, data.Length);

            return new CaptchaResult
            {
                CaptchaCode = captchaCode,
                CaptchaByteData = imageBytes
            };
        }

    }
}
