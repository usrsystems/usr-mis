namespace USR.ViewModels.RegApi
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

    public class SharedSupervisorRecords
    {
        public int EnumeratorId { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
    }

    public class LocalDeviceInfo
    {
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }
        public string DeviceManufacturer { get; set; }
        public string DeviceName { get; set; }
        public string Version { get; set; }
        public string VersionNumber { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public string Platform { get; set; }
        public string Idiom { get; set; }
    }

    public class TrackDeviceViewModel
    {
        public SecurityCheckVM SecurityDetails { get; set; }
        public List<DevicePositionViewModel> DevicePositions { get; set; }

    }
    public class DevicePositionViewModel
    {

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public string GpsAccuracy { get; set; }
        public bool IsOnline { get; set; }
        public DateTime DeviceTime { get; set; }

    }
}