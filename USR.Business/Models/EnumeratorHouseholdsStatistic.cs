using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class EnumeratorDeviceHouseholdsStatistic
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string HouseholdUniqueId { get; set; }
        public int EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
        public int HouseholdSize { get; set; }
        public DateTime? CreatedOn { get; set; }
        public bool DeclinedRegistration { get; set; }
        public bool SharedWithSupervisor { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public string AppBuild { get; set; }
        public string AppVersion { get; set; }
    }

    public class SupervisorDeviceHouseholdsStatistic
    {
        public int Id { get; set; }
        public int SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string HouseholdUniqueId { get; set; }
        public int EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
        public int HouseholdSize { get; set; }
        public bool DeclinedRegistration { get; set; }
        public DateTime? SharedOn { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UploadedOn { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public string AppBuild { get; set; }
        public string AppVersion { get; set; }
    }
}
