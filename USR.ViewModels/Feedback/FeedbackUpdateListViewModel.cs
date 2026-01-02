namespace USR.ViewModels.Feedback
{
    [LocalizedModel]
    public class FeedbackUpdateListViewModel : PagerFields
    {
        [DisplayName("File Name")]
        public string FileName { get; set; }

        [DisplayName("Approval Status")]
        public int? StatusId { get; set; }

        [DisplayName("Uploaded By")]
        public string UploadedBy { get; set; }

        public FeedbackUpdate FeedbackUpdate { get; set; }
        public IPagedList<FeedbackUpdate> FeedbackUpdates { get; set; }
    }
    public class FeedBackViewModel : PagerFields
    {
        [DisplayName("Created On")]
        public DateTime? CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedById { get; set; }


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

        public string Srn { get; set; }

        [DisplayName("Programme Code")]
        public string ProgrammeCode { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Second Name")]
        public string MiddleName { get; set; }

        [DisplayName("Third Name")]
        public string LastName { get; set; }

        [DisplayName("Fourth Name")]
        public string FourthName { get; set; }

        [DisplayName("Programme Name")]
        public string ProgrammeName { get; set; }

        [DisplayName("Enrolment Date")]
        public DateTime EnrolmentDate { get; set; }

        [DisplayName("Update Result")]
        public bool ProcessResult { get; set; }

        [DisplayName("Benefits")]
        public string Benefits { get; set; }

        [DisplayName("Registration Date")]
        public DateTime RegistrationDate { get; set; }

        public FeedbackUpdate FeedbackUpdate { get; set; }
        public IPagedList<FeedbackUpdateDetail> FeedbackUpdateDetails { get; set; }
    }

    [LocalizedModel]
    public class EnrolmentListViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Household Id")]
        public int HouseholdId { get; set; }

        public Household Household { get; set; }

        [DisplayName("Srn Number ")]
        public string Srn { get; set; }

        [DisplayName("Enrolment Status ")]
        public string Status { get; set; }

        [DisplayName("First Name ")] public string FirstName { get; set; }

        [DisplayName("Second Name ")] public string MiddleName { get; set; }

        [DisplayName("Third Name ")] public string LastName { get; set; }

        [DisplayName("Second Name ")] public string FourthName { get; set; }

        [DisplayName("Gender")]
        public string Gender { get; set; }

        [DisplayName("Geographical Location ")]
        public string GeographicalLocation { get; set; }


        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Registration Date ")]
        public DateTime RegistrationDate { get; set; }


        [DisplayName("Programme Name ")]
        public int ProgrammeId { get; set; }

        [DisplayName("Programme Name ")]
        public string ProgrammeName { get; set; }

        public SystemCodeDetail Programme { get; set; }


        [DisplayName("Enrolment Date ")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EnrolmentDate { get; set; }


        [DisplayName("Exit Reasons")]
        public string ExitReason { get; set; }

        [DisplayName("Date of Birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }

        public int? FeedbackUpdateDetailId { get; set; }

        public FeedbackUpdateDetail FeedbackUpdateDetail { get; set; }

        public IPagedList<HouseholdEnrolment> EnrolledBeneficiaries { get; set; }

        public List<HouseholdEnrolmentDetail> HouseholdEnrolmentDetails { get; set; }

        public IPagedList<HouseholdExit> HouseholdExits { get; set; }
    }

    public class FeedBackUploadViewModel
    {

        [Required]
        public string HouseholdSrn { get; set; }

        public string MemberSrn { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string MiddleName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string FourthName { get; set; }

        [Required]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "The Gender must not be less than 4 characters.")]
        [RegularExpression("Male|Female", ErrorMessage = "The Gender must be either 'Male' or 'Female' only.")]
        public string Gender { get; set; }

        [Required]
        public string GeographicalLocation { get; set; }

        [Required]
        public string ProgrammeCode { get; set; }

        [Required]
        public string BenePhoneNumber { get; set; }

        [Required]
        public string BeneficiaryNo { get; set; }

        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime RegistrationDate { get; set; }

        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EnrolmentDate { get; set; }

        public List<Benefit> Benefits { get; set; }
    }




    public class FeedBackCreateViewModel
    {

    }

    public class Benefit
    {
        public string BenefitName { get; set; }

        [StringLength(4, MinimumLength = 4, ErrorMessage = "The Benefit Type must not be less than 4 characters.")]
        [RegularExpression("Cash|InKind", ErrorMessage = "The Benefit Type must be either 'Cash' or 'InKind' only.")]
        public string BenefitType { get; set; }

        public decimal? Amount { get; set; }

        public DateTime DateReceived { get; set; }
    }
}
