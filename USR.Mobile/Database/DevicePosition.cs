using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class DevicePosition
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string Altitude { get; set; }
        public string Accuracy { get; set; }
        public bool IsOnline { get; set; }
        public DateTime DeviceTime { get; set; }
    }
}
