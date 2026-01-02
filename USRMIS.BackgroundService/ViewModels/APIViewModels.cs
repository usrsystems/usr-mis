

namespace USRMIS.BackgroundService.ViewModels
{
	public class ApiStatus
	{
		public string Message { get; set; }
		public string StatusId { get; set; }
		public string Code { get; set; }
	}
	public class ErrorResponseVm
	{
		public string error { get; set; }
		public string error_description { get; set; }
	}
	public class LoginRequestVm
	{

		public string? secret { get; set; }
		public string? key { get; set; }
		public string? Url { get; set; }
	}
	public class LoginResponseVm : ErrorResponseVm
	{
		public int ttl { get; set; }
		public string access_token { get; set; }
		public string error { get; set; }
	}

	public class TokenResponse
	{
		public int ttl { get; set; }
		public string access_token { get; set; }
		public string error { get; set; }
	}

	public class GenericResponseVm : ErrorResponseVm
	{
		public string Code { get; set; }
		public int? DuplicateCount { get; set; }
		public int? InsertedCount { get; set; }
		public List<Invalidrow> InvalidRows { get; set; }
		public string Message { get; set; }
	}

	public class Invalidrow
	{
		public Errors errors { get; set; }
		public string enrolment_no { get; set; }
	}

	public class Errors
	{
		public List<string> enrolment_no { get; set; }
	}





	public class Programme
	{
		public int Id { get; set; }
		public string Code { get; set; }
		public string Name { get; set; }
	}
	public class CaseUpdateRequestViewModel
	{
		public string ReferenceNo { get; set; }
		public string EnrolmentNo { get; set; }
		public string ChangeTypeCode { get; set; }
		public string PriReciFirstName { get; set; }
		public string PriReciMiddleName { get; set; }
		public string PriReciSurname { get; set; }
		public string PriReciSex { get; set; }
		public string PriReciNationalIdNo { get; set; }
		public string PriReciDob { get; set; }
		public string PriReciMobileNo1 { get; set; }
	}

	public class CaseUpdateResponseViewModel : ApiStatus
	{
		public string ReferenceNo { get; set; }
	}



	public class PayrollBatchViewModel
	{
		public string PaymentCycleId { get; set; }
		public string PaymentCycleName { get; set; }
		public string ProgrammeCode { get; set; }
		public string BatchId { get; set; }
		public List<EcsPayrollViewModel> Payroll { get; set; }
	}

	public class EcsPayrollViewModel
	{
		public string EnrolmentNo { get; set; }
		public string Amount { get; set; }
	}

	public class EcsPayrollResponseModel
	{
		public string Code { get; set; }
		public int DuplicateCount { get; set; }
		public int InsertedCount { get; set; }
		public string[] InvalidRows { get; set; }
		public string Message { get; set; }
	}



	public class RequestBatchResend
	{
		public int PaymentCycleId { get; set; }
		public string ProgrammeCode { get; set; }
		public string BatchId { get; set; }
	}

	public class EnrolmentHeader : EnrolmentBatchViewModel
	{
		public int Id { get; set; }

	}
	public class EnrolmentBatchViewModel
	{
		public string BatchNo { get; set; }
		public string Constituency { get; set; }
		public string District { get; set; }
		public string County { get; set; }
		public string Division { get; set; }
		public string Location { get; set; }
		public string SubLocation { get; set; }
		public string Programme { get; set; }
		public List<EnrolmentDetail> EnrolmentDetails { get; set; }
	}

	public class EnrolmentDetail
	{
		public string EnrolmentNo { get; set; }
		public string ProgrammeNo { get; set; }
		public string BeneFirstName { get; set; }
		public string BeneMiddleName { get; set; }
		public string BeneSurname { get; set; }
		public string BeneIdNo { get; set; }
		public string BeneSex { get; set; }
		public string BeneDoB { get; set; }

	}
}