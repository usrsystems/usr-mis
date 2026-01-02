using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using USR.Business.Views;
using X.PagedList;

namespace USR.ViewModels.CommunityValidation
{
    [LocalizedModel]
    public class CvListViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationPointId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public CommunityValidationList List { get; set; }
        public IPagedList<CommunityValidationList> Lists { get; set; }

    }
    [LocalizedModel]
    public class CvListDetailsViewModel : PagerFields
    {
        public int Id { get; set; }
        public CommunityValidationList List { get; set; }
        public CommunityValidationListDetail Detail { get; set; }
        public IEnumerable<CommunityValidationListDetail> Details { get; set; }
        [DisplayName("Reason")]
        public int ReasonId { get; set; }
        public SystemCodeDetail SystemCodeDetail { get; set; }
        public string Remarks { get; set; }
        public CvListDetailView DetailView { get; set; }
        [DisplayName("Signed Validation List")]
        public string SignedValidationList { get; set; }
    }
    [LocalizedModel]
    public class CvListApprovalViewModel 
    {
        public int Id { get; set; }
        public CommunityValidationList List { get; set; }
        public string Remarks { get; set; }
        [Required]
        [DisplayName("Signed Validation List")]
        public string SignedValidationList { get; set; }
    }
    [LocalizedModel]
    public class CvDownloadViewModel 
    {
        public int Id { get; set; }
        public string Community { get; set; }
        public string Status { get; set; }
        public CvListDetailView DetailView { get; set; }
        public IEnumerable<CvListDetailView> Details { get; set; }
    }
   
}