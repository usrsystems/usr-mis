using System.Collections.Generic;
using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Registration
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
    
}