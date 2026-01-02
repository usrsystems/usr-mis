using System.Collections.Generic;
using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using USR.Business.Views;
using X.PagedList;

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
        [DisplayName("Number of households estimated to be registered ")] 
        public int? Target { get; set; }
        public RegistrationCentre Centre { get; set; }
        public List<RegistrationPeriodCentresView> Centres { get; set; }
        public List<RegistrationPeriodCentre> PeriodCentres { get; set; }
        public int[] Ids { get; set; }
        public int[] Targets { get; set; }

        public RegistrationPeriodCentre Period { get; set; }
        public List<RegistrationPeriodCentre> Periods { get; set; }
    }
}