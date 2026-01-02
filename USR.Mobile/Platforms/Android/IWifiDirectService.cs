using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Platforms.Android
{
    public interface IWifiDirectService
    {
        Task StartDiscovery();
        void ConnectTo(string deviceAddress);
        Task SendJsonAsync(string jsonPayload);
        event Action<string> JsonReceived;
    }
}
