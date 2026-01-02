using Android.Bluetooth;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Models;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Interface
{
    public interface IBluetoothService
    {
        Task<ObservableCollection<BluetoothDevice>> StartScan();
        Task<ObservableCollection<BluetoothDevice>> GetAllUnpairedDevices();
        Task<DataExchangeResponse> ExecuteShareHouseholdsData(BluetoothDevice device);
    }
}
