using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.IBR
{
    public class BeneficiaryEnrollmentViewModel :PagerReportField
    {
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Last Name")]
        public string LastName { get; set; }

        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }

        [DisplayName("Fourth Name")]
        public string FourthName { get; set; }

        [DisplayName("Phone No")]
        public string BenePhoneNumber { get; set; }

        [DisplayName("Enrollment Date")]
        public DateTime EnrolmentDate { get; set; }

        [DisplayName("Beneficiary No")]
        public string BeneficiaryNo { get; set; }

        [DisplayName("Date of Birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateofBirth { get; set; }

        [DisplayName("Enrollment Status")]
        public string EnrolmentStatus { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("State")]
        public string State { get; set; }
        [DisplayName("States")]
        public List<int> StateIds { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }
        [DisplayName("Regions")]
        public List<int> RegionIds { get; set; }
        [DisplayName("Districts")]
        public List<int> DistrictIds { get; set; }

        [DisplayName("Total Beneficiaries")]
        public int TotalBeneficiaries { get; set; }

        [DisplayName("Total Households Shared")]
        public int TotalDataRequests { get; set; }

        [DisplayName("Gender")]
        public string Gender { get; set; }

        [DisplayName("Programme Name")]
        public string Programme { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }

        [DisplayName("Registration Date")]
        public DateTime RegistrationDate { get; set; }

        [DisplayName("Location Name")]
        public string GeographicalLocation { get; set; }

        [DisplayName("Srn")]
        public string Srn { get; set; }

        [DisplayName("Amount")]
        public string Amount { get; set; }

        [DisplayName("Benefit Type")]
        public string BenefitType { get; set; }


        [DisplayName("Payment Date")]
        public DateTime PaymentDate { get; set; }

        [DisplayName("Name")]
        public string NameSearch { get; set; }

        public IPagedList<EnrolledBeneficiaryView> BeneficiaryEnrollments { get; set; }

        public List<EnrolledBeneficiaryView> BeneficiaryEnrollmentsList { get; set; }

        public IPagedList<ExitedBeneficiaryView> BeneficiaryExits { get; set; }

        public List<ExitedBeneficiaryView> BeneficiaryExitsList { get; set; }

        public IPagedList<BeneficiaryPaymentsView> BeneficiaryPayments { get; set; }

        public List<BeneficiaryPaymentsView> BeneficiaryPaymentsList { get; set; }

        public IPagedList<BeneficiaryAnalysisView> BeneficiariesAnalysis { get; set; }

        public List<BeneficiaryAnalysisView> BeneficiariesAnalysisList { get; set; }
    }
}
