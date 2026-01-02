using USR.Business.Models;
using USR.ViewModels.Enumerators;

namespace USR.ViewModels.Automapper
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            CreateMap<ApplicationUser, ApplicationUser>().ReverseMap();
            CreateMap<DataCollectionFirmDevice, CreateThirdPartyDevicesViewModel>().ReverseMap();
            CreateMap<EnumeratorDevice, CreateEnumeratorDevicesViewModel>().ReverseMap();
        }
    }
}