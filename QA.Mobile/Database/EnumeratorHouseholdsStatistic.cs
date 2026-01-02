using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QA.Mobile.Database
{
    public class EnumeratorHouseholdsStatistic
    {
        [PrimaryKey,Unique,AutoIncrement]
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public string HouseholdUniqueId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int StatusId { get; set; }
        public int HouseholdSize { get; set; }
        public DateTime? CreatedOn { get; set; }
        public bool DeclinedRegistration { get; set; }
        public bool SharedWithSupervisor { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
    }


    public class SupervisorHouseholdsStatistic
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int SupervisorId { get; set; }
        public int EnumeratorId { get; set; }
        public string HouseholdUniqueId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int StatusId { get; set; }
        public int HouseholdSize { get; set; }
        public bool DeclinedRegistration { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UploadedOn { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
    }
    public class EnumeratorShadowingStatistic
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public string UniqueId { get; set; }
        public DateTime? ShadowingDate { get; set; }
    }
}
