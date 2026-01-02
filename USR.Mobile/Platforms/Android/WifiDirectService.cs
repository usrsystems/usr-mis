
using Android.App;
using Android.Content;
using Android.Net.Wifi.P2p;
using Java.Net;
using System.IO;
using System.Threading.Tasks;
using USR.Mobile.Platforms.Android;

namespace USR.Mobile.Platforms.Android
{
    public class WifiDirectService : Java.Lang.Object, IWifiDirectService,
        WifiP2pManager.IPeerListListener,
        WifiP2pManager.IConnectionInfoListener
    {
        WifiP2pManager manager;
        WifiP2pManager.Channel channel;
        Context ctx;
        string groupOwnerAddress;
        bool isGroupOwner;
        public event Action<string> JsonReceived;

        public WifiDirectService()
        {
            ctx = Platform.CurrentActivity ?? Platform.AppContext;
            manager = (WifiP2pManager)ctx.GetSystemService(Context.WifiP2pService);
            channel = manager.Initialize(ctx, ctx.MainLooper, null);
        }

        public async Task StartDiscovery()
        {
            var intentFilter = new IntentFilter();
            intentFilter.AddAction(WifiP2pManager.WifiP2pStateChangedAction);
            intentFilter.AddAction(WifiP2pManager.WifiP2pPeersChangedAction);
            intentFilter.AddAction(WifiP2pManager.WifiP2pConnectionChangedAction);
            intentFilter.AddAction(WifiP2pManager.WifiP2pThisDeviceChangedAction);
            ctx.RegisterReceiver(new WifiDirectBroadcastReceiver(manager, channel, this), intentFilter);
            manager.DiscoverPeers(channel, new ActionListener(() => { }, r => { }));
        }

        public void ConnectTo(string deviceAddress)
        {
            var config = new WifiP2pConfig { DeviceAddress = deviceAddress };
            manager.Connect(channel, config, new ActionListener(() => { }, r => { }));
        }

        public void OnPeersAvailable(WifiP2pDeviceList peers)
        {
            var device = peers.DeviceList.FirstOrDefault();
            if (device != null) ConnectTo(device.DeviceAddress);
        }

        public void OnConnectionInfoAvailable(WifiP2pInfo info)
        {
            isGroupOwner = info.IsGroupOwner;
            groupOwnerAddress = info.GroupOwnerAddress?.HostAddress;
            if (isGroupOwner) _ = StartServerSocket();
        }

        async Task StartServerSocket()
        {
            var server = new ServerSocket(8988);
            var client = await server.AcceptAsync();
            using var reader = new StreamReader(client.InputStream);
            var json = await reader.ReadLineAsync();
            JsonReceived?.Invoke(json);
            using var writer = new StreamWriter(client.OutputStream) { AutoFlush = true };
            var ack = new { status = "OK", received = json };
            await writer.WriteLineAsync(System.Text.Json.JsonSerializer.Serialize(ack));
            server.Close();
        }

        public async Task SendJsonAsync(string jsonPayload)
        {
            if (!isGroupOwner)
            {
                using var socket = new Socket();
                await socket.ConnectAsync(new InetSocketAddress(groupOwnerAddress, 8988), 5000);
                using var writer = new StreamWriter(socket.OutputStream) { AutoFlush = true };
                await writer.WriteLineAsync(jsonPayload);
                using var reader = new StreamReader(socket.InputStream);
                var ackJson = await reader.ReadLineAsync();
                JsonReceived?.Invoke(ackJson);
            }
        }
    }

    class ActionListener : Java.Lang.Object, WifiP2pManager.IActionListener
    {
        Action success; Action<WifiP2pFailureReason> fail;
        public ActionListener(Action success = null, Action<WifiP2pFailureReason> fail = null)
        {
            this.success = success; this.fail = fail;
        }
        public void OnFailure(WifiP2pFailureReason reason) => fail?.Invoke(reason);
        public void OnSuccess() => success?.Invoke();
    }
}