using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class HouseholdIncome
    {
        [PrimaryKey,Unique,AutoIncrement]
        public int Id { get; set; }

        public int HouseholdId { get; set; }

        [Ignore]
        public Registration Household { get; set; }

        public int IncomeTypeId { get; set; }

        [Ignore]
        public List<HouseholdIncome> HouseholdIncomes { get; set; }

        [Ignore]
        public SystemCodeDetail IncomeType { get; set; }

        public string IncomeName { get; set; }
    }
}
