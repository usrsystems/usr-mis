using System.Collections.Generic;
using QA.Mobile.Models;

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