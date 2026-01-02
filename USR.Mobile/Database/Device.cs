using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class Devices
    {
        [PrimaryKey,Unique,AutoIncrement]
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public string Name { get; set; }
        public int TypeId { get; set; }
        public string Number { get; set; }
        public bool IsActive { get; set; }
        public string BluetoothAddress { get; set; }

    }
}
