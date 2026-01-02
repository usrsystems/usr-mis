using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class HouseholdMonthAway
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int HouseholdId { get; set; }

        [Ignore]
        public Registration Household { get; set; }
        public int MonthId { get; set; }

        [Ignore]
        public List<HouseholdMonthAway> Months { get; set; }

        [Ignore]
        public SystemCodeDetail Month { get; set; }

    }

}
