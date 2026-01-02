using System.ComponentModel.DataAnnotations;
using USR.Business.Views;

namespace  USR.ViewModels
{
    public class ApiStatus
    {
        public string Description { get; set; }
        [Display(Name = "Status ID")]
        public int? StatusId { get; set; }
        public string Code { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int HouseholdId { get; set; }
        public bool ResultStatus { get; set; }
    }
    public class DeviceLocationApiStatus
    {
        public string Description { get; set; }
        [Display(Name = "Status ID")]
        public int? StatusId { get; set; }
        public string Code { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int HouseholdId { get; set; }
        public bool ResultStatus { get; set; }
        public List<EnumeratorMobileHouseholdsStatisticView> EnumeratorStatistics { get; set; }
        public List<SupervisorMobileHouseholdsStatisticView> SupervisorStatistics { get; set; }
    }
}