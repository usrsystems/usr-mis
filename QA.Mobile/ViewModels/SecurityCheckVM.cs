using System;
using System.Collections.Generic;
using System.Text;

namespace QA.Mobile.ViewModels
{
    public class SecurityCheckVM
    {
        public string DeviceSerial { get; set; }
        public int? EnumerationAreaId { get; set; }
        public string UserName { get; set; }
        public LocalDeviceInfo DeviceInfo { get; set; }
        public int TotalApprovedHouseholds { get; set; }
        public int HouseholdsPendingReviews { get; set; }
        public int TotalRejectedHouseholds { get; set; }
        public int TotalDeclinedHouseholds { get; set; }
        public List<SharedSupervisorRecords> ApprovedSharedSupervisorRecords { get; set; }
        public List<SharedSupervisorRecords> DeclinedSharedSupervisorRecords { get; set; }
    }

    public class LocalDeviceInfo
    {
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }
        public string DeviceManufacturer { get; set; }
        public string DeviceName { get; set; }
        public string Version { get; set; }
        public bool IsDevice { get; set; }
        public string VersionNumber { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public string Platform { get; set; }
        public string Idiom { get; set; }
    }

    public class UserDetailsVM
    {
        public string UserName { get; set; }
        public int? RegistrationPoint { get; set; }
    }


    public class SharedSupervisorRecords
    {
        public int EnumeratorId { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
    }
}
