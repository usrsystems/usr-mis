using USR.Business.Models;
using USR.Business.Views;

namespace USR.ViewModels.ApiModels
{
	public class FakeLoginVm
	{
		public string UserId { get; set; }
		public string PasswordHash { get; set; }
	}
	public class ErrorApi
	{
        public bool ResultStatus { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public string StatusCode { get; set; }
    }
	public class ListingResultsVm : ErrorApi
	{
		public int? HouseholdId { get; set; }
		public bool SuccessStatus { get; set; }
		public List<EnumeratorMobileHouseholdsStatisticView> EnumeratorStatistics { get; set; }
        public List<SupervisorMobileHouseholdsStatisticView> SupervisorStatistics { get; set; }

    }
    public class ChangePasswordVm : ErrorApi
	{
		public bool SuccessStatus { get; set; }
	}


	public class LoggedinVm : ErrorApi
	{
		public int UserId { get; set; }
		public string NationalIdNo { get; set; }
		public int SubLocationId { get; set; }
		public string PasswordHash { get; set; }
	}

	public class MobileToken
	{
		public string TokenString { get; set; }

		public int TokenExpiryHours { get; set; }

		public DateTime TokenExpiryDate { get; set; }

		public DateTime TokenIssuedDate { get; set; }

		public Enumerator User { get; set; }

    }

}
