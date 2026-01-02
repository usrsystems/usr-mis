using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.RegApi
{
    public class SecurityCheckVM
    {
        public string DeviceSerial { get; set; }
        public int? RegistrationPoint { get; set; }
        public string UserName { get; set; }
        public LocalDeviceInfo DeviceInfo { get; set; }
    }
    public class LocalDeviceInfo
    {
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }
        public string DeviceManufacturer { get; set; }
        public string DeviceName { get; set; }
        public string Version { get; set; }
        public string VersionNumber { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public string Platform { get; set; }
        public string Idiom { get; set; }
    }
}