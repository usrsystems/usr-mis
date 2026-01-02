using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    [LocalizedModel]
    public class FeedbackUpdate : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Records")]
        public int RecordsCount { get; set; }

        [DisplayName("File Name")]
        public string FileName { get; set; }

        [DisplayName("File Path")]
        public string FilePath { get; set; }

        [DisplayName("Approval Status")]
        public int StatusId { get; set; }

        [DisplayName("Status Changed By")]
        public string StatusChangedById { get; set; }

        public DateTime? DateStatusChanged { get; set; }

        [DisplayName("Status Change Remarks")]
        public string StatusChangeRemarks { get; set; }

        public bool Processed { get; set; }

        [DisplayName("Date Processed")]
        public DateTime? DateProcessed { get; set; }

        public SystemCodeDetail Status { get; set; }

        [JsonIgnore]
        public List<FeedbackUpdateDetail> FeedbackUpdateDetails { get; set; }

        [NotMapped]
        public FeedbackUpdateDetail FeedbackUpdateDetail { get; set; }

        [NotMapped]
        public string Srn { get; set; }

        [NotMapped]
        [DisplayName("Programme Code")]
        public string ProgrammeCode { get; set; }

        [NotMapped]
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [NotMapped]
        [DisplayName("Second Name")]
        public string MiddleName { get; set; }

        [NotMapped]
        [DisplayName("Third Name")]
        public string LastName { get; set; }


        [NotMapped]
        [DisplayName("Fourth Name")]
        public string FourthName { get; set; }

        [NotMapped]
        [DisplayName("Programme Name")]
        public string ProgrammeName { get; set; }

        [NotMapped]
        [DisplayName("Enrolment Date")]
        public DateTime EnrolmentDate { get; set; }

        [NotMapped]
        [DisplayName("Update Result")]
        public bool ProcessResult { get; set; }

        [NotMapped]
        [DisplayName("Benefits")]
        public string Benefits { get; set; }

        [NotMapped]
        [DisplayName("Registration Date")]
        public DateTime RegistrationDate { get; set; }
    }


    public class FeedbackUpdateDetail
    {
        public int Id { get; set; }

        public int FeedbackUpdateId { get; set; }

        public string Srn { get; set; }

        public string MemberSrn { get; set; }

        [NotMapped]
        public HouseholdMember Member { get; set; }


        [DisplayName("Programme Code")]
        public int ProgrammeId { get; set; }

        public PartnerProgramme Programme { get; set; }


        [DisplayName("Enrolment Date")]
        public DateTime EnrolmentDate { get; set; }


        [DisplayName("FirstName")]
        public string FirstName { get; set; }


        [DisplayName("MiddleName")]
        public string MiddleName { get; set; }

        [DisplayName("LastName")]
        public string LastName { get; set; }


        [DisplayName("FourthName")]
        public string FourthName { get; set; }


        [DisplayName("Gender")]
        public int GenderId { get; set; }

        public SystemCodeDetail Gender { get; set; }

        [DisplayName("Beneficiary Phone No")]
        public string BenePhoneNumber { get; set; }

        [DisplayName("Beneficiary No")]
        public string BeneficiaryNo { get; set; }

        [DisplayName("Geographical Location")]
        public string GeographicalLocation { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime RegistrationDate { get; set; }


        public int EnrolmentStatusId { get; set; }
        public SystemCodeDetail EnrolmentStatus { get; set; }

        [DisplayName("Date of Birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateofBirth { get; set; }


        public string DistrictId { get; set; }

        public District District { get; set; }

        public string BiometricID { get; set; }

        public bool IsHouseholdHead { get; set; }

        public bool IsPersonwDisability { get; set; }

        [DisplayName("Update Result")]
        public bool ProcessResult { get; set; }

        [DisplayName("Error Message")]
        public string ErrorMessage { get; set; }

        public FeedbackUpdate FeedbackUpdate { get; set; }
    }

    public class FeedBackBenefit
    {
        public int Id { get; set; }


        public int DetailId { get; set; }

        public FeedbackUpdateDetail Detail { get; set; }

        [DisplayName("Benefit Type")]

        public int BenefitTypeId { get; set; }

        public SystemCodeDetail BenefitType { get; set; }


        [DisplayName("Benefit Amount")]
        public decimal? Amount { get; set; }


        [DisplayName("Benefit Name")]
        public string BenefitName { get; set; }

        [DisplayName("Date Received")]

        public DateTime DateReceived { get; set; }
    }
}
