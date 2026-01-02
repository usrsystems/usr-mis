using System.ComponentModel;
using USR.Business.Models;
using USR.Business.Views;
using X.PagedList;

namespace  USR.ViewModels.Registration
{
    [LocalizedModel]
    public class RegistrationCentreListViewModel : PagerFields
    {
        public int Id { get; set; }
        [DisplayName("Patner Id ")] public int? PartnerId { get; set; }
        [DisplayName("Centre Code")] public string Code { get; set; }
        [DisplayName("Centre Name")] public string Name { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }

        [DisplayName("Community")] public int? CommunityId { get; set; }
        public RegistrationCentre Centre { get; set; }
        public IPagedList<RegistrationCentre> Centres { get; set; }

        public RegistrationPeriodCentresView PartnerCentre { get; set; }
        public IPagedList<RegistrationPeriodCentresView> PartnerCentres { get; set; }
        public int[] Ids { get; set; }
        public int[] Targets { get; set; }
    }
}