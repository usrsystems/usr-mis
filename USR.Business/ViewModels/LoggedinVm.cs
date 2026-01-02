
using USR.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.ViewModels
{
	public class FakeLoginVm
	{
		public string UserId { get; set; }
		public string PasswordHash { get; set; }
	}
	public class ErrorApi:PaginationFilter
	{
		public bool ResultStatus { get; set; }
		public string Error { get; set; }
		public string ErrorDescription { get; set; }
	}

    public class PaginationFilter
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public PaginationFilter()
        {
            this.PageNumber = 1;
            this.PageSize = 1000;
        }
        public PaginationFilter(int pageNumber, int pageSize)
        {
            this.PageNumber = pageNumber < 1 ? 1 : pageNumber;
            this.PageSize = pageSize > 1000 ? 1000 : pageSize;
        }
    }

    public class ApiResultsVm : ErrorApi
	{
		public bool SuccessStatus { get; set; }
	}
	public class LoginResultsVm : ApiResultsVm
	{
		public Enumerator User{ get; set; }

		public string SuperVisorName { get; set; }

		public string email { get; set; }

		public string username { get; set; }

		public string Token { get; set; }

		public DateTime TokenIssuedDate { get; set; }

		public int TokenExpiryHours { get; set; }

		public DateTime TokenExpiryDate { get; set; }
	}
	public class LoggedinVm : ErrorApi
	{
		public int UserId { get; set; }
		public string NationalIdNo { get; set; }
		public int SubLocationId { get; set; }
		public string PasswordHash { get; set; }
	}
	
	public class Token
	{
		public string TokenString { get; set; }

		public int TokenExpiryHours { get; set; }

		public DateTime TokenExpiryDate { get; set; }

		public DateTime TokenIssuedDate { get; set; }

		public Enumerator User { get; set; }
	}
}
