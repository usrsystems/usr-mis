using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;

namespace USR.ViewModels.RegApi
{
    public class InitialSetup
    {
        public EnumeratorVm Enumerator { get; set; }
        public List<EnumeratorDevicesVM> EnumeratorDevices { get; set; }
        public List<EnumeratorDevicesVM> SupervisorDevices { get; set; }
        public EnumeratorVm Supervisor { get; set; }
        public List<Enumerator> SupervisorMembers { get; set; }
        public List<RegistrationPeriodCentresVM> RegistrationPeriodCentres { get; set; }
        public List<RegistrationCentresVM> RegistrationCentres { get; set; }
        public List<RegistrationPeriodVM> RegistrationPeriods { get; set; }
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
        public List<Device> Devices { get; set; }
        public List<EnumeratorDevicesVM> MembersDevices { get; set; }
        public CountyVm County { get; set; }
        public ConstituencyVm Constituency { get; set; }
        public List<Roles> Roles { get; set; }
        public List<CommunityVM> Communities { get; set; }
        public List<SystemSetting> SystemSetting { get; set; }
        
        public string Error { get; set; }
        public string ErrorDescription { get; set; }

    }
    public class InitialSetupVM : InitialSetup
    {


    }

}