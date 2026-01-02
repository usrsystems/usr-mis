using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class RegistrationErrorLog
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int EnumeratorId { get; set; }
        public DateTime ErrorLogDate { get; set; }
        public string HouseholdHead { get; set; }
    }
    public class ErrorLogVm
    {
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int EnumeratorId { get; set; }
        public string HouseholdHead { get; set; }
    }
}
