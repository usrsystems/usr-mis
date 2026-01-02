using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

using X.PagedList;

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
        [DisplayName("Phone Number"), StringLength(12), MaxLength(12),MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }
        public string Email { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public EnumeratorDevice EnumeratorDevice { get; set; }
       
        public IPagedList<EnumeratorDevice> EnumeratorDevices { get; set; }


    }

    [LocalizedModel]
    public class CreateEnumeratorDevicesViewModel : PagerReportField
    {
        [DisplayName("User Group")]
        public string RoleId { get; set; }
        public int Id { get; set; }

        [DisplayName("Assign To (Enumerator / Supervisor)"), Required]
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
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [DisplayName("Phone Number"), StringLength(12), MaxLength(12),MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Device Name")]
        public string Name { get; set; }
        public string Email { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }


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
        public IPagedList<Device> Devices { get; set; }

    }

}