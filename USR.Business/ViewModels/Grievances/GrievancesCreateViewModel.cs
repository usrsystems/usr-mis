using DbLocalizationProvider.Abstractions;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;


namespace USR.ViewModels.Grievances
{
    [LocalizedModel]
    public class GrievancesCreateViewModel : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Name of Complainer")] public string ReceiverName { get; set; }
        [DisplayName("Address of Complainer")] public string ReceiverAddress { get; set; }        
        [DisplayName("Telephone of Complainer")] public string ReceiverTelephone { get; set; }
        [DisplayName("Grievance Description")] public string GrievanceDescription { get; set; }
        //public int? AdmissibilityId { get; set; }     
        [DisplayName("Status")] public int? StatusId { get; set; }
        [DisplayName("Sex")] public int? SexId { get; set; }
        [DisplayName("National ID")] public string NationalId { get; set; }
        [DisplayName("District")] public int DistrictId { get; set; }
        [DisplayName("If not a new Grievance, Click to Select Grievance Number")] public bool IsAppeal { get; set; }
        [DisplayName("Grievance #")] public int GrievanceId { get; set; }

        [DisplayName("Date Complained")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateReceived { get; set; }

        public Household Households { get; set; }
    }
}
