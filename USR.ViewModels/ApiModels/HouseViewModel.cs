using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.ApiModels
{
    public class HouseViewModel: ErrorApi
    {
        public Household Household { get; set; }
        public HouseholdCharacteristic HouseholdCharacteristics { get; set; }
        public bool SuccessStatus { get; set; }
    }
    public class DataSharingHouseholdsVm : ErrorApi
    {
        public IPagedList<HouseholdDataRequestView> Households { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
    }
    public class DynamicDataSharingHouseholdsVm : ErrorApi
    {
        public dynamic Households { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
    }
}
