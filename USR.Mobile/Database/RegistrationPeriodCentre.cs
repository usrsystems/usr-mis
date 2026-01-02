using AutoMapper.Configuration.Annotations;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class RegistrationPeriodCentre
    {

        [PrimaryKey,Unique,AutoIncrement]
        public int Id { get; set; }
        public int PeriodId { get; set; }
        public int CentreId { get; set; }
        public int Target { get; set; }
    }
}
