using AutoMapper;
using USR.Business.Models;

namespace USR.Web.Models.Automapper
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            CreateMap<ApplicationUser, ApplicationUser>().ReverseMap();
        }
    }
}