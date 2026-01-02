using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class EnumerationAreaClosure
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int EnumerationAreaId { get; set; }
        public string EnumerationAreaName { get; set; }

        public float PercentagePopulation { get; set; }
        public int RegisterdPopulation { get; set; }
        public int EstimatedPopulation { get; set; }
        public int TotalHouseholdMembersRegistered { get; set; }
        public string SupervisorName { get; set; }
        public string VillageCommitteeHeadFirstName { get; set; }
        public string VillageCommitteeHeadSecondName { get; set; }
        public string VillageCommitteeHeadThirdName { get; set; }
        public string VillageCommitteeHeadFourthName { get; set; }
        public string VillageCommitteeHeadIdNumber { get; set; }
        public string VillageCommitteeHeadPhoneNumber { get; set; }
    }
}
