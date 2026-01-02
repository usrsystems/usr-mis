using Android.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QA.Mobile.Services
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

        public static byte[] ResizeImageAndroid(byte[] imageData, float width, float height)
        {
            try
            {
                if (imageData != null && imageData.Length > 0)
                {
                    // Load the bitmap
                    Bitmap originalImage = BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length);
                    Bitmap resizedImage = Bitmap.CreateScaledBitmap(originalImage, (int)width, (int)height, false);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        resizedImage.Compress(Bitmap.CompressFormat.Jpeg, 100, ms);
                        return ms.ToArray();
                    }
                }
                else
                {
                    return imageData;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Issue Resizing");
                return imageData;
            }
        }
    }
}