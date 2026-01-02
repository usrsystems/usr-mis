using Android.Bluetooth;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Models;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Interface
{
    public interface IBluetoothService
    {
        Task<ObservableCollection<BluetoothDevice>> StartScan();
        Task<ObservableCollection<BluetoothDevice>> GetAllUnpairedDevices();
        Task<DataExchangeResponse> ExecuteShareHouseholdsData(BluetoothDevice device);
    }
}
