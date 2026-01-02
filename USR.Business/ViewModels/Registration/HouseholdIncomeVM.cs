using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.Api.ViewModels
{
    public class HouseholdIncomeVM
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }

        public int IncomeTypeId { get; set; }

    }
}
