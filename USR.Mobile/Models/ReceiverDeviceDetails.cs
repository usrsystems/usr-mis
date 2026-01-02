using System;
using System.Collections.Generic;
using System.Text;
using USR.Mobile.Interface;

namespace USR.Mobile.Models
{
    public class ReceiverDeviceDetails : IDeviceDetails
    {
        private string _name = "";
        private string _mac = "";
        private string _state = "";

        public ReceiverDeviceDetails(string name, string Mac, string State)
        {
            _name = name;
            _mac = Mac;
            _state = State;
        }
        public string Name { get { return _name; } }
        public string MAC { get { return _mac; } }
        public string State
        {
            get { return _state; }
        }
    }
}
