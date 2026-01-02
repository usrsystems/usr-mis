#if ANDROID
using Android.Content;
using Android.Net;
using Android.Net.Wifi.P2p;
using Android.Widget;
using USR.Mobile.Platforms.Android;

namespace USR.Mobile.Platforms.Android
{
    public class WifiDirectBroadcastReceiver : BroadcastReceiver
    {
        private readonly WifiP2pManager _manager;
        private readonly WifiP2pManager.Channel _channel;
        private readonly WifiDirectService _service;

        public WifiDirectBroadcastReceiver(WifiP2pManager manager, WifiP2pManager.Channel channel, WifiDirectService service)
        {
            _manager = manager;
            _channel = channel;
            _service = service;
        }

        public override void OnReceive(Context context, Intent intent)
        {
            var action = intent.Action;

            switch (action)
            {
                case WifiP2pManager.WifiP2pStateChangedAction:
                    int state = intent.GetIntExtra(WifiP2pManager.ExtraWifiState, -1);
                    bool isEnabled = state == (int)WifiP2pState.Enabled;
                    Toast.MakeText(context, $"Wi-Fi Direct {(isEnabled ? "enabled" : "disabled")}", ToastLength.Short).Show();
                    break;

                case WifiP2pManager.WifiP2pPeersChangedAction:
                    _manager?.RequestPeers(_channel, _service);
                    break;

                case WifiP2pManager.WifiP2pConnectionChangedAction:
                    var networkInfo = (NetworkInfo)intent.GetParcelableExtra(WifiP2pManager.ExtraNetworkInfo);
                    if (networkInfo?.IsConnected == true)
                    {
                        _manager?.RequestConnectionInfo(_channel, _service);
                    }
                    break;

                case WifiP2pManager.WifiP2pThisDeviceChangedAction:
                    // You could read info about this device here if needed.
                    break;
            }
        }
    }
}
#endif
