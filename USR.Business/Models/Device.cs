namespace USR.Business.Models
{
    [LocalizedModel]
    public class Device : ModifyFields
    {
        public int Id { get; set; }
        [Display(Name = "Serial Number"), Required]
        public string SerialNumber { get; set; }

        [Display(Name = "Device Name"), Required]
        public string Name { get; set; }
        [Display(Name = "Type of Device"), Required]
        public int TypeId { get; set; }
        public SystemCodeDetail Type { get; set; }

        [Display(Name = "Device No.")]
        public string Number { get; set; }

        [Display(Name = "Is Active?")]
        public bool IsActive { get; set; }

        public string DisplayName => Name + " - " + SerialNumber;

        [DisplayName("Bluetooth Address")]

        public string BluetoothAddress { get; set; }
        [DisplayName("Remarks")]
        public string Remarks { get; set; }

        [Display(Name = "Blacklisted?")]
        public bool Blacklisted { get; set; }

        [Display(Name = "Last Day Used")]
        public DateTime? LastActivityDate { get; set; }

        [Display(Name = "InActive Days")]
        public int DaysUnused
        {
            get
            {
                if (LastActivityDate.HasValue)
                {
                    return (DateTime.Now - LastActivityDate.Value).Days;
                }
                return 0;
            }
        }

        [Display(Name = "Device OS Type")]
        public string OperatingSystemType { get; set; }

        [Display(Name = "Android API Level")]
        public int? APILevelId { get; set; }

        public SystemCodeDetail APILevel { get; set; }

        [Display(Name = "Device Model")]
        public string ModelName { get; set; }

        [Display(Name = "Brand Name")]
        public string BrandName { get; set; }

        [Display(Name = "Reason For Blacklisting")]
        public int? ReasonForBlackListingId { get; set; }

        public int? BatchImportId { get; set; }

        public string Reasons { get; set; }

        public SystemCodeDetail ReasonForBlackListing { get; set; }
    }

    public class EnumeratorDevice : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Assigned User"), Required]
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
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
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Reason")]
        public int? ReasonId { get; set; }
        public SystemCodeDetail Reason { get; set; }

        [DisplayName("Received By")]
        public ApplicationUser ReceivedBy { get; set; }
        public string ReceivedById { get; set; }

    }


    public class DevicePosition
    {
        public int Id { get; set; }

        [DisplayName("Device Name")]
        public int DeviceId { get; set; }

        [DisplayName("Enumertor Name")]
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }

        public Device Device { get; set; }

        [DisplayName("Longitude")]
        public string Longitude { get; set; }

        [DisplayName("Latitude")]
        public string Latitude { get; set; }

        [DisplayName("Altitude")]
        public string Altitude { get; set; }

        [DisplayName("Accuracy")]
        public string Accuracy { get; set; }

        [DisplayName("Is Online")]
        public bool IsOnline { get; set; }

        [DisplayName("Device Time")]
        public DateTime DeviceTime { get; set; }

    }



    public class DataCollectionFirmDevice : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Assign To Partner"), Required]
        public int PartnerId { get; set; }
        public Partner Partner { get; set; }

        [DisplayName("Device"), Required]
        public int DeviceId { get; set; }
        public Device Device { get; set; }

        [DisplayName("Date Issued"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime IssuedOn { get; set; }

        [DisplayName("Date to be Returned"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ToBeReturnedOn { get; set; }
        [DisplayName("Received By")]
        public ApplicationUser ReceivedBy { get; set; }
        public string ReceivedById { get; set; }

        [DisplayName("Date Returned")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ReturnedOn { get; set; }
        [DisplayName("Remarks")]
        public string Remarks { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }


    public class MasterDevicesImport : ApprovalFields
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }

        [DisplayName("Status")]
        public SystemCodeDetail Status { get; set; }

        [DisplayName("File Name")]
        public string FileName { get; set; }

        [DisplayName("File Path")]
        public string FilePath { get; set; }

        [DisplayName("Notes")]
        public string Notes { get; set; }

        [DisplayName("Imported Records")]
        public int? Records { get; set; }
    }
}