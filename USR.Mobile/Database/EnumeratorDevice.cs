using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
   public class EnumeratorDevice
    {

        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public int DeviceId { get; set; }
        public DateTime? ToBeReturnedOn { get; set; }
        public DateTime IssuedOn { get; set; }
        public DateTime? ReturnedOn { get; set; }
        public string Remarks { get; set; }
        public int? StatusId { get; set; }
    }
}
