

namespace USR.Mobile.Utils
{
    public static class FpImageUtils
    {
        public static bool IsWSQ(byte[] bytes)
        {
            return bytes[0] == 0xFF && bytes[1] == 0xA0 && bytes[2] == 0xFF;
        }

        public static bool IsFIR(byte[] bytes)
        {
            return bytes[0] == (byte)'F' && bytes[1] == (byte)'I' && bytes[2] == (byte)'R' && bytes[3] == 0;
        }

        public static bool IsImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 4)
            {
                return false;
            }

            // JPEG/JFIF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            {
                return true;
            }

            // PNG
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            {
                return true;
            }

            // GIF
            if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x38)
            {
                return true;
            }

            // BMP
            if (bytes[0] == 0x42 && bytes[1] == 0x4D)
            {
                return true;
            }

            // TIFF
            if (bytes[0] == 0x49 && bytes[1] == 0x49 && bytes[2] == 0x2A && bytes[3] == 0x00)
            {
                return true;
            }
            if (bytes[0] == 0x4D && bytes[1] == 0x4D && bytes[2] == 0x00 && bytes[3] == 0x2A)
            {
                return true;
            }

            // Add more checks for other image formats if needed...
            return false;
        }

    }

}

