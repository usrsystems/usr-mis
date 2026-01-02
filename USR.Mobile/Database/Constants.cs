using System;
using USR.Mobile.Interface;

namespace USR.Mobile.Database
{
    public class Constants
    {

        //DP TEST ENVIRONMENT
        //public static string BaseMisLink => "https://usr.developmentpathways.co.ke";
        //public static string BaseApiAddress => "https://usrapi.developmentpathways.co.ke";
        //public static string MobileAPI => "https://usrapi.developmentpathways.co.ke";
        //public static string BaseMisPhotosLink => "https://usr.developmentpathways.co.ke";

        //MOLSA TEST ENVIRONMENT
        //public static string BaseMisLink => "https://testmis.usr.gov.so";
        //public static string BaseApiAddress => "https://testmis.usr.gov.so/api";
        //public static string MobileAPI => "https://testmis.usr.gov.so/api";
        //public static string BaseMisPhotosLink => "https://testmis.usr.gov.so";


        //PRODUCTION ENVIRONMENT
        public static string BaseMisLink => "https://mis.usr.gov.so";
        public static string BaseApiAddress => "https://api.usr.gov.so";
        public static string MobileAPI => "https://api.usr.gov.so";
        public static string BaseMisPhotosLink => "https://mis.usr.gov.so";

        public static string FingerPrintJPEGImages => "/uploads/fingerprints/";
        public static string FingerPrintWSQImages => "/uploads/templates/";
        public static string FingerPrintTemplateImages => "/uploads/wsqimages/";
        public static string AllImages => "/usruploads/Images/";
        public static string AllBiometricImages => "/biometrics/fingerprints/";
        public static string LocationMockError => "This task is not supported when mock locations are turned on. Please go to your settings and turn them off to continue";

        public static string LocationNullError => "Please enable Location services on the device.";

        public static string FilesFolder => "USRMIS";

        public static float ImageWidth => 250;
        public static float ImageHeight => 400;

        public static float ImageQuality => 80;

        public static float NFIQLowerValueQuality => 1;

        public static float NFIQUpperValueQuality => 5;

        public static float CollectionAreaSize => 65;

        public static float MatchingThreshold => 80;

        public static string EncryptionKey => "ThisIsA32ByteUSRMobileAppEncryptionKey!";

        public static string Algorithmtemplate ="ISO 19794–2:2011";

        //Face Recognition
        public static  string DEBUG_TAG = "FacePassDemo";

        public static  string authIP = "https://api-cn.faceplusplus.com";

        public static string  apiKey = "";

        public static string  apiSecret = "";
        public static string FaceOnlineMode => "MODE_ONLINE";
        public static string FaceOfflineMode => "MODE_OFFLINE";
        public static string FacePassSingleCameraType => "FACEPASS_SINGLECAM";
        public static string FacePassDualCameraType => "FACEPASS_DUALCAM";
        public static string FacePassMCVFACEAuthType => "FASSPASS_AUTH_MCVFACE";
        public static string FacePassMCVSAFEAuthType => "FACEPASS_AUTH_MCVSAFE";

        public static  string CERT_PATH = "Download/CBG_Android_Face_Reco---77-Trial-one-stage.cert";

        public static  string group_name = "facepass";

        public static  int CameraWidth = 1280;

        public static  int CameraHeight = 720;

        public int mSecretNumber = 0;

        public static  long CLICK_INTERVAL = 600;

        // Application Database
        public readonly static string nameSpace = "USR.Mobile.Database.";

        public const string DatabaseFilename = "USR.Mobile.Database.db3";

        public const SQLite.SQLiteOpenFlags Flags =
            // open the database in read/write mode
            SQLite.SQLiteOpenFlags.ReadWrite |
            // create the database if it doesn't exist
            SQLite.SQLiteOpenFlags.Create |
            // enable multi-threaded database access
            SQLite.SQLiteOpenFlags.SharedCache;

        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

        public static string dbPath = string.Empty;

    }

    public class GattIdentifiers
   {
        public static Guid UartGattServiceId = Guid.Parse("0000FFF0-0000-1000-8000-00805f9b34fb");

        public static Guid UartGattCharacteristicReceiveId = Guid.Parse("0000FFF1-0000-1000-8000-00805f9b34fb");

        public static Guid UartGattCharacteristicSendId = Guid.Parse("0000FFF2-0000-1000-8000-00805f9b34fb");

        public static Guid SpecialNotificationDescriptorId = Guid.Parse("00002902-0000-1000-8000-00805f9b34fb");
    }

}