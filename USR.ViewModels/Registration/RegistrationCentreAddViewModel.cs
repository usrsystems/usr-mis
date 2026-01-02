using USR.Business.Views;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class RegistrationCentreAddViewModel
    {
        public int Id { get; set; }

        [DisplayName("Centre Code")] public string Code { get; set; }
        [DisplayName("Centre Name")] public string Name { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }

        [DisplayName("Community")] public int? CommunityId { get; set; }

        [DisplayName("Number of households estimated to be registered ")]
        public int? Target { get; set; }
        public RegistrationCentre Centre { get; set; }
        public List<RegistrationPeriodCentresView> Centres { get; set; }
        public List<RegistrationPeriodCentre> PeriodCentres { get; set; }
        public int[] Ids { get; set; }
        public int[] Targets { get; set; }

        public RegistrationPeriodCentre Period { get; set; }
        public List<RegistrationPeriodCentre> Periods { get; set; }

        [DisplayName("Status")] public int? StatusId { get; set; }

        [DisplayName("Start Date")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        public DateTime? EndDate { get; set; }
    }
}