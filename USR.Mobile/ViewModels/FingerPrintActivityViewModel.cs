using System;
using System.Threading;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.Utils;
using Path = System.IO.Path;
namespace USR.Mobile.ViewModels
{
    public partial class FingerPrintActivityViewModel : LocalBaseViewModel
    {
        private string sDir = Path.Combine(FileSystem.AppDataDirectory, "PdaX");
        private string typeName;
        private static readonly string TAG = typeof(FingerPrintActivityViewModel).Name;
        private static readonly int MIN_MINUTIAE_COUNT = 12;

        // Please change it into your own company account and password
        private static string ACCOUNT = "SZBOSWSBKJ";
        private static string PASSWORD = "a399a5499964ec102bbbcd8531fc7a1a";

        private int hostFeatureType = 0; //0 -5

        double fontSize = 14;
        public bool isBusy = false;

        public FingerPrintActivityViewModel()
        {
          

        }

      

        private ImageSource _fingerImageSource;

        public ImageSource FingerImageSource
        {
            get => _fingerImageSource;
            set
            {
                if (_fingerImageSource != value)
                {
                    _fingerImageSource = value;
                    OnPropertyChanged(nameof(FingerImageSource));
                }
            }
        }


        public Byte[] imageSource;

        public Byte[] ImageSource
        {
            get { return imageSource; }
            set { SetProperty(ref imageSource, value); }
        }



        private string finger1ImagePath;

        public string Finger1ImagePath
        {
            get => finger1ImagePath;
            set
            {
                SetProperty(ref finger1ImagePath, value);
                OnPropertyChanged(nameof(Finger1ImagePath));
            }
        }

        public ImageSource FingerPrintImage { get; set; }

        public async Task<Byte[]> UpdateFingerPNGImage(Byte[] bytes)
        {
            // Convert Bitmap to ImageSource
            MemoryStream imagesource = new(bytes.ToArray());

            ImageSource = imagesource.ToArray();
            if (ImageSource != null)
            {

                Finger1ImagePath = await SaveImageAsync(ImageSource, "usr.png");

                //Check if file was saved
                var Imagedata = ReadFile(Finger1ImagePath);

                //MemoryStream imageDecodeStream = new(ImageSource);
                //FingerImageSource = FileImageSource.FromStream(() => imageDecodeStream);
            }

            // Update the PictureBox with the new bitmap

            return imagesource.ToArray();
        }





    }
}

