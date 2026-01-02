using System.ComponentModel.DataAnnotations;

namespace USR.ViewModels.ApiModels
{
  public class EnrolmentViewModel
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

    [Required]
    public string EnrolmentStatus { get; set; }


    [Required]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
    public DateTime DateofBirth { get; set; }

    [Required]
    public string DistrictCode { get; set; }

     public string BiometricID { get; set; }

     public bool IsHouseholdHead { get; set; }

    public bool IsPersonwDisability { get; set; }

    public List<Benefit> Benefits { get; set; }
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

    public class IndividualEnrolmentViewModel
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
        public string EnrolmentDate { get; set; }

        [Required]
        public string EnrolmentStatus { get; set; }


        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateofBirth { get; set; }

        [Required]
        public string DistrictCode { get; set; }

        public string BiometricID { get; set; }

        public bool IsHouseholdHead { get; set; }

        public bool IsPersonwDisability { get; set; }
    }

    public class HouseholdEnrolmentViewModel
    {

        [Required]
        public string HouseholdSrn { get; set; }

        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public string EnrolmentDate { get; set; }
        [Required]
        public string GeographicalLocation { get; set; }

        [Required]
        public string ProgrammeCode { get; set; }

        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime RegistrationDate { get; set; }

        [Required]
        public string DistrictCode { get; set; }

        [Required]
        public string EnrolmentStatus { get; set; }

        public List<HouseholdMemberFeedBackViewModel> HouseholdMembers { get; set; }

    }
    public class HouseholdMemberFeedBackViewModel
    {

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
        public string BenePhoneNumber { get; set; }

        [Required]
        public string BeneficiaryNo { get; set; }

        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateofBirth { get; set; }

        public string BiometricID { get; set; }

        public bool IsHouseholdHead { get; set; }

        public bool IsPersonwDisability { get; set; }
    }



    public class HouseholdEnrolmentUpdatesViewModel
    {

        [Required]
        public string BeneficiaryNumber { get; set; }

        [Required]
        public string ProgrammeCode { get; set; }

        public string ExitReasonCode { get; set; }

        [Required]
        public DateTime ExitedDate { get; set; }

    }

    public class EnrolledBeneficiary
    {

        public string ProgrammeCode { get; set; }

        [Required]
        public  string HouseholdSerialNumber { get; set; }

        public string MemberSerialNumber { get; set; }

        public string IDNumber { get; set; }

        public string BiometricID { get; set; }
    }
}
