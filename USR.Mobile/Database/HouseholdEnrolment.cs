using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class HouseholdEnrolment
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public string HouseholdId { get; set; }

        public string ProgrammeId { get; set; }

        public DateTime? EnrolmentDate { get; set; }
    }
}
