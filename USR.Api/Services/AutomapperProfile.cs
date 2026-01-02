using USR.ViewModels.Account;

namespace USR.Services.Extensions
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            CreateMap<RegisterViewModel, ApplicationUser>().ReverseMap();
            CreateMap<Household, HouseholdVm>().ReverseMap();
            CreateMap<HouseholdViewModel, Household>().ReverseMap();
            CreateMap<HouseholdVm, DataExchangeHouseholdVm>().ReverseMap();
            CreateMap<ApplicationUser, RegisterViewModel>().ReverseMap();
            CreateMap<Household,DataExchangeHouseholdVm > ().ReverseMap();
            CreateMap<HouseholdMember,HouseholdMemberExchangeVM>().ReverseMap();
            CreateMap<HouseholdAsset,HouseholdAssetExchangeVM>().ReverseMap();
            CreateMap<HouseholdIncome,HouseholdIncomeExchangeVM>().ReverseMap(); 
            CreateMap<HouseholdService,HouseholdServiceExchangeVM>().ReverseMap();
            CreateMap<HouseholdServiceViewModel, HouseholdService > ().ReverseMap();
            CreateMap<HouseholdCharacteristic, HouseholdCharacteristicExchangeVM>().ReverseMap();
            CreateMap<HouseholdCharacteristicViewModel, HouseholdCharacteristic > ().ReverseMap();
            CreateMap<HouseholdMonthAway, HouseholdMonthAwayExchangeVM>().ReverseMap();
            CreateMap<EnumeratorVm, Enumerator>().ReverseMap();
            CreateMap<Enumerator, EnumeratorVm>().ReverseMap();
            CreateMap<ThirdPartyHousehold, ThirdPartyHouseholdViewModel>().ReverseMap();

        }
    }
}