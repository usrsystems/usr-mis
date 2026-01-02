using Android.Graphics;

namespace USR.Mobile.Platforms.Android.Listeners
{
    public static class NewFpImageUtils
    {
        public static byte[]? GetBitmapBytes(Bitmap bitmap)
        {
            if (bitmap == null)
                return null;

            using var stream = new MemoryStream();
            bitmap.Compress(Bitmap.CompressFormat.Png, 100, stream);
            return stream.ToArray();
        }
    }
}
