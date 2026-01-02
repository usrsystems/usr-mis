using System;
namespace USR.Mobile.Services
{
    public class BluetoothShare
    {
        public static string PERMISSION_ACCESS = "android.permission.ACCESS_BLUETOOTH_SHARE";
        public static String TRANSFER_COMPLETED_ACTION = "android.btopp.intent.action.TRANSFER_COMPLETE";
        public static String INCOMING_FILE_CONFIRMATION_REQUEST_ACTION = "android.btopp.intent.action.INCOMING_FILE_NOTIFICATION";
        public static String USER_CONFIRMATION_TIMEOUT_ACTION = "android.btopp.intent.action.USER_CONFIRMATION_TIMEOUT";
        public static String MIMETYPE = "mimetype";
        public static String DIRECTION = "direction";
        public static String DESTINATION = "destination";
        public static String USER_CONFIRMATION = "confirm";
        public static int DIRECTION_OUTBOUND = 0;
        public static int DIRECTION_INBOUND = 1;
        public static int USER_CONFIRMATION_PENDING = 0;

    }
}
