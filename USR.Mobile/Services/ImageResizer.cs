using Android.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Services
{
    public class ImageResizer
    {
        static ImageResizer()
        {

        }

        public static async void ResizeImage(Stream stream)
        {
            try
            {
                byte[] imageData;
                float width = 360;
                float height = 740;

                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    imageData = ms.ToArray();
                }
                byte[] resizedImage = ResizeImageAndroid(imageData, width, height);

                var image = ImageSource.FromStream(() => new MemoryStream(resizedImage));

            }
            catch (Exception ex)
            {
                Console.WriteLine("Issue Resizing");
            }
        }
        //public static byte[] ResizeImageAndroid(byte[] imageData, float targetWidth, float targetHeight)
        //{
        //    if (imageData == null || imageData.Length == 0)
        //        return imageData;

        //    try
        //    {
        //        if (targetWidth <= 0 || targetHeight <= 0)
        //            return imageData;

        //        // Step 1: Read image bounds only (no memory allocation yet)
        //        BitmapFactory.Options options = new BitmapFactory.Options
        //        {
        //            InJustDecodeBounds = true
        //        };
        //        BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length, options);

        //        if (options.OutWidth <= 0 || options.OutHeight <= 0)
        //        {
        //            System.Diagnostics.Debug.WriteLine("[ResizeImageAndroid] Invalid or corrupt image data");
        //            return imageData;
        //        }

        //        // Step 2: Calculate sample size
        //        options.InSampleSize = CalculateInSampleSize(options, (int)targetWidth, (int)targetHeight);
        //        options.InJustDecodeBounds = false;
        //        options.InPreferredConfig = Bitmap.Config.Rgb565;

        //        // Step 3: Decode with sampling
        //        Bitmap sampledBitmap = BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length, options);
        //        if (sampledBitmap == null)
        //        {
        //            System.Diagnostics.Debug.WriteLine("[ResizeImageAndroid] Failed to decode bitmap");
        //            return imageData;
        //        }

        //        // Step 4: Scale exactly to target size
        //        Bitmap resizedBitmap = Bitmap.CreateScaledBitmap(sampledBitmap, (int)targetWidth, (int)targetHeight, true);
        //        if (resizedBitmap == null)
        //        {
        //            sampledBitmap.Recycle();
        //            System.Diagnostics.Debug.WriteLine("[ResizeImageAndroid] Failed to scale bitmap");
        //            return imageData;
        //        }

        //        // Step 5: Compress to JPEG
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            bool success = resizedBitmap.Compress(Bitmap.CompressFormat.Jpeg, 90, ms);
        //            if (!success)
        //            {
        //                System.Diagnostics.Debug.WriteLine("[ResizeImageAndroid] Compression failed");
        //                sampledBitmap.Recycle();
        //                resizedBitmap.Recycle();
        //                return imageData;
        //            }

        //            byte[] result = ms.ToArray();

        //            // Clean up bitmaps to free native memory
        //            sampledBitmap.Recycle();
        //            resizedBitmap.Recycle();

        //            return result.Length > 0 ? result : imageData;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"[ResizeImageAndroid] Error: {ex}");
        //        return imageData;
        //    }
        //}

        //private static int CalculateInSampleSize(BitmapFactory.Options options, int reqWidth, int reqHeight)
        //{
        //    int height = options.OutHeight;
        //    int width = options.OutWidth;
        //    int inSampleSize = 1;

        //    if (height > reqHeight || width > reqWidth)
        //    {
        //        int halfHeight = height / 2;
        //        int halfWidth = width / 2;

        //        while ((halfHeight / inSampleSize) >= reqHeight &&
        //               (halfWidth / inSampleSize) >= reqWidth)
        //        {
        //            inSampleSize *= 2;
        //        }
        //    }

        //    return Math.Max(inSampleSize, 1);
        //}



        //public static byte[] ResizeImageAndroid(byte[] imageData, float width, float height)
        //{
        //    try
        //    {
        //        if (imageData != null && imageData.Length > 0)
        //        {
        //            // Load the bitmap
        //            Bitmap originalImage = BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length);
        //            Bitmap resizedImage = Bitmap.CreateScaledBitmap(originalImage, (int)width, (int)height, false);

        //            using (MemoryStream ms = new MemoryStream())
        //            {
        //                resizedImage.Compress(Bitmap.CompressFormat.Jpeg, 100, ms);
        //                return ms.ToArray();
        //            }
        //        }
        //        else
        //        {
        //            return imageData;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Issue Resizing");
        //        return imageData;
        //    }
        //}

        public static byte[] ResizeImageAndroid(byte[] imageData, float width, float height)
        {
            if (imageData == null || imageData.Length == 0)
                return imageData;

            try
            {
                // Decode the original bitmap safely
                using var originalImage = BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length);

                if (originalImage == null)
                    return imageData;

                // Create the resized bitmap
                using var resizedImage = Bitmap.CreateScaledBitmap(originalImage, (int)width, (int)height, false);

                // Write to memory stream
                using var ms = new MemoryStream();
                resizedImage.Compress(Bitmap.CompressFormat.Jpeg, 100, ms);

                return ms.ToArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ResizeImageAndroid] Error: {ex.Message}");
                return imageData;
            }
        }

    }
}