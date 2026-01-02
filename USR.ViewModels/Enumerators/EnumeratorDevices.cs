using System.Data;
using USR.ViewModels.Dashboards;

namespace USR.ViewModels.Enumerators
{
    [LocalizedModel]
    public class EnumeratorDevicesViewModel : PagerReportField
    {
        [DisplayName("User Group")]
        public string RoleId { get; set; }
        public int Id { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [DisplayName("Phone Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }
        public string Email { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        [DisplayName("Type")]
        public int? TypeId { get; set; }

        [DisplayName("Serial number")]
        public string SerialNumber { get; set; }
        [DisplayName("User Role")]
        public int? UserRoleId { get; set; }

        [DisplayName("Assigned User")]
        public int? EnumeratorId { get; set; }
        public EnumeratorDevice EnumeratorDevice { get; set; }
        public UnAssignedDevicesView UnAssignedDevice { get; set; }

        public DataCollectionFirmDevice FirmDevice { get; set; }

        [DisplayName("Returned On"), Required]
        public DateTime? ReturnedOn { get; set; }
        [DisplayName("Remarks")]
        public string Remarks { get; set; }
        public IPagedList<EnumeratorDevice> EnumeratorDevices { get; set; }
        public List<EnumeratorDevice> EnumeratorDevicesList { get; set; }
        public IPagedList<UnAssignedDevicesView> UnAssignedDevices { get; set; }

        public IPagedList<DataCollectionFirmDevice> FirmDevices { get; set; }

        [DisplayName("Partner")]
        public int? PartnerId { get; set; }

        [DisplayName("Enumerator Name")]
        public string EnumeratorName { get; set; }

    }


    public class DataCollectionFirmDevicesViewModel : PagerReportField
    {
        [DisplayName("User Group")]
        public string RoleId { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }
        public int Id { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [DisplayName("Phone Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }
        [DisplayName("Firm Name")]
        public string FirmName { get; set; }
        [DisplayName("Device Serial Number")]
        public string DeviceSerialNumber { get; set; }
        public string Email { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Community")] public int? CommunityId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public DataCollectionFirmDevice DataCollectionFirmDevice { get; set; }

        public IPagedList<DataCollectionFirmDevice> DataCollectionFirmDevices { get; set; }
        public List<DataCollectionFirmDevice> DataCollectionFirmDevicesList { get; set; }
    }

    public class CreateEnumeratorDevicesViewModel : PagerReportField
    {
        [DisplayName("User Group"), Required]
        public string UserTypeId { get; set; }
        public int Id { get; set; }

        [DisplayName("Assign To"), Required]
        public int EnumeratorId { get; set; }
        [DisplayName("State"), Required]
        public int StateId { get; set; }
        [DisplayName("District"), Required]
        public int DistrictId { get; set; }

        [DisplayName("Region"), Required]
        public int RegionId { get; set; }
        
        [DisplayName("Enumeration Area"), Required]
        public int EnumerationAreaId { get; set; }
        public Enumerator Enumerator { get; set; }
        [DisplayName("Device"), Required]
        public int DeviceId { get; set; }
        public Device Device{ get; set; }

        [DisplayName("Partner Name"), Required]
        public int PartnerId { get; set; }

        [DisplayName("Date Issued"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? IssuedOn { get; set; }

        [DisplayName("Date to be Returned"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ToBeReturnedOn { get; set; }

        [DisplayName("Date Returned")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ReturnedOn { get; set; }
        [DisplayName("Remarks")]
        public string Remarks { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [DisplayName("Phone Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }
        public string Email { get; set; }

        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        [DisplayName("Registration Plan")] public int? RegistrationPlanId { get; set; }
        [DisplayName("Type")] public int? TypeId { get; set; }

        public RegistrationPlan RegistrationPeriod { get; set; }

        public string CreatedById { get; set; }
        public DateTime? CreatedOn { get; set; }
    }


    public class CreateThirdPartyDevicesViewModel : PagerReportField
    {
        [DisplayName("User Group")]
        public string RoleId { get; set; }
        public int Id { get; set; }

        [DisplayName("Assign To Partner"), Required]
        public int PartnerId { get; set; }
        public Partner Partner { get; set; }

        [DisplayName("Assign To (Enumerator / Supervisor)"), Required]
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }

        [DisplayName("Device"), Required]
        public int DataCollectionFirmDeviceId { get; set; }

        [DisplayName("Device"), Required]
        public int DeviceId { get; set; }
        public Device Device { get; set; }

        [DisplayName("Date Issued"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime IssuedOn { get; set; }

        [DisplayName("Date to be Returned"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ToBeReturnedOn { get; set; }

        [DisplayName("Date Returned")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ReturnedOn { get; set; }
        [DisplayName("Remarks")]
        public string Remarks { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Quality Assurance Firm")]
        public string PartnerName { get; set; }

        [DisplayName("Phone Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }
        public string Email { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }

        public RegistrationPlan RegistrationPeriod { get; set; }
        public IPagedList<Device> Devices { get; set; }
        public List<int> SelectedRecordIds { get; set; }
    }

    [LocalizedModel]
    public class DevicesListViewModel : PagerReportField
    {
        public int Id { get; set; }

        [DisplayName("Serial Number")]
        public string Serial { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }

        [DisplayName("Device Type")]
        public int? TypeId { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public Device Device { get; set; }

        [DisplayName("Assigned User")]
        public int? EnumeratorId { get; set; }
        public int RecommendedInactivityDays { get; set; } = 0;
        public IPagedList<Device> Devices { get; set; }
        public IPagedList<DataCollectionFirmDevice> DataCollectionFirmDevices { get; set; }
        public DataCollectionFirmDevice DataCollectionFirmDevice { get; set; }

        public IPagedList<DevicePosition> DevicePositions { get; set; }

        public DevicePosition DevicePosition { get; set; }
    }

    public class DevicesImportViewModel
    {
        public DataTable? DataValidations { get; set; }
        public DataTable Table { get; set; }
        public int Rows { get; set; }
        public string Errors { get; set; }
        public int Id { get; set; }
        [Required]
        public int FileTypeId { get; set; }
        public string FilePath { get; set; }

        [DisplayName("Or Specify Uploaded File Name")]
        public string FileName { get; set; }

        [DisplayName("Effective Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EffectiveDate { get; set; }

        [DisplayName("Timestamp")]
        public int Timestamp { get; set; } = (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;

        public MasterDevicesImport MasterDeviceImport { get; set; }

        public List<IdName> SummaryVm { get; set; }


    }


    public class DeviceImportError
    {
        public string Reasons { get; set; }
        public string SerialNumber { get; set; }

        public string Name { get; set; }
        public string Number { get; set; }


    }


    public class DevicePositionViewModel : PagerReportField
    {
        public int Id { get; set; }

        [DisplayName("Enumerator Name ")]
        public int? EnumeratorId { get; set; }


        [DisplayName("Device Name ")]
        public int? DeviceId { get; set; }

        public List<EnumeratorMovement> EnumeratorMovements { get; set; }
    }
    public class DevicePositionDto
    {
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public DateTime SurveyDate { get; set; }
    }

}