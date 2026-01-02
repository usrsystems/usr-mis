using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.RegApi
{
    public class HouseholdSearchViewModel
    {
        public string Srn { get; set; }
        public string PhoneNumber { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }
    }

    public class DeclinedHouseholdQuery
    {
        public string Name { get; set; }
        public int EnumerationAreaId { get; set; }
    }
}
