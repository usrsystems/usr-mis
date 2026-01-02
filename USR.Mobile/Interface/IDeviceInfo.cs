using System.Collections.Generic;
using USR.Mobile.Models;

namespace BaxMIS.Mobile.Interface
{
    public interface IDeviceInfo
    {
        string GetPhoneNumber();
        string GetIdentifier();
        string GetCellInfo();
        int GetPhoneCount();
        string GetImei();
        List<DeviceInfoVm> GetMyPhoneNumber();
    }
}