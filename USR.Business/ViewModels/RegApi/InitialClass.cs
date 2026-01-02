using System.Collections.Generic;

namespace USR.ViewModels.RegApi
{
    public class InitialClass
    {

         public class InitialSetup
        {
            public EnumeratorVm Enumerator { get; set; }
            public List<RegistrationPeriodCentresVM> RegistrationPeriodCentres { get; set; }
            public List<RegistrationCentresVM> RegistrationCentres { get; set; }
            public List<CountyVm> Counties { get; set; }
            public List<VillageVm> Villages { get; set; }
            public List<StateVm> States { get; set; }
            public List<TownVm> Towns { get; set; }
            public List<RegionVm> Regions { get; set; }
            public List<DistrictVm> Districts { get; set; }
            public List<LocationVm> Locations { get; set; }
            public List<SubLocationVm> SubLocations { get; set; }
            public List<SystemCodeVm> SystemCodes { get; set; }
            public List<SystemCodeDetailVm> SystemCodeDetails { get; set; }
            public List<ProgrammeVm> Programmes { get; set; }
            public CountyVm County { get; set; }
            public ConstituencyVm Constituency { get; set; }
            public string Error { get; set; }
        }

        public class InitialSetupVm : InitialSetup
        {


        }

        public class LoginVM
        {
            public string UserId { get; set; }
            public string Pin { get; set; }
            public string Id { get; set; }
        }

        public class TabEnvironment
        {

            public string DeviceId { get; set; }
            public string DeviceModel { get; set; }
            public string DeviceManufacturer { get; set; }
            public string DeviceName { get; set; }
            public string Version { get; set; }
            public string VersionNumber { get; set; }
            public string AppVersion { get; set; }
            public string AppBuild { get; set; }
            public string Platform { get; set; }
            public string Idiom { get; set; }
            public bool IsDevice { get; set; }
        }
    }
}
