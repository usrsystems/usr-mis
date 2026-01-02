namespace USR.Business.Models
{
  public class HouseholdEnrolment : ModifyFields
  {
    public int Id { get; set; }

    public int HouseholdId { get; set; }

    public Household Household { get; set; }

    public string FirstName { get; set; }

    public string MiddleName { get; set; }

    public string LastName { get; set; }

    public string FourthName { get; set; }

     [DisplayName("Gender")]
     public int GenderId { get; set; }

     public SystemCodeDetail Gender { get; set; }

    [DisplayName("Beneficiairy Phone No")]
     public string BenePhoneNumber { get; set; }

    [DisplayName("Beneficiairy No")]
    public string BeneficiaryNo { get; set; }

    public string GeographicalLocation { get; set; }

     [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
    public DateTime RegistrationDate { get; set; }

     public int ProgrammeId { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
    public DateTime EnrolmentDate { get; set; }

    public SystemCodeDetail Programme { get; set; }

    public int EnrolmentStatusId { get; set; }
    public SystemCodeDetail EnrolmentStatus { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
    public DateTime DateofBirth { get; set; }

    public int DistrictId { get; set; }

    public District District { get; set; }

    public string BiometricID { get; set; }

    public bool IsHouseholdHead { get; set; }

    public bool IsPersonwDisability { get; set; }

    public int? FeedbackUpdateDetailId { get; set; }

    public int? ExitReasonId { get; set; }

    public SystemCodeDetail ExitReason { get; set; }

    public FeedbackUpdateDetail FeedbackUpdateDetail { get; set; }


    public List<HouseholdEnrolmentDetail> HouseholdEnrolmentDetails { get; set; }
  }

  public class HouseholdEnrolmentDetail
  {
    public int Id { get; set; }

    public int HouseholdEnrolmentId { get; set; }

    public string BenefitName { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]

   public DateTime DateReceived { get; set; }

    public HouseholdEnrolment HouseholdEnrolment { get; set; }

    public int BenefitTypeId { get; set; }

   public SystemCodeDetail BenefitType { get; set; }

    public decimal? Amount { get; set; }
    }
}
