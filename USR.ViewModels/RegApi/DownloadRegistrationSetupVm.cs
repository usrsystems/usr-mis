using USR.Business.Models;
using  USR.ViewModels.MobileApp;
using  USR.ViewModels.Registration;
using X.PagedList;

namespace  USR.ViewModels.RegApi
{

    public class ThirdPartyDownloadHouseholdRegistrationSetupVm : ErrorApi
    {
        public IPagedList<ThirdPartyHouseholdViewModel> Households { get; set; }
    }
    public class DownloadHouseholdRegistrationSetupVm : ErrorApi
    {
        public IPagedList<HouseholdDownloadViewModel> Households { get; set; }
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
    }

    public class DownloadRejectedHouseholdRegistrationSetupVm : ErrorApi
    {
        public IPagedList<Household> Households { get; set; }
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
    }
    public class DownloadRegistrationSetupVm : ErrorApi
    {
        public List<Household> Households { get; set; }
        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<HouseholdCharacteristic> HouseholdCharacteristics { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public List<HouseholdService> HouseholdServices { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
    }
    public class DownloadRegistrationUpdatesVm : ErrorApi
    {
        public IPagedList<Household> Households { get; set; }
        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<HouseholdCharacteristic> HouseholdCharacteristics { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public List<HouseholdService> HouseholdServices { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }

    }
    public class DownloadRegistrationRelatedDataVm
    {

        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<HouseholdCharacteristic> HouseholdCharacteristics { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public List<HouseholdService> HouseholdServices { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }

        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public List<Household> Households { get; set; }
    }
    public class DownloadRegistrationUpdatesRelatedDataVm
    {

        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<HouseholdCharacteristic> HouseholdCharacteristics { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public List<HouseholdService> HouseholdServices { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }

        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public List<Household> Households { get; set; }
    }
    public class VerificationVisitsData : ErrorApi
    {
        public IPagedList<Household> Household { get; set; }
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
        public List<VerificationVisitsHousholdVM> HouseholdDetails { get; set; }
    }

    public class DataExchangeRegistrationDataVm : ErrorApi
    {
        public List<DataExchangeHouseholdVm> Households { get; set; }
    }


    public class DownloadDeclinedRegistrationVm : ErrorApi
    {
        public DeclinedRegistration DeclinedRegistration { get; set; }
    }
}
