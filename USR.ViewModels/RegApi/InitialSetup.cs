using USR.Business.Models;

namespace  USR.ViewModels.RegApi
{
    public class InitialSetupVM
    {
        public EnumeratorFingerPrint EnumeratorFingerPrint { get; set; }
        public MobileAppUsersView Enumerator { get; set; }
        public List<EnumeratorDevicesVM> EnumeratorDevices { get; set; }
        public List<EnumeratorDevicesVM> SupervisorDevices { get; set; }
        public MobileAppUsersView Supervisor { get; set; }
        public List<MobileAppUsersView> SupervisorMembers { get; set; }
        public List<StatesVm> States { get; set; }
        public List<RegionVm> Regions { get; set; }
        public List<DistrictVm> Districts { get; set; }
        public List<SystemCodeVm> SystemCodes { get; set; }
        public List<SystemCodeDetailVm> SystemCodeDetails { get; set; }
        public List<Device> Devices { get; set; }
        public List<EnumeratorDevicesVM> MembersDevices { get; set; }
        public List<Roles> Roles { get; set; }
        public List<CommunityVM> Communities { get; set; }

        public List<EnumerationAreaCommunityVM> EnumerationAreaCommunities { get; set; }
        public List<SystemSetting> SystemSetting { get; set; }
        public List<MasterName> MasterNames { get; set; }
        public List<EnumeratorFingerPrintVM> EnumeratorFingerPrints { get; set; }
        public string Error { get; set; }
        public LoginResultsVm Token { get; set; }
        public List<CRFQuestion> CRFQuestions { get; set; }
        public string ErrorDescription { get; set; }
    }
}