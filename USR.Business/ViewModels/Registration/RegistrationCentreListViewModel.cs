using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class RegistrationCentreListViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Centre Code")] public string Code { get; set; }
        [DisplayName("Centre Name")] public string Name { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        public RegistrationCentre Centre { get; set; }
        public IPagedList<RegistrationCentre> Centres { get; set; }
        public int[] Ids { get; set; }
        public int[] Targets { get; set; }
    }
}