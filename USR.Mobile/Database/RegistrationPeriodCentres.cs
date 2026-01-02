using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class RegistrationPeriodCentres
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }

        public int PeriodId { get; set; }

        public int CentreId { get; set; }

        public int Target { get; set; }
    }
}
